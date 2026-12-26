using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

public sealed class MarkedTilesTests
{
    [Fact]
    public void ItHasOnlyTheTilesWithItsMark()
    {
        TileMark[] marks = [new("loose-earth", 1, 0, default), new("start", 2, 1, default)];
        MarkedTiles tiles = new(new TileMap(new TileShape[3, 2], marks), "loose-earth");

        IEnumerable<(int Column, int Row)> found =
            from column in Enumerable.Range(-1, 5)
            from row in Enumerable.Range(-1, 4)
            where tiles.Contains(column, row)
            select (column, row);

        Assert.Equal([(1, 0)], found);
    }
}
