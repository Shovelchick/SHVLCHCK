using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>rules.json</c>: the courses of the game and how they follow each other.</summary>
internal sealed record RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<RulesFile> Format { get; } = new(
        "rules", version: 1, "The courses of the game and how they follow each other.", MarbleRunJson.Default.RulesFile);

    [DataValue("The courses, in the order in which they are played.", FileExtension = ".json")]
    public required IReadOnlyList<string> Courses { get; init; }

    [DataValue(
        "How long the game waits after a finish before the next course starts. The continue action starts it sooner.",
        Minimum = 0,
        Maximum = 600)]
    public required float SecondsBeforeNextCourse { get; init; }

    [DataValue(
        "How far above a checkpoint or the finish a marble still counts, in units. A marble that flies over higher than this is "
            + "not noticed.",
        Minimum = 0.5,
        Maximum = 1000)]
    public required float ZoneHeight { get; init; }
}
