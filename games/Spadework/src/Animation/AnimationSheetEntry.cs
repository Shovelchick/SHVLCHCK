using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Animation;

/// <summary>A picture with many frames, and the animations that show them.</summary>
internal sealed record AnimationSheetEntry
{
    [DataValue(
        "The picture with all frames. They stand in rows, all have the same size, and there is nothing between them.",
        FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("How many pixels of the picture are as wide as one unit of the world.", Minimum = 1, Maximum = 1024)]
    public required float PixelsPerUnit { get; init; }

    [DataValue("The size of one frame.")]
    public required FrameEntry Frame { get; init; }

    [DataValue("The animations, by name.")]
    public required IReadOnlyDictionary<string, AnimationEntry> Animations { get; init; }
}

/// <summary>The size of every frame, and the point in it that stands on the place in the world.</summary>
internal sealed record FrameEntry
{
    [DataValue("The width in pixels.", Minimum = 1, Maximum = 4096)]
    public required int Width { get; init; }

    [DataValue("The height in pixels.", Minimum = 1, Maximum = 4096)]
    public required int Height { get; init; }

    [DataValue("The point between the feet, in pixels from the left edge. A mirrored frame turns around it.", Minimum = 0, Maximum = 4096)]
    public required float OriginX { get; init; }

    [DataValue("The point between the feet, in pixels from the top edge.", Minimum = 0, Maximum = 4096)]
    public required float OriginY { get; init; }
}

/// <summary>One animation: which frames it shows, and when.</summary>
internal sealed record AnimationEntry
{
    [DataValue(
        "How many frames are shown in a second. An animation has either this or 'framesPerUnit'.", Minimum = 0.1, Maximum = 1000)]
    public float? FramesPerSecond { get; init; }

    [DataValue(
        "How many frames are shown while the character moves one unit over the ground. Its feet then do not slide, at any speed.",
        Minimum = 0.1,
        Maximum = 1000)]
    public float? FramesPerUnit { get; init; }

    [DataValue(
        "The speed at which an animation with 'framesPerUnit' is usually seen. Only a screen that shows it on its own needs this.",
        Minimum = 0.01,
        Maximum = 1000)]
    public float? UsualUnitsPerSecond { get; init; }

    [DataValue("Whether it begins again after the last frame.")]
    public required bool Repeats { get; init; }

    [DataValue("What goes on after the last frame. Left out, the last frame stays. An animation that repeats has none.")]
    public NextEntry? Next { get; init; }

    [DataValue("Names for frames, such as 'foot-down', so that sounds, effects and rules can follow the animation.")]
    public required IReadOnlyList<MomentEntry> Moments { get; init; }

    [DataValue(
        "The frames in the order in which they are shown. Each number is a place in the picture, counted from 0 at the top left, row by "
            + "row. A frame that stays longer is named several times.")]
    public required IReadOnlyList<int> Cells { get; init; }
}

/// <summary>What goes on after an animation.</summary>
internal sealed record NextEntry
{
    [DataValue("The name of the animation.")]
    public required string Animation { get; init; }

    [DataValue("The frame with which it begins. The first one is 0.", Minimum = 0, Maximum = 100000)]
    public required int Frame { get; init; }
}

/// <summary>A name for a frame.</summary>
internal sealed record MomentEntry
{
    [DataValue(
        "The name.",
        Pattern = "^[a-z0-9]+(-[a-z0-9]+)*$",
        PatternMeaning = "lowercase letters, digits and single hyphens, such as foot-down")]
    public required string Name { get; init; }

    [DataValue("The frame. The first one is 0.", Minimum = 0, Maximum = 100000)]
    public required int Frame { get; init; }
}
