using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of a file in <c>levels/</c>.</summary>
internal sealed record LevelFile
{
    public static DataFormat<LevelFile> Format { get; } = new(
        "level", version: 1, "One level of Breakout.", BreakoutJson.Default.LevelFile);

    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue("How far a new ball moves in a second. The field is 26 wide and 16 high.", Minimum = 1, Maximum = 60)]
    public required float BallSpeed { get; init; }

    [DataValue("How much faster the ball gets each time it hits the paddle.", Minimum = 0, Maximum = 10)]
    public required float BallSpeedGain { get; init; }

    [DataValue("The ball never gets faster than this.", Minimum = 1, Maximum = 60)]
    public required float FastestBallSpeed { get; init; }

    [DataValue(
        "The bricks, as one text for each row, from the top down. At most 9 rows fit. Each letter is a brick from bricks.json, "
            + "and a dot is a gap.",
        Pattern = @"^[a-z.]{13}$",
        PatternMeaning = "13 characters, with a lowercase letter for each brick and a dot for each gap")]
    public required IReadOnlyList<string> Rows { get; init; }
}
