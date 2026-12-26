using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>rules.json</c>: the courses of the game and its rules.</summary>
internal sealed record RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<RulesFile> Format { get; } = new(
        "rules", version: 2, "The courses of the game and its rules.", MarbleRunJson.Default.RulesFile);

    [DataValue("The courses, in the order in which they are played.", FileExtension = ".json")]
    public required IReadOnlyList<string> Courses { get; init; }

    [DataValue(
        "How long the screen after a finish or a loss ignores the player, in seconds. So a button that was meant for the game "
            + "chooses nothing there.",
        Minimum = 0,
        Maximum = 10)]
    public required float SecondsBeforeGoingOn { get; init; }

    [DataValue(
        "How far above a checkpoint or the finish a marble still counts, in units. A marble that flies over higher than this is "
            + "not noticed.",
        Minimum = 0.5,
        Maximum = 1000)]
    public required float ZoneHeight { get; init; }
}
