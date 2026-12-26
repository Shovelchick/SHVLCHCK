using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of a file in <c>motions/</c>: a few key poses, from which the program makes every picture.</summary>
internal sealed record MotionFile : IMotionTiming
{
    public const string Folder = "motions/";

    public static DataFormat<MotionFile> Format { get; } = new(
        "motion",
        version: 1,
        "One movement of a puppet. It has a few key poses, and the program works out every picture between them.",
        ArtJson.Default.MotionFile);

    [DataValue("How many pictures it has.", Minimum = 1, Maximum = 600)]
    public required int Frames { get; init; }

    [DataValue(
        "How many pictures are shown in a second. A movement has either this or 'pixelsPerFrame'.", Minimum = 1, Maximum = 240)]
    public int? FramesPerSecond { get; init; }

    [DataValue(
        "How far the person moves over the ground with each picture. The feet then stay in place on the ground at every speed.",
        Minimum = 0.25,
        Maximum = 64)]
    public float? PixelsPerFrame { get; init; }

    [DataValue(
        "The usual speed, which decides how the hair flies. Only a movement with 'pixelsPerFrame' needs it.",
        Minimum = 1,
        Maximum = 2000)]
    public float? PixelsPerSecond { get; init; }

    [DataValue("Whether it starts again after the last picture.")]
    public required bool Repeats { get; init; }

    [DataValue("The movement that goes on after the last picture. Left out, the last picture stays.")]
    public NextMotion? Next { get; init; }

    [DataValue("The movement that usually comes before, so that the hair and the shovel already swing at the first picture.")]
    public string? After { get; init; }

    [DataValue(
        "The far leg does the same as the near one, this many pictures later. Then only the near foot needs places.",
        Minimum = 1,
        Maximum = 600)]
    public int? FarLegFollowsAfterFrames { get; init; }

    [DataValue("Names for moments, such as a foot that touches the ground, so that sounds and effects can follow them.")]
    public required IReadOnlyList<Moment> Moments { get; init; }

    [DataValue(
        "The key poses, from the first picture to the last. Each one names only what it changes. Everything else moves on toward the "
            + "next key pose that names it.")]
    public required IReadOnlyList<KeyPose> Keys { get; init; }
}

/// <summary>What comes after a movement.</summary>
internal sealed record NextMotion
{
    [DataValue("The name of the movement.")]
    public required string Motion { get; init; }

    [DataValue("The picture with which it begins. Pictures count from 0.", Minimum = 0, Maximum = 600)]
    public required int Frame { get; init; }
}

/// <summary>A name for a moment in a movement.</summary>
internal sealed record Moment
{
    [DataValue(
        "The name.",
        Pattern = "^[a-z0-9]+(-[a-z0-9]+)*$",
        PatternMeaning = "lowercase letters, digits and single hyphens, such as foot-down")]
    public required string Name { get; init; }

    [DataValue("The picture. Pictures count from 0.", Minimum = 0, Maximum = 600)]
    public required int Frame { get; init; }
}

/// <summary>How the person stands at one moment. Only what is named changes.</summary>
internal sealed record KeyPose
{
    [DataValue(
        "The picture. Pictures count from 0. A key pose can also be before the first picture or after the last one. The movement has "
            + "then begun already, or is not over yet.",
        Minimum = -600,
        Maximum = 1200)]
    public required float At { get; init; }

    [DataValue("Takes everything from a picture of another movement, so that the two fit together. The other values here change it.")]
    public CopiedPose? Copy { get; init; }

    [DataValue("The middle of the hips. X is from the middle between the feet, and Y from the ground.")]
    public Place? Hips { get; init; }

    [DataValue("How far the whole person turns to the viewer, in degrees. 0 is seen exactly from the side, and 90 from the front.")]
    public float? Turn { get; init; }

    [DataValue("How far only the hips turn to the viewer, in degrees more than 'turn'.")]
    public float? HipTwist { get; init; }

    [DataValue("How far only the shoulders turn to the viewer, in degrees more than 'turn'.")]
    public float? ShoulderTwist { get; init; }

    [DataValue("How far the body leans forward, in degrees.")]
    public float? Lean { get; init; }

    [DataValue("How far the back is bent, in degrees. The shoulders lean this much more than the hips.")]
    public float? Curl { get; init; }

    [DataValue("How far the shoulders are pulled up, in pixels.")]
    public float? Shrug { get; init; }

    [DataValue("How far the head looks up, in degrees.")]
    public float? HeadTilt { get; init; }

    [DataValue("How far the head turns to the viewer, in degrees more than 'turn'.")]
    public float? HeadTurn { get; init; }

    [DataValue("The eyes. 0 is open and 1 is closed.", Minimum = 0, Maximum = 1)]
    public float? EyesClosed { get; init; }

    [DataValue("The ball of the near foot.")]
    public Foot? NearFoot { get; init; }

    [DataValue("The ball of the far foot.")]
    public Foot? FarFoot { get; init; }

    [DataValue("The near arm when it does not hold the shovel.")]
    public Arm? NearArm { get; init; }

    [DataValue("The far arm when it does not hold the shovel.")]
    public Arm? FarArm { get; init; }

    [DataValue("The shovel.")]
    public ShovelPlace? Shovel { get; init; }

    [DataValue("How the near hand holds the shovel.")]
    public Grip? NearGrip { get; init; }

    [DataValue("How the far hand holds the shovel.")]
    public Grip? FarGrip { get; init; }

    [DataValue("How fast the air moves past the person, in pixels per second, besides what comes from moving over the ground.")]
    public Place? Air { get; init; }

    [DataValue("Whether the pictures from here to the next key pose are mirrored, for turning around. Left out, they are not.")]
    public bool? Mirrored { get; init; }
}

/// <summary>A picture of another movement.</summary>
internal sealed record CopiedPose
{
    [DataValue("The name of the movement.")]
    public required string Motion { get; init; }

    [DataValue("The picture. Pictures count from 0.", Minimum = 0, Maximum = 600)]
    public required float Frame { get; init; }
}

/// <summary>A place in the picture.</summary>
internal sealed record Place
{
    [DataValue("To the right, which is forward.")]
    public required float X { get; init; }

    [DataValue("Up.")]
    public required float Y { get; init; }
}

/// <summary>Where a foot is.</summary>
internal sealed record Foot
{
    [DataValue("To the right, from the middle between the feet.")]
    public required float X { get; init; }

    [DataValue("Up from the ground. A foot that is tilted is lifted by itself, so that neither the heel nor the toes are in the ground.")]
    public required float Y { get; init; }

    [DataValue("How far the toes point up, in degrees. Below 0, the heel is higher.")]
    public required float Tilt { get; init; }

    [DataValue(
        "Whether the foot stays in its place on the ground until the next key pose of this foot. It then goes back exactly as fast as "
            + "the person moves forward. Left out, it does not.")]
    public bool? Planted { get; init; }
}

/// <summary>How a free arm hangs.</summary>
internal sealed record Arm
{
    [DataValue("The upper arm, in degrees. 0 hangs down, 90 points forward, and below 0 it points back.")]
    public required float Swing { get; init; }

    [DataValue("How far the elbow is bent, in degrees. 0 is straight.")]
    public required float Bend { get; init; }

    [DataValue("How far the arm is away from the body to the side, in degrees.")]
    public required float Out { get; init; }
}

/// <summary>Where the shovel is.</summary>
internal sealed record ShovelPlace
{
    [DataValue(
        "What X and Y mean. With 'shoulder' they are the place of the near hand on the shovel, counted from the near shoulder. With "
            + "'ground' they are the place of the tip of the blade, counted from the ground in the middle between the feet.")]
    public required ShovelOrigin From { get; init; }

    [DataValue("To the right.")]
    public required float X { get; init; }

    [DataValue("Up.")]
    public required float Y { get; init; }

    [DataValue("The way from the grip to the blade, in degrees. 0 is forward, 90 is up, 180 is back and -90 is down.")]
    public required float Angle { get; init; }
}

/// <summary>From where the place of the shovel is counted.</summary>
[JsonConverter(typeof(DataEnumConverter<ShovelOrigin>))]
internal enum ShovelOrigin
{
    Shoulder,
    Ground,
}

/// <summary>How a hand holds the shovel.</summary>
internal sealed record Grip
{
    [DataValue("The place of the hand on the shovel, in pixels from the end of the grip.")]
    public required float At { get; init; }

    [DataValue("How much the hand holds the shovel. 1 is fully, and 0 is not at all. In between, it is on its way.", Minimum = 0, Maximum = 1)]
    public required float Hold { get; init; }
}
