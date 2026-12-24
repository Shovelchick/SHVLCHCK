using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>hud.json</c>: the text on the screen during the game.</summary>
internal sealed record HudFile
{
    public const string FileName = "hud.json";

    public static DataFormat<HudFile> Format { get; } = new(
        "hud", version: 1, "The text on the screen during the game.", MarbleRunJson.Default.HudFile);

    [DataValue("The font of the text.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The color of the text.")]
    public required Color TextColor { get; init; }

    [DataValue("The color of the shadow under the text, which keeps it readable over the course.")]
    public required Color ShadowColor { get; init; }

    [DataValue("The color of the time when little is left.")]
    public required Color WarningColor { get; init; }

    [DataValue("The time turns to the warning color when this many seconds are left.", Minimum = 0, Maximum = 3600)]
    public required float WarningSeconds { get; init; }

    [DataValue("How high a line of small text is, as a part of the height of the window.", Minimum = 0.01, Maximum = 0.5)]
    public required float LineHeight { get; init; }

    [DataValue("How high the time and the large messages are, as a part of the height of the window.", Minimum = 0.01, Maximum = 0.5)]
    public required float LargeLineHeight { get; init; }

    [DataValue("How long the message of a checkpoint stays.", Minimum = 0, Maximum = 60)]
    public required float CheckpointSeconds { get; init; }

    [DataValue("The words on the screen.")]
    public required HudWords Words { get; init; }
}

/// <summary>The words on the screen.</summary>
internal sealed record HudWords
{
    [DataValue("Shown before the first push, while the clock does not run yet.")]
    public required string Ready { get; init; }

    [DataValue("Shown when the marble reaches a checkpoint.")]
    public required string Checkpoint { get; init; }

    [DataValue("Shown when the marble reaches the finish.")]
    public required string Finished { get; init; }

    [DataValue("Shown under 'finished' when another course follows.")]
    public required string NextCourse { get; init; }

    [DataValue("Shown when the last course is finished.")]
    public required string AllFinished { get; init; }

    [DataValue("Shown under 'allFinished'.")]
    public required string BeginAgain { get; init; }

    [DataValue("Shown when the time runs out.")]
    public required string Lost { get; init; }

    [DataValue("Shown under 'lost'.")]
    public required string TryAgain { get; init; }
}
