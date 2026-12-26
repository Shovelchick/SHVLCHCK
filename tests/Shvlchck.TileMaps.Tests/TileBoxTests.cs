using System.Numerics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.TileMaps.Tests;

/// <summary>Moves a box in ways that no character does, such as through a whole map at once.</summary>
public sealed class TileBoxTests
{
    private const float Width = 0.625f;
    private const float Height = 1.875f;

    /// <summary>One subpixel, in tiles.</summary>
    private const float Subpixel = 1f / Subpixels.PerTile;

    [Theory]
    [InlineData(Subpixel)]
    [InlineData(0.3f)]
    [InlineData(1f)]
    [InlineData(1000f)]
    public void AWallStopsTheBoxExactlyAtItsSide(float distancePerMove)
    {
        TileMap map = MapDrawing.Read(
            "..#.......#..",
            "..#.......#..",
            "#############");
        TileBox box = CreateBox(map, 6.5f, 1f);

        Assert.False(MoveUntilStopped(distance => box.MoveSideways(distance, staysOnGround: true), distancePerMove));
        Assert.Equal(new Vector2(10f - (Width / 2f), 1f), box.BottomCenter);

        Assert.False(MoveUntilStopped(distance => box.MoveSideways(-distance, staysOnGround: true), distancePerMove));
        Assert.Equal(new Vector2(3f + (Width / 2f), 1f), box.BottomCenter);
    }

    [Theory]
    [InlineData('#', 2f)]
    [InlineData('=', 2f)]
    [InlineData('d', 1.5f)]
    [InlineData('b', 1.5f)]
    [InlineData('r', 1.25f)]
    [InlineData('R', 1.75f)]
    [InlineData('L', 1.75f)]
    [InlineData('l', 1.25f)]
    public void EveryKindOfGroundStopsAFall(char ground, float expectedHeight)
    {
        TileMap map = MapDrawing.Read([.. Enumerable.Repeat("...", 100), $".{ground}.", "..."]);

        foreach (float distancePerMove in new[] { 0.01f, 0.7f, 90f })
        {
            TileBox box = CreateBox(map, 1.5f, 99f);

            Assert.False(MoveUntilStopped(box.MoveDown, distancePerMove));
            Assert.Equal(new Vector2(1.5f, expectedHeight), box.BottomCenter);
            Assert.True(box.IsOnGround);
        }
    }

    [Theory]
    [InlineData(0.01f)]
    [InlineData(0.7f)]
    [InlineData(90f)]
    public void ACeilingStopsTheHead(float distancePerMove)
    {
        TileMap map = MapDrawing.Read(["...", ".#.", .. Enumerable.Repeat("...", 50)]);
        TileBox box = CreateBox(map, 1.5f, 0f);

        Assert.False(MoveUntilStopped(distance => box.MoveUp(distance), distancePerMove));
        Assert.Equal(50f - Height, box.BottomCenter.Y);
    }

    [Theory]
    [InlineData('d')]
    [InlineData('b')]
    [InlineData('r')]
    [InlineData('R')]
    [InlineData('L')]
    [InlineData('l')]
    public void ASlopeIsACeilingFromBelowAndItsTallSideIsAWall(char slope)
    {
        TileMap map = MapDrawing.Read("...", "...", $".{slope}.", "...", "...", "...");
        TileBox below = CreateBox(map, 1.5f, 0f);

        Assert.False(below.MoveUp(50f));
        Assert.Equal(3f - Height, below.BottomCenter.Y);

        bool isTallOnTheRight = TileSurface.Of(MapDrawing.Legend[slope]) is var surface && surface.RightHeight > surface.LeftHeight;
        TileBox beside = CreateBox(map, isTallOnTheRight ? 2.5f : 0.5f, 3f);

        Assert.False(beside.MoveSideways(isTallOnTheRight ? -1f : 1f, staysOnGround: false));
        Assert.Equal(isTallOnTheRight ? 2f + (Width / 2f) : 1f - (Width / 2f), beside.BottomCenter.X);
    }

    [Fact]
    public void ALedgeLetsTheBoxThroughFromBelowAndFromTheSide()
    {
        TileMap map = MapDrawing.Read("...", "...", "...", ".==", "...", "...", "...");
        TileBox box = CreateBox(map, 1.5f, 0f);

        Assert.True(box.MoveUp(5f));
        Assert.False(box.MoveDown(5f));
        Assert.Equal(4f, box.BottomCenter.Y);

        TileBox beside = CreateBox(map, 0.4f, 2.5f);
        Assert.True(beside.MoveSideways(1f, staysOnGround: false));
        Assert.True(beside.MoveDown(1f));
    }

    [Fact]
    public void TheBoxDropsThroughALedgeButNotThroughGround()
    {
        TileMap map = MapDrawing.Read("....", "....", "==#.", "....", "....", "####");
        TileBox onLedge = CreateBox(map, 0.5f, 4f);
        TileBox onBoth = CreateBox(map, 1.9f, 4f);
        TileBox onGround = CreateBox(map, 2.5f, 4f);

        Assert.True(onLedge.TryDropThroughLedge());
        Assert.False(onLedge.MoveDown(50f));
        Assert.Equal(1f, onLedge.BottomCenter.Y);

        Assert.False(onBoth.TryDropThroughLedge());
        Assert.False(onGround.TryDropThroughLedge());
        Assert.Equal((4f, 4f), (onBoth.BottomCenter.Y, onGround.BottomCenter.Y));
    }

    /// <summary>The box is as wide as the gap, so it touches the sides all the way.</summary>
    [Fact]
    public void SeamsInAWallOrAFloorDoNotCatchTheBox()
    {
        TileMap shaft = MapDrawing.Read([.. Enumerable.Repeat("#.#", 20), "###"]);
        TileBox falling = new(shaft, 1f, 1f, new Vector2(1.5f, 18f));

        for (int step = 0; step < 50; step++)
        {
            Assert.False(falling.MoveSideways(0.1f, staysOnGround: false));
            Assert.True(falling.MoveDown(0.3f));
        }

        TileMap corridor = MapDrawing.Read(new string('#', 40), new string('.', 40), new string('#', 40));
        TileBox walking = new(corridor, 1f, 1f, new Vector2(1f, 1f));

        for (int step = 0; step < 370; step++)
        {
            Assert.True(walking.MoveSideways(0.1f, staysOnGround: true));
            Assert.Equal(1f, walking.BottomCenter.Y);
        }
    }

    [Fact]
    public void TheWholeWidthStandsOnTheEdgeOfAPlatform()
    {
        TileMap map = MapDrawing.Read("...", "...", "#..", "...");
        TileBox box = CreateBox(map, 0.5f, 2f);

        // The last subpixel of the box is still over the platform, and then none is.
        Assert.True(box.MoveSideways(0.5f + (Width / 2f) - Subpixel, staysOnGround: true));
        Assert.True(box.IsOnGround);
        Assert.True(box.MoveSideways(Subpixel, staysOnGround: true));
        Assert.False(box.IsOnGround);
    }

    /// <summary>A quarter of a subpixel moves nothing, but four of them do.</summary>
    [Fact]
    public void SmallMovesAddUp()
    {
        TileMap map = MapDrawing.Read("....", "....", "....", "####");
        TileBox box = CreateBox(map, 1f, 1f);

        for (int step = 0; step < 400; step++)
        {
            box.MoveSideways(Subpixel / 4f, staysOnGround: false);
            box.MoveUp(Subpixel / 4f);
        }

        Assert.Equal(new Vector2(1f, 1f) + new Vector2(100f * Subpixel), box.BottomCenter);
    }

    [Fact]
    public void NothingLeavesTheMapToTheSide()
    {
        TileMap map = MapDrawing.Read("....", "....", "####");
        TileBox box = CreateBox(map, 2f, 1f);

        Assert.False(box.MoveSideways(1000f, staysOnGround: false));
        Assert.Equal(4f - (Width / 2f), box.BottomCenter.X);
        Assert.False(box.MoveSideways(-1000f, staysOnGround: false));
        Assert.Equal(Width / 2f, box.BottomCenter.X);
    }

    [Fact]
    public void ABoxInsideTheGroundDoesNotFit()
    {
        TileMap map = MapDrawing.Read("..#.", "....", "####");

        Assert.True(TileBox.Fits(map, Width, Height, new Vector2(1.5f, 1f)));
        Assert.False(TileBox.Fits(map, Width, Height, new Vector2(1.5f, 0.9f)));
        Assert.False(TileBox.Fits(map, Width, Height, new Vector2(1.9f, 1f)));
        Assert.True(TileBox.Fits(map, Width, 1f, new Vector2(2.5f, 1f)));
    }

    [Theory]
    [InlineData(0f, 1f)]
    [InlineData(-1f, 1f)]
    [InlineData(float.PositiveInfinity, 1f)]
    [InlineData(float.NaN, 1f)]
    [InlineData(1f, 0f)]
    [InlineData(1f, float.PositiveInfinity)]
    public void AnImpossibleSizeIsRefused(float width, float height)
    {
        TileMap map = MapDrawing.Read("...", "...");

        Assert.Throws<ArgumentOutOfRangeException>(() => new TileBox(map, width, height, new Vector2(1f, 0f)));
    }

    /// <summary>A speed that was divided by 0 or a wrong direction must be found where it comes in.</summary>
    [Fact]
    public void ANumberThatMakesNoSenseIsRefusedWithAdvice()
    {
        TileBox box = CreateBox(MapDrawing.Read("...", "...", "..."), 1.5f, 1f);

        Assert.Contains("Use MoveDown", Assert.Throws<ArgumentOutOfRangeException>(() => box.MoveUp(-0.1f)).Message);
        Assert.Contains("Use MoveUp", Assert.Throws<ArgumentOutOfRangeException>(() => box.MoveDown(-0.1f)).Message);
        Assert.Contains("Use -1", Assert.Throws<ArgumentOutOfRangeException>(() => box.HasGroundAhead(0, 1f)).Message);
        Assert.Throws<ArgumentOutOfRangeException>(() => box.MoveDown(float.PositiveInfinity));
        Assert.Throws<ArgumentException>(() => box.MoveSideways(float.NaN, staysOnGround: false));
        Assert.Throws<ArgumentException>(() => box.PlaceAt(new Vector2(float.NaN, 0f)));
        Assert.Throws<ArgumentException>(() => new TileBox(MapDrawing.Read("."), 1f, 1f, new Vector2(0f, float.NaN)));
    }

    [Fact]
    public void MovingMakesNoGarbage()
    {
        TileMap map = MapDrawing.Read("........", "........", "........", "..d##b..", "########");
        MovingLedge ledge = new(new Vector2(1f, 3f), width: 2f);
        TileBox box = new(map, Width, Height, new Vector2(1f, 1f), [ledge]);
        MoveAround(box, ledge);

        long before = GC.GetAllocatedBytesForCurrentThread();
        MoveAround(box, ledge);

        Assert.Equal(before, GC.GetAllocatedBytesForCurrentThread());
    }

    private static void MoveAround(TileBox box, MovingLedge ledge)
    {
        for (int step = 0; step < 500; step++)
        {
            ledge.MoveTo(new Vector2(1f + (step % 50 / 50f), 3f));
            box.RideMovingLedge();
            box.MoveSideways(step % 100 < 50 ? 0.1f : -0.1f, staysOnGround: box.IsOnGround);
            box.MoveUp(step % 40 < 10 ? 0.2f : 0f);
            box.MoveDown(step % 40 < 10 ? 0f : 0.1f);
            box.LiftOntoMovingLedge();
            box.HasGroundAhead(1, 0.5f);
        }
    }

    private static TileBox CreateBox(TileMap map, float x, float y)
    {
        TileBox box = new(map, Width, Height, new Vector2(x, y));
        Assert.True(box.IsFree);
        return box;
    }

    /// <returns>What the move said when it stopped, which is false, or true when nothing stopped it.</returns>
    private static bool MoveUntilStopped(Func<float, bool> move, float distancePerMove)
    {
        const float LongestWay = 200f;

        for (float moved = 0f; moved < LongestWay; moved += distancePerMove)
        {
            if (!move(distancePerMove))
            {
                return false;
            }
        }

        return true;
    }
}
