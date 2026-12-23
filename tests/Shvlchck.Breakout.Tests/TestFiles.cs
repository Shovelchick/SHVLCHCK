using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>Simple rules, bricks and levels, so that tests do not depend on how the real game is tuned.</summary>
internal static class TestFiles
{
    public const float StepSeconds = 1f / 60f;

    public static RulesFile Rules { get; } = new()
    {
        Levels = [],
        Lives = 3,
        PaddleWidth = 4f,
        PaddleSpeed = 24f,
        PaddleMouseSpeed = 60f,
        WidestBounceDegrees = 60f,
        LaunchDegrees = 0f,
    };

    /// <summary>The letter a takes one hit and gives 10 points, and b takes two hits and gives 50.</summary>
    public static BricksFile Bricks { get; } = new()
    {
        Types = new Dictionary<string, BrickType>
        {
            ["weak"] = new() { Letter = "a", Color = Color.White, Hits = 1, Points = 10 },
            ["strong"] = new() { Letter = "b", Color = Color.White, Hits = 2, Points = 50 },
        },
    };

    public static LevelFile CreateLevelFile(params string[] rows)
    {
        return new LevelFile
        {
            Background = Color.Black,
            BallSpeed = 12f,
            BallSpeedGain = 0f,
            FastestBallSpeed = 60f,
            Rows = rows,
        };
    }

    public static Level CreateLevel(params string[] rows)
    {
        return Level.Create("test.json", CreateLevelFile(rows), Bricks);
    }

    public static Court CreateCourt(params string[] rows)
    {
        return new Court(CreateLevel(rows), Rules, new Paddle(Rules));
    }
}
