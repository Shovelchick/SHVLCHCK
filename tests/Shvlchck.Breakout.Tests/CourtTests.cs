using System.Numerics;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>Checks how the ball bounces.</summary>
public sealed class CourtTests
{
    private const string NoBricks = ".............";
    private const string BrickInTheMiddle = "......a......";
    private const string BrickInTheCorner = "a............";

    [Fact]
    public void ABrickSendsTheBallBackDown()
    {
        Court court = TestFiles.CreateCourt(BrickInTheMiddle);
        court.Launch();
        Vector2 before = court.Ball.Direction;

        int points = StepUntil(court, () => court.BricksLeft == 0);

        Assert.Equal(10, points);
        Assert.Equal(new Vector2(before.X, -before.Y), court.Ball.Direction);
    }

    [Fact]
    public void TheSideOfABrickSendsTheBallSideways()
    {
        Court court = TestFiles.CreateCourt(BrickInTheMiddle);
        Send(court, new Vector2(-3f, 4.5f), slope: 20f);

        StepUntil(court, () => court.BricksLeft == 0);

        Assert.True(court.Ball.Direction.X < 0f);
        Assert.True(court.Ball.Direction.Y > 0f);
    }

    [Theory]
    [InlineData(-5f)]
    [InlineData(5f)]
    public void ASideWallTurnsTheBallAroundAndKeepsItsHeight(float slope)
    {
        Court court = TestFiles.CreateCourt(BrickInTheMiddle);
        Send(court, new Vector2(0f, 0f), slope);
        Vector2 before = court.Ball.Direction;

        StepUntil(court, () => MathF.Sign(court.Ball.Direction.X) != MathF.Sign(before.X));

        Assert.Equal(new Vector2(-before.X, before.Y), court.Ball.Direction);
    }

    [Fact]
    public void TheTopWallSendsTheBallDown()
    {
        Court court = TestFiles.CreateCourt(BrickInTheCorner);
        court.Launch();

        StepUntil(court, () => court.Ball.Direction.Y < 0f);

        Assert.InRange(court.Ball.Position.Y, 6f, TestFiles.Field.Top - TestFiles.Field.BallRadius);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(2.3f, 60f)]
    [InlineData(-2.3f, -60f)]
    public void ThePlaceOnThePaddleDecidesTheAngle(float offset, float expectedDegrees)
    {
        Court court = TestFiles.CreateCourt(BrickInTheCorner);
        SendDown(court, new Vector2(offset * 0.9999f, -6f));

        StepUntil(court, () => court.Ball.Direction.Y > 0f);

        Assert.Equal(expectedDegrees, GetDegrees(court.Ball), 0.1f);
    }

    [Fact]
    public void FartherFromTheMiddleOfThePaddleIsAWiderAngle()
    {
        float[] degrees = [.. new[] { 0f, 0.5f, 1f, 1.5f, 2f }.Select(BounceAt)];

        Assert.Equal(degrees.Order(), degrees);
        Assert.Equal(degrees.Length, degrees.Distinct().Count());
    }

    [Fact]
    public void ThePaddleMakesTheBallFasterUpToTheLimit()
    {
        Level level = Level.Create(
            "test.json",
            TestFiles.CreateLevelFile(BrickInTheCorner) with { BallSpeedGain = 5f, FastestBallSpeed = 20f },
            TestFiles.Bricks,
            TestFiles.Field);
        Court court = new(level, TestFiles.Rules, TestFiles.Field, new Paddle(TestFiles.Field, TestFiles.Rules));
        court.Launch();
        List<float> speeds = [court.Ball.Speed];

        for (int step = 0; step < 1000; step++)
        {
            court.Step(default, TestFiles.StepSeconds);

            if (court.Ball.Speed != speeds[^1])
            {
                speeds.Add(court.Ball.Speed);
            }
        }

        Assert.Equal([12f, 17f, 20f], speeds);
    }

    [Fact]
    public void ABallBesideThePaddleIsLost()
    {
        Court court = TestFiles.CreateCourt(BrickInTheCorner);
        SendDown(court, new Vector2(5f, -6f));

        StepUntil(court, () => court.IsBallLost);

        Assert.True(court.Ball.Position.Y < TestFiles.Field.Bottom);
    }

    [Fact]
    public void APaddleThatMovesIntoTheBallSavesIt()
    {
        Court court = TestFiles.CreateCourt(BrickInTheCorner);
        SendDown(court, new Vector2(2.35f, -7.2f));

        court.Step(new PlayerMove(Direction: 1f), TestFiles.StepSeconds);

        Assert.True(court.Ball.Direction.Y > 0f);
        Assert.True(court.Ball.Position.Y > court.Paddle.Box.Top);
    }

    /// <summary>In one step, this ball moves 100 times as far as a brick is high.</summary>
    [Fact]
    public void AVeryFastBallDoesNotPassThroughABrick()
    {
        Court court = TestFiles.CreateCourt("aaaaaaaaaaaaa");
        court.Launch();
        court.Ball.Speed = 6000f;

        int points = court.Step(default, TestFiles.StepSeconds);

        Assert.True(points >= 10);
        Assert.All(
            court.Bricks.Where(brick => !brick.IsBroken),
            brick => Assert.False(brick.Box.Grow(TestFiles.Field.BallRadius).Contains(court.Ball.Position)));
    }

    [Fact]
    public void ABallBetweenTwoBricksHitsOnlyOneOfThem()
    {
        Court court = TestFiles.CreateCourt("aa...........");
        Send(court, new Vector2(TestFiles.Field.Left + TestFiles.Field.BrickWidth, 0f), slope: 0f);

        int points = StepUntil(court, () => court.Ball.Direction.Y < 0f);

        Assert.Equal(10, points);
        Assert.Equal(1, court.BricksLeft);
    }

    /// <summary>The ball would go straight up and down forever, because nobody moves the paddle.</summary>
    [Fact]
    public void ALoopWithoutBricksEnds()
    {
        Court court = TestFiles.CreateCourt(BrickInTheCorner);
        court.Launch();
        int step = 0;

        while (!court.IsBallLost && court.BricksLeft > 0)
        {
            court.Step(default, TestFiles.StepSeconds);
            step++;
            Assert.True(step < 60 * 60 * 2, "The ball is still in the same loop after two minutes.");
        }
    }

    /// <summary>Plays with many different angles and speeds, and checks every single step.</summary>
    [Fact]
    public void TheBallNeverEntersABrickAndAlwaysComesBack()
    {
        Random random = new(5);

        for (int game = 0; game < 300; game++)
        {
            Court court = TestFiles.CreateCourt(CreateRandomRows(random));
            Send(court, new Vector2((random.NextSingle() * 20f) - 10f, -5f), (random.NextSingle() * 3.4f) - 1.7f);
            court.Ball.Speed = 5f + (random.NextSingle() * 200f);
            float secondsAbovePaddle = 0f;

            for (int step = 0; step < 1000 && court.BricksLeft > 0 && !court.IsBallLost; step++)
            {
                float hitsBefore = CountHitsLeft(court);
                court.Step(new PlayerMove(TargetX: court.Ball.Position.X + random.NextSingle()), TestFiles.StepSeconds);
                AssertIsFree(court);

                bool isProgress = CountHitsLeft(court) < hitsBefore || court.Ball.Position.Y < -6f;
                secondsAbovePaddle = isProgress ? 0f : secondsAbovePaddle + TestFiles.StepSeconds;

                // At the widest angle the ball goes up and down over twice the height of the field at half its speed.
                Assert.True(secondsAbovePaddle < (70f / court.Ball.Speed) + 0.1f, $"The ball of game {game} does not come back.");
            }
        }
    }

    private static void AssertIsFree(Court court)
    {
        // Less than a thousandth of a brick is a rounding error and not a ball inside a brick.
        const float Tolerance = 0.001f;
        Vector2 position = court.Ball.Position;

        foreach (Brick brick in court.Bricks)
        {
            Assert.False(!brick.IsBroken && brick.Box.Grow(TestFiles.Field.BallRadius - Tolerance).Contains(position), $"The ball is in a brick at {position}.");
        }

        Assert.InRange(position.X, TestFiles.Field.Left + TestFiles.Field.BallRadius - Tolerance, TestFiles.Field.Right - TestFiles.Field.BallRadius + Tolerance);
        Assert.True(position.Y <= TestFiles.Field.Top - TestFiles.Field.BallRadius + Tolerance);
    }

    private static string[] CreateRandomRows(Random random)
    {
        string[] rows = [.. Enumerable.Range(0, TestFiles.Field.MostRows).Select(_ => CreateRandomRow(random))];
        return rows.All(row => row == NoBricks) ? [BrickInTheMiddle] : rows;
    }

    private static string CreateRandomRow(Random random)
    {
        return string.Concat(Enumerable.Range(0, TestFiles.Field.Columns).Select(_ => "..ab"[random.Next(4)]));
    }

    private static int CountHitsLeft(Court court)
    {
        return court.Bricks.Sum(brick => brick.HitsLeft);
    }

    private static float BounceAt(float offset)
    {
        Court court = TestFiles.CreateCourt(BrickInTheCorner);
        SendDown(court, new Vector2(offset, -6f));
        StepUntil(court, () => court.Ball.Direction.Y > 0f);
        return GetDegrees(court.Ball);
    }

    private static float GetDegrees(Ball ball)
    {
        return float.RadiansToDegrees(MathF.Atan2(ball.Direction.X, ball.Direction.Y));
    }

    private static void Send(Court court, Vector2 position, float slope)
    {
        court.Ball.Place(position);
        court.Ball.SendUp(slope);
    }

    private static void SendDown(Court court, Vector2 position)
    {
        Send(court, position, slope: 0f);
        court.Ball.Turn(Bounce.Upright);
    }

    /// <summary>Steps with a paddle that does not move, and returns the points.</summary>
    private static int StepUntil(Court court, Func<bool> isDone)
    {
        int points = 0;

        for (int step = 0; step < 600; step++)
        {
            points += court.Step(default, TestFiles.StepSeconds);

            if (isDone())
            {
                return points;
            }
        }

        Assert.Fail("It did not happen within ten seconds.");
        return points;
    }
}
