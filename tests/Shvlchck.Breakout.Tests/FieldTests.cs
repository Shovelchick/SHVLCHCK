using Shvlchck.Core;
using Shvlchck.Games.Breakout.Drawing;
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

    [Theory]
    [InlineData(1280, 720)]
    [InlineData(600, 900)]
    public void ThePictureShowsTheWholeField(int width, int height)
    {
        ScreenSize screen = new(width, height);
        float viewHeight = new FieldCamera(TestFiles.Field).Fit(screen).ViewHeight;

        Assert.True(viewHeight >= TestFiles.Field.ViewHeight);
        Assert.True(viewHeight * screen.AspectRatio >= TestFiles.Field.ViewWidth - 0.001f);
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
