using System.Numerics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.TileMaps.Tests;

/// <summary>Moves a box as a game does that is seen from above. There is no gravity, and up on the screen is up on the map.</summary>
public sealed class TopDownTests
{
    private const float Size = 0.75f;

    [Fact]
    public void WithoutAMoveABoxStaysInTheAir()
    {
        TileBox box = new(ReadMap("...", "...", "..."), Size, Size, new Vector2(1.5f, 1f));

        Walk(box, Vector2.Zero, steps: 100);

        Assert.Equal(new Vector2(1.5f, 1f), box.BottomCenter);
    }

    [Theory]
    [InlineData(-0.1f, 0.1f, 0.375f, 2.25f)]
    [InlineData(0.1f, 0.1f, 2.625f, 2.25f)]
    [InlineData(-0.1f, -0.1f, 0.375f, 0f)]
    [InlineData(0.1f, -0.1f, 2.625f, 0f)]
    public void TheMapIsClosedOnAllSides(float right, float up, float expectedX, float expectedY)
    {
        TileBox box = new(ReadMap("...", "...", "..."), Size, Size, new Vector2(1.5f, 1f));

        Walk(box, new Vector2(right, up), steps: 100);

        Assert.Equal(new Vector2(expectedX, expectedY), box.BottomCenter);
    }

    /// <summary>Someone who walks against a wall at an angle goes on along it, at the full speed of that direction.</summary>
    [Fact]
    public void ABoxSlidesAlongWallsInBothDirections()
    {
        TileMap map = ReadMap(
            "####",
            "#...",
            "#...",
            "#...");
        TileBox alongTheSide = new(map, Size, Size, new Vector2(1.375f, 0f));
        TileBox alongTheTop = new(map, Size, Size, new Vector2(1.375f, 2.25f));

        Walk(alongTheSide, new Vector2(-0.125f, 0.125f), steps: 8);
        Walk(alongTheTop, new Vector2(0.125f, 0.125f), steps: 8);

        Assert.Equal(new Vector2(1.375f, 1f), alongTheSide.BottomCenter);
        Assert.Equal(new Vector2(2.375f, 2.25f), alongTheTop.BottomCenter);
    }

    [Fact]
    public void ADoorThatOpensLetsTheBoxThrough()
    {
        TileMap map = ReadMap("..#..", "..#..");
        TileBox box = new(map, Size, Size, new Vector2(1.5f, 0f));

        Assert.False(box.MoveSideways(2f, staysOnGround: false));
        map.SetShape(2, 0, TileShape.Empty);
        Assert.True(box.MoveSideways(2f, staysOnGround: false));
    }

    /// <summary>A game can look at this after it closed a door, and open it again when somebody stands in it.</summary>
    [Fact]
    public void ABoxInNewGroundCannotMoveUntilThereIsRoom()
    {
        TileMap map = ReadMap("...", "...");
        TileBox box = new(map, Size, Size, new Vector2(1.5f, 0f));

        map.SetShape(1, 0, TileShape.Solid);

        Assert.False(box.IsFree);
        Assert.False(box.MoveSideways(0.5f, staysOnGround: false));
        Assert.False(box.MoveUp(0.5f));

        map.SetShape(1, 0, TileShape.Empty);
        Assert.True(box.IsFree);
        Assert.True(box.MoveSideways(0.5f, staysOnGround: false));
    }

    private static TileMap ReadMap(params string[] rows)
    {
        TileMap map = MapDrawing.Read(rows);
        map.IsSolidAboveAndBelow = true;
        return map;
    }

    private static void Walk(TileBox box, Vector2 distance, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            box.MoveSideways(distance.X, staysOnGround: false);

            if (distance.Y > 0f)
            {
                box.MoveUp(distance.Y);
            }
            else
            {
                box.MoveDown(-distance.Y);
            }
        }
    }
}
