using Shvlchck.Core;

namespace Shvlchck.PixelArt;

/// <summary>A round part along one or more bones.</summary>
internal sealed record TubePart
{
    [DataValue(
        "How thick it is. Each entry is [place along the bones, thickness in front, thickness behind], both from the bone to the "
            + "edge.")]
    public required IReadOnlyList<IReadOnlyList<float>> Thickness { get; init; }

    [DataValue("What it is made of, from the start to the end.")]
    public required IReadOnlyList<Band> Bands { get; init; }

    [DataValue("Thin lines on it, such as folds.")]
    public required IReadOnlyList<Mark> Marks { get; init; }

    [DataValue("How far from its start it has no line around it, so that it grows out of the part below.", Minimum = 0, Maximum = 200)]
    public required float OpenStart { get; init; }
}

/// <summary>Where a material begins on a tube.</summary>
internal sealed record Band
{
    [DataValue("The place along the bones where it begins.")]
    public required float From { get; init; }

    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }
}

/// <summary>A line, one pixel wide, on a part.</summary>
internal sealed record Mark
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How bright it is.")]
    public required Tone Tone { get; init; }

    [DataValue("The corners of the line. Each is [place along the bones, place across from -1 at the back to 1 at the front].")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }

    [DataValue("Whether only the arm or leg at the side of the viewer has it. Left out, both have it.")]
    public bool? OnlyNear { get; init; }
}
