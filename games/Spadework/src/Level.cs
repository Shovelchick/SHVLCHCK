using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework;

/// <summary>A level that is known to be right.</summary>
/// <param name="Name">The name of the level.</param>
/// <param name="Map">The tiles.</param>
/// <param name="Start">Where the character's feet are at first, in tiles from the lower left corner of the map.</param>
/// <param name="LooseEarth">The tiles that a shovel can dig.</param>
internal sealed record Level(string Name, TileMap Map, Vector2 Start, MarkedTiles LooseEarth)
{
    private const string MapPath = "map";
    private const string StartMark = "start";
    private const string LooseEarthMark = "loose-earth";

    /// <summary>Reads a level and checks what no schema can check.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The level's file.</param>
    /// <param name="characterSize">The size of the character, who needs room at the start.</param>
    /// <exception cref="ShvlchckException">Thrown when the level has mistakes. The message lists all of them.</exception>
    public static Level Read(GameData data, string fileName, CharacterSize characterSize)
    {
        LevelFile entry = data.Read(fileName, LevelFile.Format);
        byte[] file = data.ReadBytes(fileName);
        TileMap map = TileMapReader.Read(entry.Map, file, MapPath, out IReadOnlyList<MapMistake> mistakes)
            ?? throw DataMistake.In(fileName, mistakes);

        List<TileMark> starts = [.. map.Marks.Where(mark => mark.Name == StartMark)];
        mistakes = [.. FindUnknownMarks(map), .. FindMistakesOfLooseEarth(map), .. FindMistakesOfStart(map, starts, characterSize, file)];

        return mistakes.Count == 0
            ? new Level(entry.Name, map, GetFeet(starts[0]), new MarkedTiles(map, LooseEarthMark))
            : throw DataMistake.In(fileName, mistakes);
    }

    private static IEnumerable<MapMistake> FindUnknownMarks(TileMap map)
    {
        return map.Marks
            .Where(mark => mark.Name is not (StartMark or LooseEarthMark))
            .Select(mark => new MapMistake(
                mark.Place, $"The game does not know the mark '{mark.Name}'. Use '{StartMark}' or '{LooseEarthMark}', or leave the mark out."));
    }

    private static IEnumerable<MapMistake> FindMistakesOfLooseEarth(TileMap map)
    {
        return map.Marks
            .Where(mark => mark.Name == LooseEarthMark && map.GetShape(mark.Column, mark.Row) != TileShape.Solid)
            .Select(mark => new MapMistake(
                mark.Place, $"The mark '{LooseEarthMark}' is only for tiles with the shape 'solid', because the shovel digs whole tiles."));
    }

    private static IEnumerable<MapMistake> FindMistakesOfStart(
        TileMap map, List<TileMark> starts, CharacterSize characterSize, byte[] file)
    {
        if (starts.Count == 0)
        {
            yield return new MapMistake(
                JsonPlaceFinder.FindValue(file, $"{MapPath}.rows"),
                $"The map has no start. Give an empty tile of the legend the mark '{StartMark}', and draw it once.");
            yield break;
        }

        foreach (TileMark start in starts.Skip(1))
        {
            yield return new MapMistake(
                start.Place,
                $"The map already has a start in line {starts[0].Place.Line}, column {starts[0].Place.Column}. Remove one of them.");
        }

        if (!TileBox.Fits(map, characterSize.TilesWide, characterSize.TilesHigh, GetFeet(starts[0])))
        {
            yield return new MapMistake(
                starts[0].Place,
                $"The character has no room at the start. It is {characterSize.TilesWide} tiles wide and {characterSize.TilesHigh} "
                    + "tiles high, so the start and the tiles above it must be empty.");
        }
    }

    private static Vector2 GetFeet(TileMark start)
    {
        return new Vector2(start.Column + 0.5f, start.Row);
    }
}
