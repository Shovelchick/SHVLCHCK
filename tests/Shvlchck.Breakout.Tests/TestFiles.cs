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
        PaddleThickness = 0.6f,
        PaddleAboveBottom = 1.5f,
        PaddleSpeed = 24f,
        PaddleMouseSpeed = 60f,
        BallSize = 0.6f,
        WidestBounceDegrees = 60f,
        LaunchDegrees = 0f,
        PaddleHitsBeforeLoopHelp = 6,
        LoopHelpDegrees = 5f,
        SecondsBeforeGoingOn = 0.5f,
    };

    /// <summary>The field is 26 wide and 16 high, and a brick is 2 wide and 1 high. The middle is at 0.</summary>
    public static FieldFile FieldFile { get; } = new()
    {
        Width = 26f,
        Height = 16f,
        WallThickness = 0.5f,
        StatusHeight = 1.5f,
        SideMargin = 0.5f,
        BrickColumns = 13,
        BrickHeight = 1f,
        SpaceAboveBricks = 1.5f,
        SpaceBelowBricks = 3f,
    };

    public static Field Field { get; } = new(FieldFile, Rules);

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
        return Level.Create("test.json", CreateLevelFile(rows), Bricks, Field);
    }

    public static Court CreateCourt(params string[] rows)
    {
        return new Court(CreateLevel(rows), Rules, Field, new Paddle(Field, Rules));
    }
}
