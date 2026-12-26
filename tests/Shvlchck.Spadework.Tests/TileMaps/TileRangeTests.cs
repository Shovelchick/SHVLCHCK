using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

public sealed class TileRangeTests
{
    [Fact]
    public void ItHasEveryTileThatTheAreaTouches()
    {
        Assert.Equal(new TileRange(4, 9, 2, 6), TileRange.Find(new Vector2(4.9f, 2f), new Vector2(9.1f, 7f)));
    }

    /// <summary>The picture can show more than the level, and the ground goes on there.</summary>
    [Fact]
    public void ItGoesOnOutsideTheMap()
    {
        Assert.Equal(new TileRange(-3, 1, -1, 0), TileRange.Find(new Vector2(-2.5f, -0.5f), new Vector2(1.5f, 1f)));
    }

    [Fact]
    public void ItGrowsOnEverySide()
    {
        Assert.Equal(new TileRange(2, 11, 0, 8), new TileRange(4, 9, 2, 6).Grow(2));
    }
}
