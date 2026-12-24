using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

/// <summary>Checks that the sizes in the data files decide where everything is.</summary>
public sealed class FieldTests
{
    [Fact]
    public void ThePlacesFollowFromTheSizes()
    {
        Field field = TestFiles.Field;

        Assert.Equal((-13f, 13f, 7f, -9f), (field.Left, field.Right, field.Top, field.Bottom));
        Assert.Equal((-7.5f, 0.3f, 2f, 9), (field.PaddleY, field.BallRadius, field.BrickWidth, field.MostRows));
        Assert.Equal(8.25f, field.StatusY);
    }

    [Fact]
    public void ADifferentFieldMovesTheWallsAndTheBricks()
    {
        Field field = new(TestFiles.FieldFile with { Width = 40f, Height = 20f, BrickColumns = 10, BrickHeight = 2f }, TestFiles.Rules);

        Assert.Equal((-20f, 20f, 9f, -11f), (field.Left, field.Right, field.Top, field.Bottom));
        Assert.Equal(new Box(-16f, 3.5f, -12f, 5.5f), field.GetBrickBox(row: 1, column: 1));
    }

    [Fact]
    public void ALargerBallAndAThickerPaddleTouchEarlier()
    {
        RulesFile rules = TestFiles.Rules with { BallSize = 2f, PaddleThickness = 1f };
        Field field = new(TestFiles.FieldFile, rules);
        Court court = new(TestFiles.CreateLevel("a............"), rules, field, new Paddle(field, rules));

        // The paddle's middle is at -7.5, so its top is at -7 and the middle of the ball is 1 above that.
        Assert.Equal(-6f, court.Ball.Position.Y);
    }

    /// <summary>The whole field is visible in both windows, and the mouse finds the same place that the picture shows there.</summary>
    [Theory]
    [InlineData(1280, 720)]
    [InlineData(600, 900)]
    public void ThePaddleGoesToTheMouseInAWindowOfAnyShape(int width, int height)
    {
        using HeadlessGame<BreakoutGame> game = HeadlessGame.Start(
            start => new BreakoutGame(start), screenSize: new ScreenSize(width, height));
        using GameData data = GameData.Open(typeof(BreakoutGame).Assembly);
        Field field = new MatchMaker(data).Field;
        float unitsPerPixel = MathF.Max(field.ViewHeight / height, field.ViewWidth / width);

        // The first place of the mouse is not a movement yet.
        game.Play("press menu-select\nmove mouse to 0 0\nwait 1 step");
        game.Play($"move mouse to {(width / 2) + 50} {height / 2}\nwait 120 steps");

        Assert.Equal(50f * unitsPerPixel, game.Game.Flow.Match.Court.Paddle.X, tolerance: 0.01f);
    }

    [Fact]
    public void APaddleWiderThanTheFieldIsReported()
    {
        ShvlchckException exception = Assert.Throws<ShvlchckException>(
            () => new Field(TestFiles.FieldFile with { Width = 10f }, TestFiles.Rules with { PaddleWidth = 12f }));

        Assert.Equal("BREAKOUT1: rules.json: 'paddleWidth' is 12, but the field is only 10 wide. Make the paddle narrower.", exception.Message);
    }

    [Fact]
    public void AFieldWithoutRoomForBricksIsReported()
    {
        ShvlchckException exception = Assert.Throws<ShvlchckException>(
            () => new Field(TestFiles.FieldFile with { Height = 4f }, TestFiles.Rules));

        Assert.Contains("field.json: No row of bricks fits", exception.Message);
    }
}
