namespace Shvlchck.Core.Input;

/// <summary>The contents of an input recording. It lists only what changed, so that people and AI models can read it.</summary>
internal sealed record RecordingFile
{
    public static DataFormat<RecordingFile> Format { get; } = new(
        "input-recording", version: 1, "What a player did in a game, step by step.", EngineJson.Default.RecordingFile);

    [DataValue("How many simulation steps made one second of game time.", Minimum = 1, Maximum = 1000)]
    public required int StepsPerSecond { get; init; }

    [DataValue("The seed that the game's random numbers started with. It is 0 when it is left out.", Minimum = 0)]
    public int? Seed { get; init; }

    [DataValue("How many simulation steps the recording has.", Minimum = 0)]
    public required int StepCount { get; init; }

    [DataValue("The names of all actions that the game had.")]
    public required IReadOnlyList<string> Actions { get; init; }

    [DataValue("What changed, in the order of the steps. Everything else stays as it was.")]
    public required IReadOnlyList<RecordedChange> Changes { get; init; }
}

/// <summary>What was different in one step from the step before.</summary>
internal sealed record RecordedChange
{
    [DataValue("The number of the step. The first one is 0.", Minimum = 0)]
    public required int Step { get; init; }

    [DataValue("The actions that changed, with their new strength from 0 to 1. All strengths are 0 before the first step.", Minimum = 0, Maximum = 1)]
    public IReadOnlyDictionary<string, float>? Strengths { get; init; }

    [DataValue("The new place of the mouse.")]
    public RecordedPointer? Pointer { get; init; }

    [DataValue("The new size of the picture.")]
    public WindowSize? Screen { get; init; }

    [DataValue("True when the window lost the focus just before this step. It counts for this step only.")]
    public bool? FocusLost { get; init; }

    [DataValue(
        "The paths of the files that were dragged onto the window just before this step. They count for this step only. A path can "
            + "begin at the folder of the recording. The recording does not hold what is in the files.")]
    public IReadOnlyList<string>? DroppedFiles { get; init; }
}

/// <summary>A place in the picture.</summary>
internal sealed record RecordedPointer
{
    [DataValue("The distance from the left side of the picture, in pixels.")]
    public required float X { get; init; }

    [DataValue("The distance from the top of the picture, in pixels.")]
    public required float Y { get; init; }
}
