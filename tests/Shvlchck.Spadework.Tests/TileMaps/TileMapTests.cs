using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

public sealed class TileMapTests
{
    [Fact]
    public void AChangedCopyLeavesTheMapAsItWas()
    {
        TileMark mark = new("loose-earth", 1, 0, default);
        TileShape[,] shapes = new TileShape[2, 1];
        shapes[0, 0] = TileShape.Solid;
        shapes[1, 0] = TileShape.Solid;
        TileMap map = new(shapes, [mark]);

        TileMap copy = map.Copy();
        copy.Clear(1, 0);

        Assert.Equal(TileShape.Solid, copy.GetShape(0, 0));
        Assert.Equal(TileShape.Empty, copy.GetShape(1, 0));
        Assert.Equal(TileShape.Solid, map.GetShape(1, 0));
        Assert.Equal([mark], copy.Marks);
    }
}
