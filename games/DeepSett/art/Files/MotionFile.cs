using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Art.Files;

/// <summary>The contents of a file in <c>motions/</c>: a few key poses, from which the program makes every picture from every side.</summary>
internal sealed record MotionFile : IMotionTiming
{
    public const string Folder = "motions/";

    public static DataFormat<MotionFile> Format { get; } = new(
        "motion",
        version: 1,
        "One movement of the person. It has a few key poses, and the program works out every picture between them, seen from every side.",
        ArtJson.Default.MotionFile);

    [DataValue("The sheet in puppet.json that gets the pictures.")]
    public required string Sheet { get; init; }

    [DataValue("From how many sides it is drawn.")]
    public required Sides Sides { get; init; }

    [DataValue("How many pictures it has.", Minimum = 1, Maximum = 600)]
    public required int Frames { get; init; }

    [DataValue(
        "From this picture on, it is drawn only from the four sides. Seen from between them, it goes on from the nearest one there. She "
            + "has turned to a side by then, and the sheet stays small.",
        Minimum = 1,
        Maximum = 600)]
    public int? FourSidesFrom { get; init; }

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

    [DataValue("The movement that goes on after the last picture, from the same side. Left out, the last picture stays.")]
    public NextMotion? Next { get; init; }

    [DataValue("The movement that usually comes before, so that the hair and the shovel already swing at the first picture.")]
    public string? After { get; init; }

    [DataValue(
        "The left leg does the same as the right one, this many pictures later. Then only the right foot needs places.",
        Minimum = 1,
        Maximum = 600)]
    public int? LeftLegFollowsAfterFrames { get; init; }

    [DataValue("The pictures in which the blade leaves a streak behind it. Left out, it never does.")]
    public StreakFrames? Streak { get; init; }

    [DataValue("Names for moments, such as a foot that touches the ground, so that sounds and effects can follow them.")]
    public required IReadOnlyList<Moment> Moments { get; init; }

    [DataValue(
        "The key poses, from the first picture to the last. Each one names only what it changes. Everything else moves on toward the "
            + "next key pose that names it.")]
    public required IReadOnlyList<KeyPose> Keys { get; init; }

    [DataValue(
        "Key poses that count instead when she is seen from the front or from behind. A value that is named here follows only these "
            + "key poses then, and between the sides the two mix. Steps toward the viewer look too long without this.")]
    public IReadOnlyList<KeyPose>? KeysFromFront { get; init; }
}

/// <summary>When the blade leaves a streak behind it.</summary>
internal sealed record StreakFrames
{
    [DataValue("The first picture. Pictures count from 0.", Minimum = 0, Maximum = 600)]
    public required int From { get; init; }

    [DataValue("The last picture.", Minimum = 0, Maximum = 600)]
    public required int To { get; init; }
}

/// <summary>From how many sides a movement is drawn.</summary>
[JsonConverter(typeof(DataEnumConverter<Sides>))]
internal enum Sides
{
    /// <summary>Down, right, up and left.</summary>
    Four,

    /// <summary>Those and three more between each two of them.</summary>
    Sixteen,
}

/// <summary>How the person stands at one moment. Only what is named changes. All sizes are in pixels, and all angles in degrees.</summary>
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

    [DataValue("The middle of the hips. X is forward from the middle between the feet, Y up from the ground, and 'side' to her right.")]
    public Place? Hips { get; init; }

    [DataValue("How far the whole person except the feet is turned to her left.")]
    public float? Turn { get; init; }

    [DataValue("How far only the hips are turned to her left, more than 'turn'.")]
    public float? HipTwist { get; init; }

    [DataValue("How far only the shoulders are turned to her left, more than 'turn'.")]
    public float? ShoulderTwist { get; init; }

    [DataValue("How far the right hip is lower than the left one, as an angle.")]
    public float? HipDrop { get; init; }

    [DataValue("How far the right shoulder is lower than the left one, as an angle.")]
    public float? ShoulderDrop { get; init; }

    [DataValue("How far the body leans forward.")]
    public float? Lean { get; init; }

    [DataValue("How far the body leans to her right.")]
    public float? LeanRight { get; init; }

    [DataValue("How far the back is bent. The shoulders lean this much more than the hips.")]
    public float? Curl { get; init; }

    [DataValue("How far the shoulders are pulled up, in pixels.")]
    public float? Shrug { get; init; }

    [DataValue("How far the head looks up.")]
    public float? HeadTilt { get; init; }

    [DataValue("How far the head is turned to her left, more than 'turn'.")]
    public float? HeadTurn { get; init; }

    [DataValue("How far the head leans to her right.")]
    public float? HeadLean { get; init; }

    [DataValue("The eyes. 0 is open and 1 is closed.", Minimum = 0, Maximum = 1)]
    public float? EyesClosed { get; init; }

    [DataValue("The ball of the right foot.")]
    public Foot? RightFoot { get; init; }

    [DataValue("The ball of the left foot.")]
    public Foot? LeftFoot { get; init; }

    [DataValue("The right arm when it does not hold the shovel.")]
    public Arm? RightArm { get; init; }

    [DataValue("The left arm when it does not hold the shovel.")]
    public Arm? LeftArm { get; init; }

    [DataValue("The shovel.")]
    public ShovelPlace? Shovel { get; init; }

    [DataValue("How the right hand holds the shovel.")]
    public Grip? RightGrip { get; init; }

    [DataValue("How the left hand holds the shovel.")]
    public Grip? LeftGrip { get; init; }

    [DataValue("How fast the air moves past the person, in pixels per second, besides what comes from moving over the ground.")]
    public Place? Air { get; init; }

    [DataValue("How far she has rolled forward, head over heels. 360 is once around.")]
    public float? Roll { get; init; }

    [DataValue("The height of the middle around which she rolls.")]
    public float? RollHeight { get; init; }
}

/// <summary>A picture of another movement.</summary>
internal sealed record CopiedPose
{
    [DataValue("The name of the movement.")]
    public required string Motion { get; init; }

    [DataValue("The picture. Pictures count from 0.", Minimum = 0, Maximum = 600)]
    public required float Frame { get; init; }

    [DataValue("What to take. Left out, it is everything.")]
    public IReadOnlyList<PosePart>? Only { get; init; }
}

/// <summary>A part of the pose.</summary>
[JsonConverter(typeof(DataEnumConverter<PosePart>))]
internal enum PosePart
{
    /// <summary>The hips, the back, the shoulders and the head.</summary>
    Body,
    RightFoot,
    LeftFoot,
    RightArm,
    LeftArm,

    /// <summary>The shovel, and how both hands hold it.</summary>
    Shovel,
}

/// <summary>A place, or a way from one.</summary>
internal sealed record Place
{
    [DataValue("Forward.")]
    public required float X { get; init; }

    [DataValue("Up.")]
    public required float Y { get; init; }

    [DataValue("To her right. Left out, it is 0.")]
    public float? Side { get; init; }
}

/// <summary>Where a foot is.</summary>
internal sealed record Foot
{
    [DataValue("Forward from the middle between the feet.")]
    public required float X { get; init; }

    [DataValue("Up from the ground. A foot that is tilted is lifted by itself, so that neither the heel nor the toes are in the ground.")]
    public required float Y { get; init; }

    [DataValue("How far the foot is from the middle to its own side.")]
    public required float Side { get; init; }

    [DataValue("How far the toes point up, in degrees. Below 0, the heel is higher.")]
    public required float Tilt { get; init; }

    [DataValue("How far the toes point to the foot's own side, in degrees. Left out, it is 0.")]
    public float? Out { get; init; }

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

    [DataValue("How far the arm is away from the body to its own side, in degrees.")]
    public required float Out { get; init; }

    [DataValue("How far the forearm points to the middle of the body instead, in degrees. Left out, it is 0.")]
    public float? In { get; init; }
}

/// <summary>Where the shovel is.</summary>
internal sealed record ShovelPlace
{
    [DataValue(
        "What the place means. With 'shoulder' it is the place of the right hand on the shovel, counted from the right shoulder. With "
            + "'ground' it is the place of the tip of the blade, counted from the ground in the middle between the feet.")]
    public required ShovelOrigin From { get; init; }

    [DataValue("Forward.")]
    public required float X { get; init; }

    [DataValue("Up.")]
    public required float Y { get; init; }

    [DataValue("To her right.")]
    public required float Side { get; init; }

    [DataValue(
        "To which side the way from the grip to the blade points, seen from above, in degrees. 0 is forward, 90 is to her right, 180 "
            + "is back and -90 is to her left.")]
    public required float Turn { get; init; }

    [DataValue("How far that way points up, in degrees. 90 is straight up, and -90 straight down.")]
    public required float Lift { get; init; }

    [DataValue("How far the blade is turned around the handle, in degrees. At 0 the side that carries the earth is up. Left out, it is 0.")]
    public float? Around { get; init; }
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
