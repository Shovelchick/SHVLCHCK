using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of <c>bricks.json</c>: the kinds of bricks that levels can use.</summary>
internal sealed record BricksFile
{
    public const string FileName = "bricks.json";

    public static DataFormat<BricksFile> Format { get; } = new(
        "bricks", version: 1, "The kinds of bricks that the levels of Breakout can use.", BreakoutJson.Default.BricksFile);

    [DataValue("The kinds of bricks, each with a name of your choice.")]
    public required IReadOnlyDictionary<string, BrickType> Types { get; init; }
}

/// <summary>One kind of brick.</summary>
internal sealed record BrickType
{
    [DataValue(
        "The letter that stands for this brick in the rows of a level.",
        Pattern = "^[a-z]$",
        PatternMeaning = "one lowercase letter")]
    public required string Letter { get; init; }

    [DataValue("The color.")]
    public required Color Color { get; init; }

    [DataValue("How many times the ball must hit it.", Minimum = 1, Maximum = 9)]
    public required int Hits { get; init; }

    [DataValue("The points for breaking it.", Minimum = 0, Maximum = 1000)]
    public required int Points { get; init; }
}
