using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of <c>decorations.json</c>: plants and other things that only look nice.</summary>
internal sealed record DecorationsFile
{
    public const string FileName = "decorations.json";

    public static DataFormat<DecorationsFile> Format { get; } = new(
        "decorations",
        version: 1,
        "The plants and other things in a level that only look nice. Where they stand is in look.json of the game.",
        ArtJson.Default.DecorationsFile);

    [DataValue("The decorations by name.")]
    public required IReadOnlyDictionary<string, DecorationArt> Decorations { get; init; }
}

/// <summary>One plant or thing.</summary>
internal sealed record DecorationArt
{
    [DataValue("The width of the picture in pixels. An even number.", Minimum = 2, Maximum = 256)]
    public required int Width { get; init; }

    [DataValue("The height of the picture in pixels. An even number.", Minimum = 2, Maximum = 256)]
    public required int Height { get; init; }

    [DataValue(
        "How many pixels of the picture are inside the ground, where the ground hides them. An even number.", Minimum = 0, Maximum = 64)]
    public required int InGround { get; init; }

    [DataValue("Whether it hangs from a ceiling. Otherwise it stands on the ground.")]
    public required bool Hangs { get; init; }

    [DataValue("How many tiles of flat ground or ceiling it needs side by side.", Minimum = 1, Maximum = 8)]
    public required int TilesWide { get; init; }

    [DataValue("How many tiles of air it needs above the ground or below the ceiling.", Minimum = 1, Maximum = 8)]
    public required int TilesHigh { get; init; }

    [DataValue("Whether a thin line goes around it. Thin blades look better without one.")]
    public required bool HasLine { get; init; }

    [DataValue(
        "The shapes. A later one covers the ones before it. X is from the middle of the picture to the right. Y goes up from the "
            + "ground, or from the ceiling, where it is below 0.")]
    public required IReadOnlyList<DecorationLayer> Layers { get; init; }
}

/// <summary>Shapes made of one material.</summary>
internal sealed record DecorationLayer
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("What the points are.")]
    public required DecorationShape Shape { get; init; }

    [DataValue("How bright it is. Balls and leaves do not need it, because the light falls on them.")]
    public Tone? Tone { get; init; }

    [DataValue("How thick a line is. Only a line needs it.", Minimum = 0.1, Maximum = 100)]
    public float? Thickness { get; init; }

    [DataValue("The points, each as [X, Y]. Balls and leaves have the size from the middle to the edge as a third number.")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }
}

/// <summary>What the points of a layer mean.</summary>
[JsonConverter(typeof(DataEnumConverter<DecorationShape>))]
internal enum DecorationShape
{
    /// <summary>The corners of an area.</summary>
    Area,

    /// <summary>The corners of a thick line.</summary>
    Line,

    /// <summary>Single pixels.</summary>
    Pixels,

    /// <summary>Round things such as stones.</summary>
    Balls,

    /// <summary>Clumps of leaves.</summary>
    Leaves,
}
