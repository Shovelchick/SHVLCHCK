using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>world/grounds.json</c>: where the ground, the water and the walls of each place are in their picture.</summary>
internal sealed record GroundsFile
{
    public const string FileName = "world/grounds.json";

    public static DataFormat<GroundsFile> Format { get; } = new(
        "grounds",
        version: 1,
        "Where the ground, the water and the walls of each place are in their picture. The art program makes this file, so change its text "
            + "files instead.",
        DeepSettJson.Default.GroundsFile);

    [DataValue("The picture.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("How many pixels a tile is wide and high.", Minimum = 2, Maximum = 256)]
    public required int PixelsPerTile { get; init; }

    [DataValue("After how many tiles a pattern begins again.", Minimum = 1, Maximum = 16)]
    public required int PatternTiles { get; init; }

    [DataValue("The same for the usual ground, whose pattern is larger.", Minimum = 1, Maximum = 32)]
    public required int GroundTiles { get; init; }

    [DataValue("The places, by the name that an area says in 'place'.")]
    public required IReadOnlyDictionary<string, PlacePictures> Places { get; init; }
}

/// <summary>The pictures of one place, such as the forest.</summary>
internal sealed record PlacePictures
{
    [DataValue("The pattern of the usual ground.")]
    public required PicturePlace Ground { get; init; }

    [DataValue("The other grounds, by the mark of their tiles. Each one has five patterns beside each other, for the inside and the edges.")]
    public required IReadOnlyDictionary<string, LaidGroundPictures> Marks { get; init; }

    [DataValue("The upper side of the walls, with the same five patterns.")]
    public required PicturePlace WallTop { get; init; }

    [DataValue("The front of the walls: one that goes on, and beside it one that ends at both sides of each tile.")]
    public required PicturePlace WallFront { get; init; }
}

/// <summary>Where something begins in a picture.</summary>
internal sealed record PicturePlace
{
    [DataValue("How many pixels it is from the left edge.", Minimum = 0, Maximum = 16384)]
    public required int X { get; init; }

    [DataValue("How many pixels it is from the upper edge.", Minimum = 0, Maximum = 16384)]
    public required int Y { get; init; }
}

/// <summary>Where a ground with edges is in the picture.</summary>
internal sealed record LaidGroundPictures
{
    [DataValue("How many pixels it is from the left edge.", Minimum = 0, Maximum = 16384)]
    public required int X { get; init; }

    [DataValue("How many pixels it is from the upper edge.", Minimum = 0, Maximum = 16384)]
    public required int Y { get; init; }

    [DataValue("How many pictures of a movement are below each other, such as of water. 1 stands still.", Minimum = 1, Maximum = 64)]
    public required int Pictures { get; init; }
}
