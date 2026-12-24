using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>sounds/sounds.json</c>: what is heard, and how loud.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "The sounds and the music of Marble Run.", MarbleRunJson.Default.SoundsFile);

    [DataValue("The tune that plays again and again.")]
    public required MusicSettings Music { get; init; }

    [DataValue("The sound that is heard while the marble rolls.")]
    public required RollingSettings Rolling { get; init; }

    [DataValue("The sounds of a marble that hits something.")]
    public required HitSettings Hits { get; init; }

    [DataValue("The sound for each thing that happens.")]
    public required EventSounds Events { get; init; }

    /// <summary>Finds mistakes that a schema cannot express.</summary>
    /// <exception cref="ShvlchckException">
    /// Thrown when two numbers are the wrong way around.
    /// </exception>
    public void ThrowIfWrong()
    {
        ThrowIfNotAbove(Rolling.FastestSpeed, Rolling.SlowestSpeed, "'fastestSpeed'", "'slowestSpeed'");
        ThrowIfNotAbove(Hits.StrongestHit, Hits.WeakestHit, "'strongestHit'", "'weakestHit'");
    }

    private static void ThrowIfNotAbove(float larger, float smaller, string largerName, string smallerName)
    {
        if (larger <= smaller)
        {
            throw DataMistake.In(FileName, $"{largerName} is {larger}, but it must be more than {smallerName}, which is {smaller}.");
        }
    }
}

/// <summary>The tune.</summary>
internal sealed record MusicSettings
{
    [DataValue("The sound file. Its end should fit to its beginning.", FileExtension = ".wav")]
    public required string File { get; init; }

    [DataValue("The volume while playing, from 0 for silent to 1 for as loud as in the file.", Minimum = 0, Maximum = 1)]
    public required float Volume { get; init; }

    [DataValue("The volume while a menu is on the screen.", Minimum = 0, Maximum = 1)]
    public required float MenuVolume { get; init; }
}

/// <summary>How the rolling sound follows the speed of the marble. In the air and at rest it is silent.</summary>
internal sealed record RollingSettings
{
    [DataValue("The sound file. Its end should fit to its beginning.", FileExtension = ".wav")]
    public required string File { get; init; }

    [DataValue("The volume at the fastest speed, from 0 for silent to 1 for as loud as in the file.", Minimum = 0, Maximum = 1)]
    public required float Volume { get; init; }

    [DataValue("At this speed and below it is silent. A speed is in units per second, and a tile is 2 wide.", Minimum = 0, Maximum = 100)]
    public required float SlowestSpeed { get; init; }

    [DataValue("At this speed and above it is as loud and as high as it gets.", Minimum = 0, Maximum = 100)]
    public required float FastestSpeed { get; init; }

    [DataValue("How high it sounds at the slowest speed. 1 is as in the file, and 0.5 is one octave lower.", Minimum = 0.125, Maximum = 8)]
    public required float LowestPitch { get; init; }

    [DataValue("How high it sounds at the fastest speed. 2 is one octave higher than in the file.", Minimum = 0.125, Maximum = 8)]
    public required float HighestPitch { get; init; }

    [DataValue(
        "How long it takes to go from silent to its full volume or back, in seconds. With 0, a marble that hops a little stutters.",
        Minimum = 0,
        Maximum = 5)]
    public required float FadeSeconds { get; init; }
}

/// <summary>The sounds of hits. The harder a hit is, the louder it sounds.</summary>
internal sealed record HitSettings
{
    [DataValue(
        "A hit that changes the marble's speed by less than this many units per second is silent. Rolling over a seam or along a "
            + "wall is such a hit.",
        Minimum = 0,
        Maximum = 100)]
    public required float WeakestHit { get; init; }

    [DataValue("A hit that changes the marble's speed by this much or more has the full volume.", Minimum = 0, Maximum = 100)]
    public required float StrongestHit { get; init; }

    [DataValue("How loud the weakest hit is, as a part of the full volume.", Minimum = 0, Maximum = 1)]
    public required float QuietestShare { get; init; }

    [DataValue("How long after a hit the next one of the same kind can be heard, in seconds.", Minimum = 0, Maximum = 5)]
    public required float SecondsBetween { get; init; }

    [DataValue(
        "How far to the side a hit on the left or right of the marble is heard. 0 is always in the middle, and 1 is only on that side.",
        Minimum = 0,
        Maximum = 1)]
    public required float SideWidth { get; init; }

    [DataValue("The marble lands on the ground.")]
    public required SoundEntry Ground { get; init; }

    [DataValue("The marble hits a wall.")]
    public required SoundEntry Wall { get; init; }

    [DataValue("The marble lands on a platform or hits its side.")]
    public required SoundEntry Platform { get; init; }

    [DataValue("The marble hits another marble.")]
    public required SoundEntry Marble { get; init; }

    [DataValue("The marble hits a bumper.")]
    public required SoundEntry Bumper { get; init; }
}

/// <summary>A sound for each thing that happens.</summary>
internal sealed record EventSounds
{
    [DataValue("The marble fell off the course.")]
    public required SoundEntry Fall { get; init; }

    [DataValue("The marble reaches a new checkpoint.")]
    public required SoundEntry Checkpoint { get; init; }

    [DataValue("One of the last seconds begins. 'warningSeconds' in hud.json says how many there are.")]
    public required SoundEntry LastSecond { get; init; }

    [DataValue("The marble reaches the finish.")]
    public required SoundEntry Finish { get; init; }

    [DataValue("The time runs out.")]
    public required SoundEntry Lose { get; init; }

    [DataValue("Another line of a menu is selected, or a setting changes.")]
    public required SoundEntry MenuMove { get; init; }

    [DataValue("A line of a menu is chosen, or the player goes back or pauses.")]
    public required SoundEntry MenuSelect { get; init; }
}
