using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Platforming;

public sealed class LedgeTests
{
    private static readonly TileMap Shelves = MapDrawing.Read(
        "......",
        "......",
        "......",
        "......",
        "====..",
        "......",
        "......",
        "==##..",
        "......",
        "......",
        "######");

    [Fact]
    public void TheCharacterJumpsUpThroughALedgeAndStandsOnIt()
    {
        Walker walker = new(Shelves, TestFeel.Normal, 1f, 1f);

        walker.Hold(1, jump: true).HoldUntil(() => walker.IsOnGround, jump: true);
        Assert.Equal(4f, walker.Feet.Y);

        walker.Hold(1).Hold(1, jump: true).HoldUntil(() => walker.IsOnGround, jump: true);
        Assert.Equal(7f, walker.Feet.Y);
    }

    [Fact]
    public void DownAndJumpDropsToTheNextLedge()
    {
        Walker walker = new(Shelves, TestFeel.Normal, 1f, 7f);

        walker.Hold(1, jump: true, down: 1f);
        Assert.False(walker.IsOnGround);
        Assert.True(walker.Feet.Y < 7f);

        walker.HoldUntil(() => walker.IsOnGround, jump: true);
        Assert.Equal(4f, walker.Feet.Y);
    }

    /// <summary>The stick must point down far enough. Otherwise a run with the thumb a little too low would drop.</summary>
    [Theory]
    [InlineData(0.59f, false)]
    [InlineData(0.6f, true)]
    public void AStickThatPointsDownOnlyALittleJumps(float down, bool isDropExpected)
    {
        Walker walker = new(Shelves, TestFeel.Normal, 1f, 7f);

        walker.Hold(1, jump: true, down: down);

        Assert.Equal(isDropExpected, walker.Feet.Y < 7f);
    }

    [Fact]
    public void DownAndJumpOnSolidGroundIsAJump()
    {
        Walker onlyGround = new(Shelves, TestFeel.Normal, 3f, 4f);
        Walker halfOnLedge = new(Shelves, TestFeel.Normal, 1.9f, 4f);

        Assert.True(onlyGround.Hold(1, jump: true, down: 1f).Speed.Y > 0f);
        Assert.True(halfOnLedge.Hold(1, jump: true, down: 1f).Speed.Y > 0f);
    }

    [Fact]
    public void DownAloneDoesNothing()
    {
        Walker walker = new(Shelves, TestFeel.Normal, 1f, 7f);

        walker.Hold(60, down: 1f);

        Assert.Equal((7f, true), (walker.Feet.Y, walker.IsOnGround));
    }

    /// <summary>The time in which a jump still works after an edge must not turn a drop into a jump.</summary>
    [Fact]
    public void ThereIsNoJumpAfterADrop()
    {
        Walker walker = new(Shelves, TestFeel.Normal, 1f, 7f);

        walker.Hold(1, jump: true, down: 1f).Hold(1).Hold(1, jump: true);

        Assert.True(walker.Speed.Y < 0f);
    }
}
