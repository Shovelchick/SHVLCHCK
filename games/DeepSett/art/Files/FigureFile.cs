using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Art.Files;

/// <summary>The contents of a file in <c>figures/</c>: an animal or a villager, made of solid parts that move.</summary>
/// <remarks>The colors of all of them are in <c>colors.json</c> in the same folder.</remarks>
internal sealed record FigureFile
{
    public static DataFormat<FigureFile> Format { get; } = new(
        "figure",
        version: 1,
        "An animal or a villager made of solid parts, with all movements. All sizes are in pixels, and a tile of the game is 32 pixels wide. "
            + "A place is [forward, up, to its right].",
        ArtJson.Default.FigureFile);

    [DataValue("The size of every picture. The game puts the point at the feet on the middle of the box on the ground.")]
    public required FrameSize Frame { get; init; }

    [DataValue("How many sides it is drawn from.")]
    public required Sides Sides { get; init; }

    [DataValue(
        "How much of what is farther away shows higher up. At 1 the feet of an animal stay in place on the ground whichever way it walks. "
            + "The hero has 0.5, which makes standing people look less from above.",
        Minimum = 0,
        Maximum = 1)]
    public required float Slant { get; init; }

    [DataValue("How much nearer a part has to be than what is behind it, to have a line at its edge.", Minimum = 0, Maximum = 20)]
    public required float LineDepth { get; init; }

    [DataValue("How much darker legs and other pairs are on the side that is farther away.", Minimum = 0, Maximum = 1)]
    public required float FarSideShade { get; init; }

    [DataValue("The parts. A part comes after its parent.")]
    public required IReadOnlyList<FigurePart> Parts { get; init; }

    [DataValue("The movements, by name.")]
    public required IReadOnlyDictionary<string, FigureMotion> Motions { get; init; }
}

/// <summary>One part of a figure.</summary>
internal sealed record FigurePart
{
    [DataValue("The name.")]
    public required string Name { get; init; }

    [DataValue("The part that it belongs to and moves along with. Left out, it stands on the ground by itself, such as a foot.")]
    public string? Parent { get; init; }

    [DataValue("Its middle, around which it turns, counted from the middle of the parent or from the ground below the figure.")]
    public required IReadOnlyList<float> At { get; init; }

    [DataValue(
        "Whether there is one on each side, as with ears. This is then the one on its right, 'right-ear', and the program adds 'left-ear'.")]
    public bool? IsPair { get; init; }

    [DataValue("Whether a line separates it from what is behind it. Left out, it does.")]
    public bool? HasLine { get; init; }

    [DataValue("Its shape. Left out, it has none, such as a joint, or only a limb.")]
    public SolidPart? Shape { get; init; }

    [DataValue("A leg or an arm that begins here and ends at another part.")]
    public FigureLimb? Limb { get; init; }
}

/// <summary>A leg or an arm with one joint, which bends as far as it has to.</summary>
internal sealed record FigureLimb
{
    [DataValue("The part where it ends, such as 'foot'. When both are pairs, each side ends at its own one.")]
    public required string To { get; init; }

    [DataValue("The material of the upper half.")]
    public required string Material { get; init; }

    [DataValue("The material of the lower half. Left out, it is the same.")]
    public string? LowerMaterial { get; init; }

    [DataValue("How thick the upper and the lower half are, from the middle to the edge.")]
    public required IReadOnlyList<float> Thickness { get; init; }

    [DataValue("How long both halves are together. When the end is farther away, it is stretched.", Minimum = 1, Maximum = 200)]
    public required float Length { get; init; }

    [DataValue("Whether its joint goes back, like an elbow. Left out, it goes forward, like a knee.")]
    public bool? BendsBack { get; init; }
}

/// <summary>One movement of a figure.</summary>
internal sealed record FigureMotion : IMotionTiming
{
    [DataValue("How many pictures it has.", Minimum = 1, Maximum = 600)]
    public required int Frames { get; init; }

    [DataValue("How many pictures are shown in a second. A movement has either this or 'pixelsPerFrame'.", Minimum = 1, Maximum = 240)]
    public int? FramesPerSecond { get; init; }

    [DataValue(
        "How far the figure moves over the ground with each picture. Its feet then stay in place at every speed.",
        Minimum = 0.05,
        Maximum = 64)]
    public float? PixelsPerFrame { get; init; }

    [DataValue("The usual speed. Only a movement with 'pixelsPerFrame' needs it.", Minimum = 1, Maximum = 2000)]
    public float? PixelsPerSecond { get; init; }

    [DataValue("Whether it starts again after the last picture.")]
    public required bool Repeats { get; init; }

    [DataValue("The movement that goes on after the last picture. Left out, the last picture stays.")]
    public NextMotion? Next { get; init; }

    [DataValue("Names for moments, so that sounds and effects can follow them.")]
    public required IReadOnlyList<Moment> Moments { get; init; }

    [DataValue("The first and the last picture of each time when the eyes are closed. Left out, they stay open.")]
    public IReadOnlyList<IReadOnlyList<int>>? EyesClosed { get; init; }

    [DataValue(
        "How the parts move, by their names. For a pair, 'ear' moves both, as in a mirror, and 'right-ear' only one. A part that is not "
            + "named stays as it is.")]
    public required IReadOnlyDictionary<string, FigureTrack> Moves { get; init; }
}

/// <summary>How one part moves.</summary>
internal sealed record FigureTrack
{
    [DataValue("Does the same as another part of this movement, which must have keys of its own. Use either this or 'keys'.")]
    public string? Like { get; init; }

    [DataValue("How many pictures later it does the same. Only a movement that repeats can have it.", Minimum = 0, Maximum = 600)]
    public int? FramesLater { get; init; }

    [DataValue("The key poses, in their order. The program works out every picture between them.")]
    public IReadOnlyList<FigureKey>? Keys { get; init; }
}

/// <summary>Where a part is at one moment. What is left out goes on toward the next key pose that names it.</summary>
internal sealed record FigureKey
{
    [DataValue("The picture. Pictures count from 0.", Minimum = 0, Maximum = 1200)]
    public required float At { get; init; }

    [DataValue("How far it is moved: forward, up and to its right.")]
    public IReadOnlyList<float>? Move { get; init; }

    [DataValue("How far it is turned to its left, in degrees.")]
    public float? Turn { get; init; }

    [DataValue("How far its front is turned up, in degrees.")]
    public float? Tilt { get; init; }

    [DataValue("How far its upper side is turned to its right, in degrees.")]
    public float? Lean { get; init; }

    [DataValue("How many times larger it is. At 0 it cannot be seen.", Minimum = 0, Maximum = 10)]
    public float? Size { get; init; }

    [DataValue("Whether it moves evenly until the next key pose, such as a foot that stands on the ground. Left out, it does not.")]
    public bool? Even { get; init; }
}
