using System.Numerics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.TileMaps.Tests;

/// <summary>Moves boxes that are wider than one tile, such as a large creature.</summary>
/// <remarks><see cref="WalkingOverJoinsTests"/> has their way over slopes, and <see cref="FreeWalkTests"/> the view from above.</remarks>
public sealed class WideBoxTests
{
    private const float Width = 2.5f;
    private const float Height = 1.5f;
    private const float Subpixel = 1f / Subpixels.PerTile;

    /// <summary>A post in the middle of the lower side touches no corner of the box.</summary>
    [Fact]
    public void ASingleTileUnderAnyPartHoldsTheBox()
    {
        TileMap map = MapDrawing.Read(
            ".......",
            ".......",
            ".......",
            "...#...",
            ".......");

        foreach (float x in new[] { 3f - (Width / 2f) + Subpixel, 3.5f, 4f + (Width / 2f) - Subpixel })
        {
            TileBox box = new(map, Width, Height, new Vector2(x, 3f));

            Assert.False(box.MoveDown(5f));
            Assert.Equal(new Vector2(x, 2f), box.BottomCenter);
        }

        TileBox beside = new(map, Width, Height, new Vector2(4f + (Width / 2f), 3f));
        Assert.True(beside.MoveDown(3f));
    }

    [Fact]
    public void ASingleTileInTheWayStopsTheBoxFromEverySide()
    {
        TileMap map = MapDrawing.Read(
            ".........",
            ".........",
            ".........",
            "....#....",
            ".........",
            ".........",
            ".........");

        TileBox fromLeft = new(map, Width, Height, new Vector2(1.5f, 2.75f));
        TileBox fromRight = new(map, Width, Height, new Vector2(7.5f, 2.75f));
        TileBox fromBelow = new(map, Width, Height, new Vector2(4.5f, 0f));

        Assert.False(fromLeft.MoveSideways(100f, staysOnGround: false));
        Assert.False(fromRight.MoveSideways(-100f, staysOnGround: false));
        Assert.False(fromBelow.MoveUp(100f));

        Assert.Equal(4f - (Width / 2f), fromLeft.BottomCenter.X);
        Assert.Equal(5f + (Width / 2f), fromRight.BottomCenter.X);
        Assert.Equal(3f - Height, fromBelow.BottomCenter.Y);
    }

    [Fact]
    public void ALedgeHoldsTheBoxAndLetsItDropThrough()
    {
        TileMap map = MapDrawing.Read(
            "......",
            "......",
            "......",
            ".=....",
            "......",
            "......",
            "######");
        TileBox box = new(map, Width, Height, new Vector2(3f, 5f));

        Assert.False(box.MoveDown(5f));
        Assert.Equal(4f, box.BottomCenter.Y);
        Assert.True(box.TryDropThroughLedge());
        Assert.False(box.MoveDown(5f));
        Assert.Equal(1f, box.BottomCenter.Y);
    }

    [Fact]
    public void AMovingLedgeCarriesTheBoxUntilAWallIsInTheWay()
    {
        TileMap map = MapDrawing.Read(
            ".......#",
            ".......#",
            ".......#",
            "########");
        MovingLedge ledge = new(new Vector2(1f, 2f), width: 1f);
        TileBox box = new(map, Width, Height, new Vector2(1.5f, 2f), [ledge]);

        ledge.MoveTo(new Vector2(2f, 2f));
        box.RideMovingLedge();
        Assert.Equal(new Vector2(2.5f, 2f), box.BottomCenter);

        ledge.MoveTo(new Vector2(6f, 2f));
        box.RideMovingLedge();
        Assert.Equal(new Vector2(7f - (Width / 2f), 2f), box.BottomCenter);
    }

    [Fact]
    public void MovingMakesNoGarbage()
    {
        TileMap map = MapDrawing.Read("..........", "..........", "..........", "...d##b...", "##########");
        TileBox box = new(map, Width, Height, new Vector2(1.25f, 1f));
        MoveToAndFro(box);

        long before = GC.GetAllocatedBytesForCurrentThread();
        MoveToAndFro(box);

        Assert.Equal(before, GC.GetAllocatedBytesForCurrentThread());
    }

    private static void MoveToAndFro(TileBox box)
    {
        for (int step = 0; step < 300; step++)
        {
            box.MoveSideways(step % 100 < 50 ? 0.1f : -0.1f, staysOnGround: box.IsOnGround);
            box.MoveUp(step % 40 < 10 ? 0.2f : 0f);
            box.MoveDown(step % 40 < 10 ? 0f : 0.1f);
        }
    }
}
