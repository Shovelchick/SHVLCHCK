using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Art.Files;

/// <summary>The contents of <c>things.json</c>: houses, trees and everything else that stands or lies on the ground.</summary>
internal sealed record ThingsFile
{
    public const string FileName = "things.json";

    public static DataFormat<ThingsFile> Format { get; } = new(
        "things",
        version: 1,
        "Houses, trees and other things. All sizes are in pixels. A point is [right, up], counted from the middle of the lower edge of the "
            + "ground that the thing covers.",
        ArtJson.Default.ThingsFile);

    [DataValue("Another number gives other leaves.", Minimum = 0, Maximum = 100000)]
    public required int Seed { get; init; }

    [DataValue("The things, by the mark of their tile in an area.")]
    public required IReadOnlyDictionary<string, ThingArt> Things { get; init; }
}

/// <summary>One thing.</summary>
internal sealed record ThingArt
{
    [DataValue("The width of its picture. Use an even number.", Minimum = 8, Maximum = 512)]
    public required int Width { get; init; }

    [DataValue("The height of its picture.", Minimum = 8, Maximum = 512)]
    public required int Height { get; init; }

    [DataValue("How much of the picture is below the lower edge of its ground, such as a shadow.", Minimum = 0, Maximum = 64)]
    public required int Below { get; init; }

    [DataValue("How many tiles of ground it covers from the left to the right.", Minimum = 1, Maximum = 16)]
    public required int TilesWide { get; init; }

    [DataValue("How many tiles of ground it covers from the front to the back.", Minimum = 1, Maximum = 16)]
    public required int TilesDeep { get; init; }

    [DataValue("Whether it lies flat, such as flowers. Everybody then walks over it and is never hidden by it.")]
    public required bool IsFlat { get; init; }

    [DataValue("Whether a dark line goes around it, as around the hero.")]
    public required bool HasLine { get; init; }

    [DataValue("Its shadow on the ground, as [right, up, half its width, half its height]. Left out, it has none.")]
    public IReadOnlyList<float>? Shadow { get; init; }

    [DataValue("Its shapes. A later one covers the ones before it.")]
    public required IReadOnlyList<ThingLayer> Layers { get; init; }
}

/// <summary>Shapes of one material.</summary>
internal sealed record ThingLayer
{
    [DataValue("The material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("What the points are.")]
    public required ThingShape Shape { get; init; }

    [DataValue(
        "The points. For 'area' and 'line' they are corners. For 'balls' they are [right, up, half the width, half the height], and for "
            + "'leaves' [right, up, radius]. For 'letters' there is one point, the upper left corner.")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }

    [DataValue("How bright it is. An area and a line without it are 'middle'. Balls and leaves get their light by themselves.")]
    public Tone? Tone { get; init; }

    [DataValue("How thick a line is. Left out, it is 1.", Minimum = 1, Maximum = 64)]
    public float? Thickness { get; init; }

    [DataValue("What an area is covered with. Left out, it has one color.")]
    public PatternArt? Pattern { get; init; }

    [DataValue("Whether an area is round like a trunk, with light on its left and shadow on its right. Left out, it is flat.")]
    public bool? IsRound { get; init; }

    [DataValue("The rows of 'letters' from the top. l, d, m and L are line, dark, middle and light, and a dot is nothing.")]
    public IReadOnlyList<string>? Rows { get; init; }

    [DataValue("Whether it is there again on the other side, as in a mirror. Left out, it is not.")]
    public bool? IsMirrored { get; init; }
}

/// <summary>What the points of a layer mean.</summary>
[JsonConverter(typeof(DataEnumConverter<ThingShape>))]
internal enum ThingShape
{
    Area,
    Line,
    Balls,
    Leaves,
    Letters,
}

/// <summary>What an area is covered with.</summary>
internal sealed record PatternArt
{
    [DataValue("The kind.")]
    public required PatternKind Kind { get; init; }

    [DataValue("The width of one piece, such as a brick.", Minimum = 2, Maximum = 64)]
    public required int Width { get; init; }

    [DataValue("The height of one piece.", Minimum = 2, Maximum = 64)]
    public required int Height { get; init; }

    [DataValue("How many pieces are brighter or darker than the others.", Minimum = 0, Maximum = 1)]
    public required float Unevenness { get; init; }
}

/// <summary>The kinds of patterns.</summary>
[JsonConverter(typeof(DataEnumConverter<PatternKind>))]
internal enum PatternKind
{
    /// <summary>Rows of roof tiles. Each row covers the upper end of the one below.</summary>
    Shingles,

    /// <summary>Rows of bricks.</summary>
    Bricks,

    /// <summary>Upright boards.</summary>
    Boards,

    /// <summary>Level boards.</summary>
    Planks,

    /// <summary>Thin upright strands, such as bark or straw.</summary>
    Strands,

    /// <summary>Uneven stones.</summary>
    Stones,
}
