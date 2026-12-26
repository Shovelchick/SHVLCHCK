using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework;

/// <summary>A level that is known to be right. It never changes, so a game can begin with it again and again.</summary>
/// <param name="Name">The name of the level.</param>
/// <param name="Map">The tiles.</param>
/// <param name="Start">Where the character's feet are at first, in tiles from the lower left corner of the map.</param>
/// <param name="LooseEarth">The tiles that a shovel can dig.</param>
/// <param name="Contents">Everything that is not ground.</param>
internal sealed record Level(string Name, TileMap Map, Vector2 Start, MarkedTiles LooseEarth, LevelContents Contents)
{
    /// <summary>Reads a level and checks what no schema can check.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The level's file.</param>
    /// <param name="rules">How everything works. The hero and the creatures need room.</param>
    /// <exception cref="ShvlchckException">Thrown when the level has mistakes. The message lists all of them.</exception>
    public static Level Read(GameData data, string fileName, RoomRules rules)
    {
        LevelFile entry = data.Read(fileName, LevelFile.Format);
        byte[] file = data.ReadBytes(fileName);
        TileMap map = TileMapReader.Read(entry.Map, file, LevelFile.MapPath, out IReadOnlyList<MapMistake> mistakes)
            ?? throw DataMistake.In(fileName, mistakes);

        return new LevelReader(entry, file, map, rules).Read(out mistakes) ?? throw DataMistake.In(fileName, mistakes);
    }
}
