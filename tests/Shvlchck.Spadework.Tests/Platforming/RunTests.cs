using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Platforming;

public sealed class RunTests
{
    private const float FullSpeed = 6f;

    private static readonly TileMap Field = MapDrawing.Read(new string('.', 60), new string('.', 60), new string('#', 60));

    [Fact]
    public void TheSpeedChangesInTheTimesInTheData()
    {
        Walker walker = new(Field, TestFeel.Normal, 5f, 1f);

        // 0.2 seconds to full speed, 0.1 to stop and 0.05 to turn.
        Assert.Equal(FullSpeed * 11f / 12f, walker.Hold(11, direction: 1f).Speed.X, precision: 4);
        Assert.Equal(FullSpeed, walker.Hold(1, direction: 1f).Speed.X, precision: 4);
        Assert.Equal(FullSpeed / 6f, walker.Hold(5).Speed.X, precision: 4);
        Assert.Equal(0f, walker.Hold(1).Speed.X);

        walker.Hold(30, direction: 1f);
        Assert.Equal(FullSpeed / 3f, walker.Hold(2, direction: -1f).Speed.X, precision: 4);
        Assert.InRange(walker.Hold(1, direction: -1f).Speed.X, -0.001f, 0.001f);
        Assert.Equal(-FullSpeed, walker.Hold(13, direction: -1f).Speed.X, precision: 4);
    }

    [Fact]
    public void TheSpeedChangesMoreSlowlyInTheAir()
    {
        Walker walker = new(Field, TestFeel.Normal, 5f, 1f);

        walker.Hold(1, jump: true).Hold(12, direction: 1f, jump: true);

        // 0.4 seconds to full speed.
        Assert.False(walker.IsOnGround);
        Assert.Equal(FullSpeed / 2f, walker.Speed.X, precision: 4);
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(-1f)]
    [InlineData(0.5f)]
    public void TheCharacterCoversTheDistanceOfItsSpeed(float direction)
    {
        Walker walker = new(Field, TestFeel.WithSpeed(FullSpeed), 30f, 1f);

        walker.Hold(1, direction);
        float start = walker.Feet.X;
        walker.Hold(TestFeel.StepsPerSecond, direction);

        Assert.Equal(direction * FullSpeed, walker.Feet.X - start, 2f / Subpixels.PerTile);
        Assert.Equal(direction > 0f, walker.FacesRight);
    }

    [Fact]
    public void AStoppedCharacterStillLooksTheSameWay()
    {
        Walker walker = new(Field, TestFeel.Normal, 5f, 1f);
        Assert.True(walker.FacesRight);

        Assert.False(walker.Hold(10, direction: -1f).Hold(30).FacesRight);
        Assert.True(walker.Hold(1, direction: 1f).Hold(30).FacesRight);
    }

    /// <summary>Two hills with every kind of slope, and ledges between them.</summary>
    [Theory]
    [InlineData(1f)]
    [InlineData(7f)]
    [InlineData(40f)]
    public void HillsNeitherSlowTheCharacterNorMakeItHop(float speed)
    {
        TileMap hills = MapDrawing.Read(
            "........................",
            "........................",
            "........................",
            "....rR=Ll......db.......",
            "..rR###==Ll...d##Ll.....",
            "########################");

        foreach (float direction in new[] { 1f, -1f })
        {
            Walker walker = new(hills, TestFeel.WithSpeed(speed), direction > 0f ? 1f : 23f, 1f);
            walker.Hold(1, direction);
            float previous = walker.Feet.X;
            float distance = speed / TestFeel.StepsPerSecond;

            while (walker.Feet.X is > 0.5f and < 23.5f && Math.Abs(walker.Feet.X - (direction > 0f ? 24f : 0f)) > 1f)
            {
                walker.Hold(1, direction);

                Assert.True(walker.IsOnGround, $"It hops at {walker.Feet}.");
                Assert.Equal(direction * speed, walker.Speed.X);
                Assert.Equal(direction * distance, walker.Feet.X - previous, 1.01f / Subpixels.PerTile);
                previous = walker.Feet.X;
            }
        }
    }

    [Theory]
    [InlineData(6f)]
    [InlineData(100f)]
    public void AWallStopsTheCharacterAtAnySpeed(float speed)
    {
        TileMap map = MapDrawing.Read(
            "..............................",
            "#............................#",
            "#............................#",
            "##############################");
        Walker walker = new(map, TestFeel.WithSpeed(speed), 15f, 1f);

        walker.Hold(300, direction: 1f);
        Assert.Equal((29f - 0.3125f, 0f, true), (walker.Feet.X, walker.Speed.X, walker.IsOnGround));

        walker.Hold(300, direction: -1f);
        Assert.Equal((1f + 0.3125f, 0f, true), (walker.Feet.X, walker.Speed.X, walker.IsOnGround));
    }
}
