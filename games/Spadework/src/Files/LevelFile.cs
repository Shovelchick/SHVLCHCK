using Shvlchck.Core;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of a file in <c>levels/</c>.</summary>
internal sealed record LevelFile
{
    public static DataFormat<LevelFile> Format { get; } = new(
        "level", version: 1, "One level: its name and its map.", SpadeworkJson.Default.LevelFile);

    [DataValue("The name of the level.")]
    public required string Name { get; init; }

    [DataValue(
        "The tiles of the level. The game knows the mark 'start', which is the tile that the character stands in at first. The map "
            + "needs exactly one.")]
    public required TileMapEntry Map { get; init; }
}
