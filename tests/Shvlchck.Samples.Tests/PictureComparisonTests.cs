using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests;

public sealed class PictureComparisonTests
{
    [Fact]
    public void TheSamePictureMatches()
    {
        Assert.Null(PictureComparison.DescribeDifference(new Image(20, 20), new Image(20, 20)));
    }

    [Fact]
    public void ATinyDifferenceEverywhereMatches()
    {
        Assert.Null(PictureComparison.DescribeDifference(CreatePlain(100), CreatePlain(104)));
    }

    [Fact]
    public void ALargerDifferenceEverywhereDoesNotMatch()
    {
        Assert.Contains("400 pixels", PictureComparison.DescribeDifference(CreatePlain(100), CreatePlain(105)));
    }

    [Fact]
    public void AFewVeryDifferentPixelsDoNotMatch()
    {
        // One of 400 pixels is more than the allowed one of 1000.
        Image changed = CreatePlain(100);
        changed.SetPixel(3, 4, Color.White);

        Assert.Contains("1 pixels", PictureComparison.DescribeDifference(CreatePlain(100), changed));
    }

    [Fact]
    public void AnotherSizeDoesNotMatch()
    {
        Assert.Contains("20 by 21", PictureComparison.DescribeDifference(new Image(20, 20), new Image(20, 21)));
    }

    private static Image CreatePlain(int brightness)
    {
        Image image = new(20, 20);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                image.SetPixel(x, y, new Color(brightness / 255f, brightness / 255f, brightness / 255f));
            }
        }

        return image;
    }
}
