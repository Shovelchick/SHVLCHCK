using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of a file in <c>levels/</c>.</summary>
internal sealed record LevelFile
{
    public static DataFormat<LevelFile> Format { get; } = new(
        "level", version: 1, "One level of Breakout.", BreakoutJson.Default.LevelFile);

    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue("How far a new ball moves in a second, in the unit of field.json.", Minimum = 1, Maximum = 60)]
    public required float BallSpeed { get; init; }

    [DataValue("How much faster the ball gets each time it hits the paddle.", Minimum = 0, Maximum = 10)]
    public required float BallSpeedGain { get; init; }

    [DataValue("The ball never gets faster than this.", Minimum = 1, Maximum = 60)]
    public required float FastestBallSpeed { get; init; }

    [DataValue(
        "The bricks, as one text for each row, from the top down. Each letter is a brick from bricks.json, and a dot is a gap. "
            + "Every row needs as many characters as 'brickColumns' in field.json says.",
        Pattern = @"^[a-z.]+$",
        PatternMeaning = "only lowercase letters for bricks and dots for gaps")]
    public required IReadOnlyList<string> Rows { get; init; }
}
