using System.Numerics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.TileMaps.Tests;

/// <summary>The tests with random input are worth nothing when the check that they use finds nothing.</summary>
public sealed class GroundCheckTests
{
    private static readonly TileMap Map = MapDrawing.Read(
        "..........",
        ".#........",
        "......d#..",
        "##########");

    [Theory]
    [InlineData(3.5f, 1f, false)]
    [InlineData(3.5f, 0.99f, true)]
    [InlineData(2.3f, 2f, false)]
    [InlineData(2.29f, 2f, true)]
    [InlineData(1.5f, 1.2f, true)]
    [InlineData(1.5f, 0f, true)]
    [InlineData(6.5f, 1.5f, false)]
    [InlineData(6.5f, 1.49f, true)]
    [InlineData(6.9f, 1.9f, false)]
    [InlineData(6.1f, 1.1f, false)]
    [InlineData(5.8f, 1f, false)]
    [InlineData(8.31f, 1f, false)]
    [InlineData(8.2f, 1.7f, true)]
    [InlineData(7.5f, 2f, false)]
    public void ABoxInTheGroundIsFound(float x, float y, bool isInside)
    {
        Assert.Equal(isInside, GroundCheck.IsInsideGround(Map, width: 0.6f, height: 1.2f, new Vector2(x, y)));
    }

    /// <summary>No corner of a wide box may reach into a slope.</summary>
    [Theory]
    [InlineData(5f, 1f, false)]
    [InlineData(5.5f, 1.5f, false)]
    [InlineData(5.5f, 1.49f, true)]
    [InlineData(6.5f, 2f, false)]
    [InlineData(6.5f, 1.9f, true)]
    public void AWideBoxInTheGroundIsFound(float x, float y, bool isInside)
    {
        Assert.Equal(isInside, GroundCheck.IsInsideGround(Map, width: 2f, height: 1.2f, new Vector2(x, y)));
    }
}
