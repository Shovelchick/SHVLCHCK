using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>sounds/sounds.json</c>: what is heard, and how loud.</summary>
internal sealed record SoundsFile
{
    public const string FileName = "sounds/sounds.json";

    public static DataFormat<SoundsFile> Format { get; } = new(
        "sounds", version: 1, "The sounds of Spadework.", SpadeworkJson.Default.SoundsFile);

    [DataValue("Each step of the hero.")]
    public required SoundEntry Step { get; init; }

    [DataValue(
        "How much higher or lower a step can sound than in its file, so that they are not all alike. 0.1 is a tenth.",
        Minimum = 0,
        Maximum = 0.5)]
    public required float StepPitchRange { get; init; }

    [DataValue("The shortest time from one step sound to the next, in seconds.", Minimum = 0, Maximum = 2)]
    public required float SecondsBetweenSteps { get; init; }

    [DataValue("She jumps.")]
    public required SoundEntry Jump { get; init; }

    [DataValue("She lands.")]
    public required SoundEntry Land { get; init; }

    [DataValue("She swings the shovel.")]
    public required SoundEntry Swing { get; init; }

    [DataValue("The blade takes loose earth away.")]
    public required SoundEntry Dig { get; init; }

    [DataValue("The blade hits ground that never breaks.")]
    public required SoundEntry Clank { get; init; }

    [DataValue("She jumps on a creature.")]
    public required SoundEntry Stomp { get; init; }

    [DataValue("Something hurts her.")]
    public required SoundEntry Hurt { get; init; }

    [DataValue("That was her last hit, and she goes back to the checkpoint.")]
    public required SoundEntry Beaten { get; init; }

    [DataValue("She fell out of the level.")]
    public required SoundEntry Fall { get; init; }

    [DataValue("She collects a seed.")]
    public required SoundEntry Seed { get; init; }

    [DataValue("She finds the golden egg.")]
    public required SoundEntry GoldenEgg { get; init; }

    [DataValue("She reaches a checkpoint.")]
    public required SoundEntry Checkpoint { get; init; }

    [DataValue("She reaches the exit.")]
    public required SoundEntry Exit { get; init; }

    [DataValue("Another line of a menu is selected, or a setting changes.")]
    public required SoundEntry MenuMove { get; init; }

    [DataValue("A line of a menu is chosen, or the player goes back or pauses.")]
    public required SoundEntry MenuSelect { get; init; }
}
