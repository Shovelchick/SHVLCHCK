using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett;

/// <summary>A place to walk through: which tiles are walls, and what the other ones are.</summary>
internal sealed class Area
{
    /// <summary>The first number is the column and the second one the row.</summary>
    private readonly string?[,] marks;

    private Area(string name, TileMap map, Vector2 start)
    {
        Name = name;
        Map = map;
        Start = start;
        marks = new string?[map.Columns, map.Rows];

        foreach (TileMark mark in map.Marks)
        {
            marks[mark.Column, mark.Row] = mark.Name;
        }
    }

    public string Name { get; }

    public TileMap Map { get; }

    /// <summary>Gets where the hero's feet are at first, in tiles.</summary>
    public Vector2 Start { get; }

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

    private static IEnumerable<string> FindUnknownMarks(TileMap map, IReadOnlyCollection<string> knownMarks)
    {
        return map.Marks
            .Where(mark => mark.Name != AreaMark.Start && !knownMarks.Contains(mark.Name))
            .DistinctBy(mark => mark.Name)
            .Select(mark => $"{mark.Place}: No picture is known for the mark '{mark.Name}'. Correct it in the legend, or add it to "
                + $"'grounds' or 'things' in {LookFile.FileName}.");
    }

    /// <summary>A slope or a ledge would stop her at places that nobody can see from above.</summary>
    private static IEnumerable<string> FindTilesOfSideView(TileMapEntry map)
    {
        return map.Legend
            .Where(tile => tile.Value.Shape is not (TileShape.Empty or TileShape.Solid))
            .Select(tile => $"The tile '{tile.Key}' of the legend is a slope or a ledge. Seen from above, use only 'empty' and 'solid'.");
    }
}
