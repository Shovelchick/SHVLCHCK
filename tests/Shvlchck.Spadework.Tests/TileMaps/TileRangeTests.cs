using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

public sealed class TileRangeTests
{
    private static readonly TileMap Map = new(new TileShape[30, 20], []);

    [Fact]
    public void ItHasEveryTileThatTheAreaTouches()
    {
        Assert.Equal(new TileRange(4, 9, 2, 6), TileRange.Find(Map, new Vector2(4.9f, 2f), new Vector2(9.1f, 7f)));
    }

    [Fact]
    public void ItEndsAtTheEdgesOfTheMap()
    {
        Assert.Equal(new TileRange(0, 29, 0, 19), TileRange.Find(Map, new Vector2(-3f, -0.5f), new Vector2(40f, 25f)));
    }

    [Fact]
    public void BesideTheMapItIsEmpty()
    {
        TileRange range = TileRange.Find(Map, new Vector2(31f, 22f), new Vector2(40f, 25f));

        Assert.True(range.LastColumn < range.FirstColumn);
        Assert.True(range.LastRow < range.FirstRow);
    }
}
