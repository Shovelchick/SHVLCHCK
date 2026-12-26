using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett;

/// <summary>A place to walk through: which tiles are walls, and what the other ones are.</summary>
internal sealed class Area
{
    /// <summary>How far apart the places are that are checked between two others, in tiles. Nothing in an area is this thin.</summary>
    private const float SightCheckDistance = 1f / 16f;

    /// <summary>The first number is the column and the second one the row.</summary>
    private readonly string?[,] marks;

    /// <param name="name">The name of the area.</param>
    /// <param name="map">The tiles and their marks. It must be closed on all sides.</param>
    /// <param name="start">Where the hero's feet are at first, in tiles.</param>
    public Area(string name, TileMap map, Vector2 start)
    {
        Name = name;
        Map = map;
        Start = start;
        marks = new string?[map.Columns, map.Rows];

        foreach (TileMark mark in map.Marks)
        {
            marks[mark.Column, mark.Row] = mark.Name;
        }

        Enemies = [.. map.Marks
            .Where(mark => AreaMark.Enemies.ContainsKey(mark.Name))
            .Select(mark => new EnemyHome(AreaMark.Enemies[mark.Name], (mark.Column, mark.Row)))];
    }

    public string Name { get; }

    public TileMap Map { get; }

    /// <summary>Gets where the hero's feet are at first, in tiles.</summary>
    public Vector2 Start { get; }

    /// <summary>Gets who lives where.</summary>
    public IReadOnlyList<EnemyHome> Enemies { get; }

    /// <summary>Reads an area and checks what its marks mean.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file, such as <c>areas/test-area.json</c>.</param>
    /// <param name="knownMarks">The marks that have a picture.</param>
    /// <exception cref="ShvlchckException">Thrown when the area has mistakes. The message lists them with their places.</exception>
    public static Area Load(GameData data, string fileName, IReadOnlyCollection<string> knownMarks)
    {
        AreaFile file = data.Read(fileName, AreaFile.Format);
        TileMap map = TileMap.Load(data, fileName, file.Map, AreaFile.MapPath);
        map.IsSolidAboveAndBelow = true;

        List<string> mistakes = [.. FindUnknownMarks(map, knownMarks), .. FindTilesOfSideView(file.Map)];
        mistakes.AddRange(FindSolidEnemies(map));
        TileMark[] starts = [.. map.Marks.Where(mark => mark.Name == AreaMark.Start)];

        if (starts.Length != 1)
        {
            mistakes.Add($"The map has {starts.Length} tiles with the mark '{AreaMark.Start}', but it needs exactly one.");
        }

        if (mistakes.Count > 0)
        {
            throw DataMistake.In(fileName, mistakes);
        }

        return new Area(file.Name, map, starts[0].BottomCenter);
    }

    /// <summary>Gives the mark of a tile, or null when it has none or is outside the area.</summary>
    public string? GetMark(int column, int row)
    {
        return Map.Contains(column, row) ? marks[column, row] : null;
    }

    /// <summary>Says whether a tile is a wall. Something else that is solid, such as a tree or water, has a mark.</summary>
    public bool IsWall(int column, int row)
    {
        return Map.Contains(column, row) && Map.GetShape(column, row) == TileShape.Solid && marks[column, row] is null;
    }

    /// <summary>
    /// Says whether a tile stops what flies, and hides what is behind it. That is everything solid but water, and everything outside.
    /// </summary>
    public bool IsHigh(int column, int row)
    {
        return Map.GetShape(column, row) == TileShape.Solid && GetMark(column, row) != AreaMark.Water;
    }

    /// <summary>Says whether any part of a box is in a high tile.</summary>
    public bool IsHighAnywhere(in GroundBox box)
    {
        for (int column = (int)MathF.Floor(box.LowerLeft.X); column < box.UpperRight.X; column++)
        {
            for (int row = (int)MathF.Floor(box.LowerLeft.Y); row < box.UpperRight.Y; row++)
            {
                if (IsHigh(column, row))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Says whether nothing high is on the straight line between two places.</summary>
    public bool IsSightFree(Vector2 from, Vector2 to)
    {
        Vector2 way = to - from;
        int checks = (int)MathF.Ceiling(MathF.Max(MathF.Abs(way.X), MathF.Abs(way.Y)) / SightCheckDistance);

        for (int check = 0; check < checks; check++)
        {
            Vector2 place = from + (way * ((float)check / checks));

            if (IsHigh((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y)))
            {
                return false;
            }
        }

        return true;
    }

    private static IEnumerable<string> FindUnknownMarks(TileMap map, IReadOnlyCollection<string> knownMarks)
    {
        return map.Marks
            .Where(mark => mark.Name != AreaMark.Start && !AreaMark.Enemies.ContainsKey(mark.Name) && !knownMarks.Contains(mark.Name))
            .DistinctBy(mark => mark.Name)
            .Select(mark => $"{mark.Place}: No picture is known for the mark '{mark.Name}'. Correct it in the legend, or add it to "
                + $"'grounds' or 'things' in {LookFile.FileName}. The enemies are {string.Join(", ", AreaMark.Enemies.Keys.Order())}.");
    }

    private static IEnumerable<string> FindSolidEnemies(TileMap map)
    {
        return map.Marks
            .Where(mark => AreaMark.Enemies.ContainsKey(mark.Name) && map.GetShape(mark.Column, mark.Row) != TileShape.Empty)
            .DistinctBy(mark => mark.Name)
            .Select(mark => $"{mark.Place}: The mark '{mark.Name}' is where an enemy lives, so its tile must have the shape 'empty'.");
    }

    /// <summary>A slope or a ledge would stop her at places that nobody can see from above.</summary>
    private static IEnumerable<string> FindTilesOfSideView(TileMapEntry map)
    {
        return map.Legend
            .Where(tile => tile.Value.Shape is not (TileShape.Empty or TileShape.Solid))
            .Select(tile => $"The tile '{tile.Key}' of the legend is a slope or a ledge. Seen from above, use only 'empty' and 'solid'.");
    }
}
