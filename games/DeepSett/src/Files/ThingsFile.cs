using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>world/things.json</c>: where houses, trees and so on are in their picture, and how much ground they cover.</summary>
internal sealed record ThingsFile
{
    public const string FileName = "world/things.json";

    public static DataFormat<ThingsFile> Format { get; } = new(
        "things",
        version: 1,
        "Where houses, trees and other things are in their picture. The art program makes this file, so change its text files instead.",
        DeepSettJson.Default.ThingsFile);

    [DataValue("The picture.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("How many pixels a tile is wide and high.", Minimum = 2, Maximum = 256)]
    public required int PixelsPerTile { get; init; }

    [DataValue("The things, by the mark of their tile in an area.")]
    public required IReadOnlyDictionary<string, ThingEntry> Things { get; init; }
}

/// <summary>One thing.</summary>
internal sealed record ThingEntry
{
    [DataValue("How many pixels it is from the left edge of the picture.", Minimum = 0, Maximum = 16384)]
    public required int X { get; init; }

    [DataValue("How many pixels it is from the upper edge of the picture.", Minimum = 0, Maximum = 16384)]
    public required int Y { get; init; }

    [DataValue("Its width in pixels.", Minimum = 1, Maximum = 1024)]
    public required int Width { get; init; }

    [DataValue("Its height in pixels.", Minimum = 1, Maximum = 1024)]
    public required int Height { get; init; }

    [DataValue("How many of its pixels are below the lower edge of the ground that it covers.", Minimum = 0, Maximum = 256)]
    public required int Below { get; init; }

    [DataValue(
        "How many tiles it covers from the left to the right. Its mark is on the lower left one, and the others have the mark 'covered'.",
        Minimum = 1,
        Maximum = 16)]
    public required int TilesWide { get; init; }

    [DataValue("How many tiles it covers from the front to the back.", Minimum = 1, Maximum = 16)]
    public required int TilesDeep { get; init; }

    [DataValue("Whether it lies flat on the ground, so that everybody walks over it.")]
    public required bool IsFlat { get; init; }
}
