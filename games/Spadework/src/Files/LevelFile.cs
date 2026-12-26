using Shvlchck.Core;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of a file in <c>levels/</c>.</summary>
internal sealed record LevelFile
{
    /// <summary>The name of the property with the map, for finding the place of a mistake.</summary>
    public const string MapPath = "map";

    /// <summary>The name of the property with the platforms.</summary>
    public const string PlatformsPath = "platforms";

    public static DataFormat<LevelFile> Format { get; } = new(
        "level", version: 1, "One level: its name, its map and how its platforms move.", SpadeworkJson.Default.LevelFile);

    [DataValue("The name of the level.")]
    public required string Name { get; init; }

    [DataValue(
        "The tiles of the level, with everything that is in it. These marks are for tiles with the shape 'empty'. 'start' is the tile that "
            + "the hero stands in at first, and the map needs exactly one. 'seed' is something to collect, and 'golden-egg' the hidden "
            + "thing of which there is at most one. 'spikes' hurt. 'checkpoint' is where she comes back to, and 'exit' is where the level "
            + "ends, and the map needs exactly one. 'beetle', 'frog' and 'bee' are creatures. The name of a platform in 'platforms' is a mark too: draw it as often side "
            + "by side as the platform is wide, at the place where it begins. These marks are for tiles with the shape 'solid'. "
            + "'loose-earth' can be dug, and 'buried-seed' and 'buried-golden-egg' are loose earth with something in it.")]
    public required TileMapEntry Map { get; init; }

    [DataValue("How the platforms move, by the name that their tiles have as a mark. Leave it out when the level has none.")]
    public IReadOnlyDictionary<string, PlatformEntry>? Platforms { get; init; }
}

/// <summary>How a platform moves.</summary>
internal sealed record PlatformEntry
{
    [DataValue("How far it goes to the right, in tiles. Below 0 it goes to the left.", Minimum = -1000, Maximum = 1000)]
    public required float TilesRight { get; init; }

    [DataValue("How far it goes up, in tiles. Below 0 it goes down.", Minimum = -1000, Maximum = 1000)]
    public required float TilesUp { get; init; }

    [DataValue("How long it takes to get to the other end, in seconds. It starts and stops softly.", Minimum = 0.1, Maximum = 120)]
    public required float SecondsOneWay { get; init; }

    [DataValue("How long it waits at each end, in seconds.", Minimum = 0, Maximum = 60)]
    public required float SecondsWaiting { get; init; }
}
