using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Art.Files;

/// <summary>The contents of <c>puppet.json</c>: how large the parts of a person are, and what shape they have.</summary>
internal sealed record PuppetFile
{
    public const string FileName = "puppet.json";

    public static DataFormat<PuppetFile> Format { get; } = new(
        "puppet",
        version: 1,
        "The parts of a person who is seen from above at a slant. All sizes are in pixels. The parts are solid, so the program can "
            + "draw them from every side. Three numbers are a place: forward, up and to her right.",
        ArtJson.Default.PuppetFile);

    [DataValue("The size of the pictures of each sheet. The name is also the name of the picture that the game reads.")]
    public required IReadOnlyDictionary<string, FrameSize> Sheets { get; init; }

    [DataValue(
        "How much of what is farther away shows higher up in the picture. At 0 she is seen exactly from the front, and at 1 as much "
            + "from above as from the front. Her feet always move over the picture as far as the ground does.",
        Minimum = 0.1,
        Maximum = 1)]
    public required float Slant { get; init; }

    [DataValue("The lengths of the bones.")]
    public required BoneSizes Bones { get; init; }

    [DataValue("A leg from the hip (0) to the knee (1) and the ankle (2).")]
    public required RoundPart Leg { get; init; }

    [DataValue("An arm from the shoulder (0) to the elbow (1) and the hand (2).")]
    public required RoundPart Arm { get; init; }

    [DataValue("The body from the neck (0) to the waist (1) and the hips (2).")]
    public required RoundPart Body { get; init; }

    [DataValue("The neck from the body (0) to the head (1).")]
    public required RoundPart Neck { get; init; }

    [DataValue("The boot behind the ball of the foot. Its middle is the ball of the foot on the ground.")]
    public required SolidPart Boot { get; init; }

    [DataValue("The front of the boot, which stays flat on the ground when the heel is up.")]
    public required SolidPart BootTip { get; init; }

    [DataValue("The head. Its middle is where it sits on the neck.")]
    public required SolidPart Head { get; init; }

    [DataValue("Hair that swings.")]
    public required IReadOnlyList<HairPart> Hair { get; init; }

    [DataValue("The shovel. Forward is from the end of the grip to the blade, and up is the side of the blade that carries the earth.")]
    public required ShovelPart Shovel { get; init; }

    [DataValue("The curved streak behind a fast blade.")]
    public required StreakPart Streak { get; init; }

    [DataValue(
        "How much darker the arm and the leg on the far side are when she is seen from the side.", Minimum = 0, Maximum = 1)]
    public required float FarSideShade { get; init; }

    [DataValue("A part needs to be this much nearer than what is behind it to have a line at its edge.", Minimum = 0, Maximum = 20)]
    public required float LineDepth { get; init; }
}

/// <summary>The lengths of the bones, in pixels.</summary>
internal sealed record BoneSizes
{
    [DataValue("From the hip to the knee.", Minimum = 1, Maximum = 100)]
    public required float Thigh { get; init; }

    [DataValue("From the knee to the ankle.", Minimum = 1, Maximum = 100)]
    public required float Shin { get; init; }

    [DataValue("How far the ankle is behind the ball of the foot.", Minimum = 0, Maximum = 50)]
    public required float AnkleBack { get; init; }

    [DataValue("How far the ankle is above the ground.", Minimum = 0, Maximum = 50)]
    public required float AnkleHeight { get; init; }

    [DataValue("How far the end of the heel is behind the ball of the foot.", Minimum = 0, Maximum = 50)]
    public required float HeelBack { get; init; }

    [DataValue("How far the tip of the boot is in front of the ball of the foot.", Minimum = 0, Maximum = 50)]
    public required float ToesFront { get; init; }

    [DataValue("From the hips to the neck.", Minimum = 1, Maximum = 100)]
    public required float Spine { get; init; }

    [DataValue("From the body to the head.", Minimum = 0, Maximum = 50)]
    public required float Neck { get; init; }

    [DataValue("From the shoulder to the elbow.", Minimum = 1, Maximum = 100)]
    public required float UpperArm { get; init; }

    [DataValue("From the elbow to the hand.", Minimum = 1, Maximum = 100)]
    public required float Forearm { get; init; }

    [DataValue("How far each hip is from the middle.", Minimum = 0, Maximum = 50)]
    public required float HipWidth { get; init; }

    [DataValue("How far each shoulder is from the middle.", Minimum = 0, Maximum = 50)]
    public required float ShoulderWidth { get; init; }

    [DataValue("How far the shoulders are below the neck.", Minimum = 0, Maximum = 50)]
    public required float ShoulderDrop { get; init; }
}

/// <summary>A round part along one or more bones.</summary>
internal sealed record RoundPart
{
    [DataValue(
        "How thick it is. Each entry is [place along the bones, thickness in front, thickness behind, thickness to the sides], all "
            + "from the bone to the edge.")]
    public required IReadOnlyList<IReadOnlyList<float>> Thickness { get; init; }

    [DataValue("What it is made of, from the start to the end.")]
    public required IReadOnlyList<Band> Bands { get; init; }

    [DataValue("Thin lines on it, such as folds.")]
    public required IReadOnlyList<SurfaceLine> Lines { get; init; }

    [DataValue("How far from its start it has no line around it, so that it grows out of the part below.", Minimum = 0, Maximum = 200)]
    public required float OpenStart { get; init; }
}

/// <summary>A line, one pixel wide, on a round part.</summary>
internal sealed record SurfaceLine
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How bright it is.")]
    public required Tone Tone { get; init; }

    [DataValue(
        "The corners of the line. Each is [place along the bones, angle around them in degrees]. At 0 it is in front, at 90 on the "
            + "outer side of an arm or a leg and on the right side of the body, and at 180 behind.")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }
}

/// <summary>A part of the hair that hangs down and swings.</summary>
internal sealed record HairPart
{
    [DataValue("What it is made of, from the head to the end. The place counts joints, so 1 is the second joint.")]
    public required IReadOnlyList<Band> Bands { get; init; }

    [DataValue("Where it is tied to the head: forward, up and to her right.")]
    public required IReadOnlyList<float> Tie { get; init; }

    [DataValue("Where it wants to go from there: forward, up and to her right.")]
    public required IReadOnlyList<float> Direction { get; init; }

    [DataValue("The distance between two joints.", Minimum = 0.5, Maximum = 50)]
    public required float JointDistance { get; init; }

    [DataValue("How thick it is at each joint, from the middle to the edge. There are as many joints as numbers.")]
    public required IReadOnlyList<float> Thickness { get; init; }

    [DataValue("How strongly it goes back to its direction. A high number is stiff.", Minimum = 0, Maximum = 5000)]
    public required float Stiffness { get; init; }

    [DataValue("How far each joint can bend, in degrees.", Minimum = 1, Maximum = 180)]
    public required float MostBend { get; init; }

    [DataValue("How strongly the air holds it back.", Minimum = 0, Maximum = 100)]
    public required float AirDrag { get; init; }

    [DataValue("How strongly it falls, in pixels per second, each second.", Minimum = 0, Maximum = 10000)]
    public required float Gravity { get; init; }

    [DataValue(
        "How far each piece points down at least, in degrees. When she runs down, hair that flies level behind her would stick up "
            + "above her head in the picture.",
        Minimum = -90,
        Maximum = 90)]
    public required float LeastFall { get; init; }

    [DataValue("How far it stays behind the middle of the shoulders, so that it does not go through her back.", Minimum = 0, Maximum = 50)]
    public required float BehindBack { get; init; }
}

/// <summary>The shovel.</summary>
internal sealed record ShovelPart
{
    [DataValue("From the end of the grip to the tip of the blade.", Minimum = 1, Maximum = 200)]
    public required float Length { get; init; }

    [DataValue("How often it would swing in a second when it is let go.", Minimum = 0.1, Maximum = 30)]
    public required float SwingsPerSecond { get; init; }

    [DataValue("How fast the swinging ends. 1 stops it without swinging back.", Minimum = 0, Maximum = 5)]
    public required float SwingDamping { get; init; }

    [DataValue("How strongly the blade falls behind when the hand goes up or down.", Minimum = 0, Maximum = 5)]
    public required float Weight { get; init; }

    [DataValue("What it looks like.")]
    public required SolidPart Shape { get; init; }
}

/// <summary>The streak behind a fast blade.</summary>
internal sealed record StreakPart
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("Where it begins and ends along the shovel, from the end of the grip.")]
    public required IReadOnlyList<float> Along { get; init; }

    [DataValue("The pictures over which it fades.", Minimum = 0, Maximum = 20)]
    public required float Frames { get; init; }

    [DataValue("How many pixels the blade has to move with each picture to leave a streak.", Minimum = 0, Maximum = 200)]
    public required float LeastSpeed { get; init; }
}
