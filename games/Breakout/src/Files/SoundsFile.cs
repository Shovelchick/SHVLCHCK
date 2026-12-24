using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of <c>sounds/sounds.json</c>: what is heard, and how loud.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "The sounds and the music of Breakout.", BreakoutJson.Default.SoundsFile);

    [DataValue("The tune that plays again and again.")]
    public required MusicSettings Music { get; init; }

    [DataValue("The sound for each thing that happens.")]
    public required EffectSounds Effects { get; init; }

    [DataValue(
        "How far to the side a sound is heard when the ball is at a side wall. 0 is always in the middle, and 1 is only on that side.",
        Minimum = 0,
        Maximum = 1)]
    public required float SideWidth { get; init; }

    [DataValue(
        "How many semitones higher each brick sounds than the one before it, until the ball touches the paddle again. An octave "
            + "has 12.",
        Minimum = 0,
        Maximum = 12)]
    public required float SemitonesPerBrick { get; init; }

    [DataValue("The most semitones that a brick can sound higher.", Minimum = 0, Maximum = 36)]
    public required float MostSemitones { get; init; }
}

/// <summary>The tune.</summary>
internal sealed record MusicSettings
{
    [DataValue("The sound file. Its end should fit to its beginning.", FileExtension = ".wav")]
    public required string File { get; init; }

    [DataValue("The volume, from 0 for silent to 1 for as loud as in the file.", Minimum = 0, Maximum = 1)]
    public required float Volume { get; init; }

    [DataValue("The volume while the game is paused.", Minimum = 0, Maximum = 1)]
    public required float PausedVolume { get; init; }
}

/// <summary>A sound for each thing that happens.</summary>
internal sealed record EffectSounds
{
    [DataValue("The ball touches the paddle.")]
    public required EffectSound Paddle { get; init; }

    [DataValue("The ball touches a wall.")]
    public required EffectSound Wall { get; init; }

    [DataValue("The ball hits a brick that does not break yet.")]
    public required EffectSound BrickHit { get; init; }

    [DataValue("A brick breaks.")]
    public required EffectSound BrickBroken { get; init; }

    [DataValue("A ball is lost, and there is another one.")]
    public required EffectSound BallLost { get; init; }

    [DataValue("A level is won, and there is another one.")]
    public required EffectSound LevelWon { get; init; }

    [DataValue("The last level is won.")]
    public required EffectSound GameWon { get; init; }

    [DataValue("The last ball is lost.")]
    public required EffectSound GameLost { get; init; }

    [DataValue("Another line of a menu is selected, or a volume changes.")]
    public required EffectSound MenuMove { get; init; }

    [DataValue("A line of a menu is chosen.")]
    public required EffectSound MenuSelect { get; init; }
}

/// <summary>A sound file and its volume.</summary>
internal sealed record EffectSound
{
    [DataValue("The sound file.", FileExtension = ".wav")]
    public required string File { get; init; }

    [DataValue("The volume, from 0 for silent to 1 for as loud as in the file.", Minimum = 0, Maximum = 1)]
    public required float Volume { get; init; }
}
