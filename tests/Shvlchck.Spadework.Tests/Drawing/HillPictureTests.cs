using Shvlchck.Core;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Spadework.Tests.Drawing;

public sealed class HillPictureTests
{
    private const int PixelsPerTile = 16;

    private static readonly Color HillColor = new(0f, 1f, 0f);

    [Fact]
    public void AHillIsHighestInItsMiddleAndEndsAtTheGround()
    {
        Image picture = Paint(new HillLook { Middle = 5f, TilesWide = 4f, TilesHigh = 2f });

        Assert.Equal((10 * PixelsPerTile, 3 * PixelsPerTile), (picture.Width, picture.Height));
        Assert.InRange(CountFromBottom(picture, 5 * PixelsPerTile), (3 * PixelsPerTile) - 1, 3 * PixelsPerTile);
        Assert.Equal(PixelsPerTile, CountFromBottom(picture, 0));
        Assert.Equal(PixelsPerTile, CountFromBottom(picture, 8 * PixelsPerTile));
    }

    /// <summary>Copies of the picture stand side by side, so a hill that is cut off at one edge must go on at the other.</summary>
    [Fact]
    public void TheEdgesFitEachOther()
    {
        Image picture = Paint(new HillLook { Middle = 9.5f, TilesWide = 6f, TilesHigh = 2f });

        int first = CountFromBottom(picture, 0);
        int last = CountFromBottom(picture, picture.Width - 1);

        Assert.True(first > 2 * PixelsPerTile);
        Assert.InRange(first - last, -1, 1);
    }

    [Fact]
    public void WithoutHillsThereIsOnlyGround()
    {
        Image picture = Paint();

        Assert.Equal(PixelsPerTile, picture.Height);
        Assert.Equal(HillColor, picture.GetPixel(0, 0));
    }

    private static Image Paint(params HillLook[] hills)
    {
        return HillPicture.Paint(
            new BackgroundLayerLook { Speed = 0.5f, Color = HillColor, TilesWide = 10, GroundHeight = 1f, Hills = hills }, PixelsPerTile);
    }

    private static int CountFromBottom(Image picture, int x)
    {
        return Enumerable.Range(0, picture.Height).Count(y => picture.GetPixel(x, y) == HillColor);
    }
}
