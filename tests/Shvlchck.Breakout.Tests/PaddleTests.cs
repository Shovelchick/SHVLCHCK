using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

public sealed class PaddleTests
{
    private readonly Paddle paddle = new(TestFiles.Field, TestFiles.Rules);

    [Fact]
    public void AKeyMovesThePaddleAtItsSpeed()
    {
        paddle.Step(new PlayerMove(Direction: 1f), 0.25f);
        Assert.Equal(6f, paddle.X);

        paddle.Step(new PlayerMove(Direction: -0.5f), 0.25f);
        Assert.Equal(3f, paddle.X);
        Assert.Equal(6f, paddle.PreviousX);
    }

    [Theory]
    [InlineData(-1f, -11f)]
    [InlineData(1f, 11f)]
    public void TheWallsStopThePaddle(float direction, float expected)
    {
        paddle.Step(new PlayerMove(direction), 10f);

        Assert.Equal(expected, paddle.X);
    }

    [Fact]
    public void ThePaddleFollowsTheMouseUntilItIsThere()
    {
        paddle.Step(new PlayerMove(TargetX: 9f), 0.1f);
        Assert.Equal(6f, paddle.X, 0.001f);

        paddle.Step(default, 0.1f);
        Assert.Equal(9f, paddle.X, 0.001f);
    }

    [Fact]
    public void AKeyEndsTheWayToTheMouse()
    {
        paddle.Step(new PlayerMove(TargetX: 9f), 0.01f);
        paddle.Step(new PlayerMove(Direction: -1f), 0.01f);
        float place = paddle.X;

        paddle.Step(default, 0.1f);

        Assert.Equal(place, paddle.X);
    }
}
