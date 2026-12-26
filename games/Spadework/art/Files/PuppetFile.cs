using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of <c>puppet.json</c>: the sizes and shapes of all parts.</summary>
/// <remarks>All sizes are pixels of the finished picture. The shapes are drawn at this size and never made smaller.</remarks>
internal sealed record PuppetFile
{
    public const string FileName = "puppet.json";

    public static DataFormat<PuppetFile> Format { get; } = new(
        "puppet",
        version: 1,
        "The sizes and shapes of a person made of parts, in pixels. The person looks to the right.",
        ArtJson.Default.PuppetFile);

    [DataValue("The size of every picture.")]
    public required FrameSize Frame { get; init; }

    [DataValue("How long the bones are.")]
    public required BoneSizes Bones { get; init; }

    [DataValue("A leg, from the hip at 0 over the knee at 1 to the ankle at 2.")]
    public required TubePart Leg { get; init; }

    [DataValue("An arm, from the shoulder at 0 over the elbow at 1 to the hand at 2.")]
    public required TubePart Arm { get; init; }

    [DataValue("The body, from the neck at 0 over the waist at 1 to the hips at 2.")]
    public required BodyPart Body { get; init; }

    [DataValue("The neck, from the body at 0 to the head at 1.")]
    public required TubePart Neck { get; init; }

    [DataValue(
        "A boot. 0, 0 is the ball of the foot at the ground, X goes to the toes and Y goes up. Everything with X above 0 bends with "
            + "the toes.")]
    public required PlatePart Foot { get; init; }

    [DataValue("The head from the side. 0, 0 is where it sits on the neck, X goes to the face and Y goes up.")]
    public required PlatePart HeadFromSide { get; init; }

    [DataValue("The head from the front, for the moment in which the person turns around.")]
    public required PlatePart HeadFromFront { get; init; }

    [DataValue("Hair that hangs loosely and swings. The first one is drawn first.")]
    public required IReadOnlyList<HairPart> Hair { get; init; }

    [DataValue("The shovel. X goes from the end of the grip at 0 to the tip of the blade, and Y goes across.")]
    public required ShovelPart Shovel { get; init; }
}

/// <summary>The size of every picture.</summary>
internal sealed record FrameSize
{
    [DataValue("The width.", Minimum = 8, Maximum = 512)]
    public required int Width { get; init; }

    [DataValue("The height.", Minimum = 8, Maximum = 512)]
    public required int Height { get; init; }

    [DataValue("How far the middle between the feet is from the left.", Minimum = 0, Maximum = 512)]
    public required int FeetX { get; init; }

    [DataValue("How far the ground is from the top.", Minimum = 0, Maximum = 512)]
    public required int FeetY { get; init; }
}

/// <summary>How long the bones are.</summary>
internal sealed record BoneSizes
{
    private const double Longest = 200;

    [DataValue("From the hip to the knee.", Minimum = 1, Maximum = Longest)]
    public required float Thigh { get; init; }

    [DataValue("From the knee to the ankle.", Minimum = 1, Maximum = Longest)]
    public required float Shin { get; init; }

    [DataValue("How far the ankle is behind the ball of the foot.", Minimum = 0, Maximum = Longest)]
    public required float AnkleBack { get; init; }

    [DataValue("How far the ankle is above the sole.", Minimum = 0, Maximum = Longest)]
    public required float AnkleHeight { get; init; }

    [DataValue("How far the heel is behind the ball of the foot.", Minimum = 0, Maximum = Longest)]
    public required float HeelBack { get; init; }

    [DataValue("How far the toes are in front of the ball of the foot.", Minimum = 0, Maximum = Longest)]
    public required float ToesFront { get; init; }

    [DataValue("From the middle of the hips to the neck.", Minimum = 1, Maximum = Longest)]
    public required float Spine { get; init; }

    [DataValue("From the body to the head.", Minimum = 0, Maximum = Longest)]
    public required float Neck { get; init; }

    [DataValue("From the shoulder to the elbow.", Minimum = 1, Maximum = Longest)]
    public required float UpperArm { get; init; }

    [DataValue("From the elbow to the middle of the hand.", Minimum = 1, Maximum = Longest)]
    public required float Forearm { get; init; }

    [DataValue("From the middle of the hips to one hip.", Minimum = 0, Maximum = Longest)]
    public required float HipWidth { get; init; }

    [DataValue("From the neck to one shoulder.", Minimum = 0, Maximum = Longest)]
    public required float ShoulderWidth { get; init; }

    [DataValue("How far the shoulders are below the neck.", Minimum = 0, Maximum = Longest)]
    public required float ShoulderDrop { get; init; }
}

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

/// <summary>The body, which is wider from the front than from the side.</summary>
internal sealed record BodyPart
{
    [DataValue("How thick it is. Each entry is [place along the body, to the front, to the back, to each side].")]
    public required IReadOnlyList<IReadOnlyList<float>> Thickness { get; init; }

    [DataValue("What it is made of, from the start to the end.")]
    public required IReadOnlyList<Band> Bands { get; init; }

    [DataValue(
        "Thin lines on it. The second number of each point is an angle around the body: 0 is the middle of the front, 90 is the "
            + "side that the viewer sees, and 180 is the middle of the back.")]
    public required IReadOnlyList<Mark> Marks { get; init; }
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

/// <summary>A flat part, which is made of layers.</summary>
internal sealed record PlatePart
{
    [DataValue("The layers. A later one covers the ones before it.")]
    public required IReadOnlyList<PlateLayer> Layers { get; init; }
}

/// <summary>One shape with one color.</summary>
internal sealed record PlateLayer
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How bright it is.")]
    public required Tone Tone { get; init; }

    [DataValue("What the points are.")]
    public required LayerShape Shape { get; init; }

    [DataValue("The points, each as [X, Y].")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }

    [DataValue("How thick a line is. Only a line needs it.", Minimum = 0.1, Maximum = 100)]
    public float? Thickness { get; init; }

    [DataValue("Whether it shows only with open or only with closed eyes. Left out, it always shows.")]
    public EyesState? Eyes { get; init; }
}

/// <summary>What the points of a layer mean.</summary>
[JsonConverter(typeof(DataEnumConverter<LayerShape>))]
internal enum LayerShape
{
    /// <summary>The corners of an area.</summary>
    Area,

    /// <summary>The corners of a thick line.</summary>
    Line,

    /// <summary>Single pixels, which keep their places next to each other when the part turns.</summary>
    Pixels,
}

/// <summary>Whether the eyes are open.</summary>
[JsonConverter(typeof(DataEnumConverter<EyesState>))]
internal enum EyesState
{
    Open,
    Closed,
}

/// <summary>Hair that hangs from the head and swings.</summary>
internal sealed record HairPart
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("Where it is tied to the head, as in the head from the side.")]
    public required float X { get; init; }

    [DataValue("Where it is tied to the head, as in the head from the side.")]
    public required float Y { get; init; }

    [DataValue("The way that it wants to go from there, in degrees. 0 is to the face, 90 is up and 180 is to the back.")]
    public required float Direction { get; init; }

    [DataValue("How far apart its joints are.", Minimum = 0.5, Maximum = 50)]
    public required float JointDistance { get; init; }

    [DataValue("How thick it is at each joint, from the middle to the edge. The number of entries is the number of joints.")]
    public required IReadOnlyList<float> Thickness { get; init; }

    [DataValue("How strongly each joint keeps the way of the hair before it. 0 is limp, and more is stiffer.", Minimum = 0, Maximum = 5000)]
    public required float Stiffness { get; init; }

    [DataValue("How far each joint can bend away from the hair before it, in degrees. The first one bends away from the direction.", Minimum = 0, Maximum = 180)]
    public required float MostBend { get; init; }

    [DataValue("How strongly the air takes it along, for each second.", Minimum = 0, Maximum = 200)]
    public required float AirDrag { get; init; }

    [DataValue("How fast it falls, in pixels per second for each second.", Minimum = 0, Maximum = 20000)]
    public required float Gravity { get; init; }

    [DataValue("Whether a line goes around it. Thin strands look better without one.")]
    public required bool HasLine { get; init; }
}

/// <summary>The shovel, and how it swings in the hands.</summary>
internal sealed record ShovelPart
{
    [DataValue("The length from the end of the grip to the tip of the blade.", Minimum = 1, Maximum = 400)]
    public required float Length { get; init; }

    [DataValue("The layers. A later one covers the ones before it.")]
    public required IReadOnlyList<PlateLayer> Layers { get; init; }

    [DataValue(
        "How quickly the shovel follows the hands, as swings per second. Less makes it look heavier.", Minimum = 0.1, Maximum = 60)]
    public required float SwingsPerSecond { get; init; }

    [DataValue("How soon a swing ends. At 1 it does not swing back, and at 0.2 it swings for long.", Minimum = 0.01, Maximum = 2)]
    public required float SwingDamping { get; init; }

    [DataValue(
        "How much the blade is left behind when the hand moves up or down. 0 is not at all, and 3 is like a shovel that hangs loosely.",
        Minimum = 0,
        Maximum = 10)]
    public required float Weight { get; init; }
}
