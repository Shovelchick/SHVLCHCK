using Shvlchck.Core;
using Shvlchck.Games.Pong;

namespace Shvlchck.Pong.Tests;

/// <summary>The rules on their own, with numbers of the test's own, so that tuning the game does not break these.</summary>
public sealed class MatchTests
{
    private const float StepSeconds = 1f / 60f;

    /// <summary>Serves are level, and the computer stands still unless a test changes it.</summary>
    private static readonly RulesFile LevelRules = new()
    {
        WinningScore = 3,
        FieldWidth = 16f,
        FieldHeight = 9f,
        PaddleDistance = 7f,
        PaddleWidth = 0.3f,
        PaddleHeight = 2f,
        PlayerPaddleSpeed = 10f,
        ComputerPaddleSpeed = 0f,
        ComputerAimError = 0f,
        BallSize = 0.4f,
        BallStartSpeed = 8f,
        BallSpeedGain = 1f,
        BallMaxSpeed = 10f,
        MaxServeAngleDegrees = 0f,
        MaxBounceAngleDegrees = 60f,
        SecondsBeforeServe = 0.5f,
        SecondsBeforeLeavingResult = 1f,
    };

    [Fact]
    public void TheBallWaitsBeforeAServe()
    {
        Match match = NewMatch(LevelRules);

        Play(match, steps: 20);

        Assert.True(match.IsServing);
        Assert.Equal((0f, 0f), (match.Ball.X, match.Ball.Y));
    }

    [Fact]
    public void APaddleSendsTheBallBackFaster()
    {
        Match match = NewMatch(LevelRules);

        PlayUntil(match, () => match.HasHitPaddle);

        float speed = MathF.Sqrt((match.Ball.VelocityX * match.Ball.VelocityX) + (match.Ball.VelocityY * match.Ball.VelocityY));
        Assert.Equal(9f, speed, tolerance: 0.001f);
    }

    [Fact]
    public void TheBallNeverGetsFasterThanTheFastest()
    {
        Match match = NewMatch(LevelRules);

        for (int hits = 0; hits < 5; hits++)
        {
            PlayUntil(match, () => match.HasHitPaddle);
        }

        Assert.Equal(10f, Math.Abs(match.Ball.VelocityX), tolerance: 0.001f);
    }

    [Fact]
    public void AVeryFastBallDoesNotPassThroughAPaddle()
    {
        Match match = NewMatch(LevelRules with { BallStartSpeed = 600f, BallMaxSpeed = 600f });

        PlayUntil(match, () => match.HasHitPaddle);

        Assert.True(Math.Abs(match.Ball.X) < 7f);
        Assert.Null(match.PointWonBy);
    }

    [Fact]
    public void TheEdgeOfAPaddleSendsTheBallAwayAtAnAngle()
    {
        Match match = NewMatch(LevelRules with { MaxServeAngleDegrees = 0f, BallSpeedGain = 0f });

        // Both paddles start level with the ball, so the player moves a little down.
        PlayUntil(match, () => match.HasHitPaddle, direction: ball => ball.VelocityX < 0f && match.PlayerPaddle.Y > -0.8f ? -1f : 0f);

        Assert.True(match.Ball.VelocityY != 0f);
    }

    [Fact]
    public void TheBallBouncesOffTheTopAndBottomAndStaysInside()
    {
        Match match = NewMatch(LevelRules with { MaxServeAngleDegrees = 75f, FieldHeight = 3f, PaddleHeight = 3f });
        int bounces = 0;

        for (int step = 0; step < 600; step++)
        {
            match.Step(0f, StepSeconds);
            bounces += match.HasHitWall ? 1 : 0;
            Assert.InRange(match.Ball.Y, -1.3f, 1.3f);
        }

        Assert.True(bounces > 0);
    }

    [Fact]
    public void AMissedBallIsAPointForTheOtherSideAndIsServedAgain()
    {
        Match match = NewMatch(LevelRules with { PaddleHeight = 0.1f, MaxServeAngleDegrees = 40f });

        PlayUntil(match, () => match.PointWonBy is not null);

        Assert.Equal(1, match.PlayerScore + match.ComputerScore);
        Assert.True(match.IsServing);
        Assert.Equal((0f, 0f), (match.Ball.X, match.Ball.PreviousX));
    }

    [Fact]
    public void TheSideThatReachesTheWinningScoreWinsAndThenNothingMoves()
    {
        Match match = NewMatch(LevelRules with { PaddleHeight = 0.1f, MaxServeAngleDegrees = 40f });

        PlayUntil(match, () => match.Winner is not null);
        float ballX = match.Ball.X;
        match.Step(1f, StepSeconds);

        Assert.Equal(3, Math.Max(match.PlayerScore, match.ComputerScore));
        Assert.Equal(ballX, match.Ball.X);
        Assert.Equal(match.Ball.X, match.Ball.PreviousX);
    }

    [Fact]
    public void ThePlayersPaddleStaysInsideTheField()
    {
        Match match = NewMatch(LevelRules);

        for (int step = 0; step < 300; step++)
        {
            match.Step(1f, StepSeconds);
        }

        Assert.Equal(3.5f, match.PlayerPaddle.Y);
    }

    [Fact]
    public void TheComputerFollowsTheBallNoFasterThanItsSpeed()
    {
        Match match = NewMatch(LevelRules with { ComputerPaddleSpeed = 3f, MaxServeAngleDegrees = 60f });

        for (int step = 0; step < 600; step++)
        {
            match.Step(0f, StepSeconds);
            Assert.InRange(match.ComputerPaddle.Y - match.ComputerPaddle.PreviousY, -0.0501f, 0.0501f);
        }
    }

    private static Match NewMatch(RulesFile rules)
    {
        return new Match(rules, new RandomNumbers(seed: 3));
    }

    private static void Play(Match match, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            match.Step(0f, StepSeconds);
        }
    }

    private static void PlayUntil(Match match, Func<bool> happens, Func<Ball, float>? direction = null)
    {
        for (int step = 0; step < 100_000; step++)
        {
            match.Step(direction?.Invoke(match.Ball) ?? 0f, StepSeconds);

            if (happens())
            {
                return;
            }
        }

        Assert.Fail("It did not happen.");
    }
}
