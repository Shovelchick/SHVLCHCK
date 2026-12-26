using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of a file in <c>pieces/</c>: small creatures and things, made of parts that move.</summary>
/// <remarks>The colors of all of them are in <c>colors.json</c> in the same folder, which has the same format as that of a puppet.</remarks>
internal sealed record FigureFile
{
    public static DataFormat<FigureFile> Format { get; } = new(
        "figure",
        version: 1,
        "Small figures made of parts, in pixels, with all their movements. They look to the right. X goes to the right and Y goes up. A "
            + "tile of the game is 32 pixels wide.",
        ArtJson.Default.FigureFile);

    [DataValue("The size of every picture. The game puts the point at the feet on the middle of the lower side of the tile or creature.")]
    public required FrameSize Frame { get; init; }

    [DataValue("The parts. A later one covers the ones before it.")]
    public required IReadOnlyList<FigurePart> Parts { get; init; }

    [DataValue("The movements, by name.")]
    public required IReadOnlyDictionary<string, FigureMotion> Motions { get; init; }
}

/// <summary>One part of a figure.</summary>
internal sealed record FigurePart
{
    [DataValue("The name.")]
    public required string Name { get; init; }

    [DataValue("The part that it belongs to. It goes along when that one moves, turns or becomes wider. Left out, it stands by itself.")]
    public string? Parent { get; init; }

    [DataValue("How far its middle is to the right of the middle of the parent, or of the feet.")]
    public required float X { get; init; }

    [DataValue("How far its middle is above the middle of the parent, or above the ground.")]
    public required float Y { get; init; }

    [DataValue("Whether a thin line goes around it. Left out, it does.")]
    public bool? HasLine { get; init; }

    [DataValue("The shapes. 0, 0 is the middle, around which the part turns. A later one covers the ones before it.")]
    public required IReadOnlyList<FigureLayer> Layers { get; init; }
}

/// <summary>One shape with one material.</summary>
internal sealed record FigureLayer
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How bright it is. A 'round' shape gets its tones from the light, so only the other shapes need it.")]
    public Tone? Tone { get; init; }

    [DataValue("What the points are.")]
    public required FigureShape Shape { get; init; }

    [DataValue("The points, each as [X, Y].")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }

    [DataValue("How thick a line is. Only a line needs it.", Minimum = 0.1, Maximum = 100)]
    public float? Thickness { get; init; }
}

/// <summary>What the points of a shape mean.</summary>
[JsonConverter(typeof(DataEnumConverter<FigureShape>))]
internal enum FigureShape
{
    /// <summary>The corners of an area.</summary>
    Area,

    /// <summary>The corners of a thick line.</summary>
    Line,

    /// <summary>Single pixels, which keep their places next to each other when the part turns.</summary>
    Pixels,

    /// <summary>A ball. The first point is its middle, and the second one is how far it reaches to the side and up.</summary>
    Round,
}

/// <summary>One movement of a figure.</summary>
internal sealed record FigureMotion : IMotionTiming
{
    [DataValue("How many pictures it has.", Minimum = 1, Maximum = 600)]
    public required int Frames { get; init; }

    [DataValue(
        "How many pictures are shown in a second. A movement has either this or 'pixelsPerFrame'.", Minimum = 1, Maximum = 240)]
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

    [DataValue("The parts that can be seen. Left out, all of them can.")]
    public IReadOnlyList<string>? Shows { get; init; }

    [DataValue("How the parts move, by their names. A part that is not named stays as it is.")]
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
    [DataValue("The picture. Pictures count from 0. The last key can be one after the last picture.", Minimum = 0, Maximum = 1200)]
    public required float At { get; init; }

    [DataValue("How far it is moved to the right.")]
    public float? X { get; init; }

    [DataValue("How far it is moved up.")]
    public float? Y { get; init; }

    [DataValue("How far it is turned to the left, in degrees.")]
    public float? Angle { get; init; }

    [DataValue("How many times wider it is. At 0 it cannot be seen, and below 0 it is mirrored.")]
    public float? Wide { get; init; }

    [DataValue("How many times higher it is. At 0 it cannot be seen.")]
    public float? High { get; init; }

    [DataValue("Whether it moves evenly until the next key pose, such as a foot that stands on the ground. Left out, it does not.")]
    public bool? Even { get; init; }
}
