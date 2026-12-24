using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of the player's <c>high-scores.json</c>.</summary>
internal sealed record HighScoresFile
{
    public const string FileName = "high-scores.json";

    public static DataFormat<HighScoresFile> Format { get; } = new(
        "high-scores", version: 1, "The best games of a player of Breakout.", BreakoutJson.Default.HighScoresFile);

    [DataValue("The best games, with the highest score first.")]
    public required IReadOnlyList<HighScore> Scores { get; init; }
}

/// <summary>One of the best games.</summary>
internal sealed record HighScore
{
    [DataValue("The points.", Minimum = 1)]
    public required int Score { get; init; }

    [DataValue("The last level that was reached. The first one is 1.", Minimum = 1)]
    public required int Level { get; init; }
}
