using Shvlchck.Graphics.Png;

namespace Shvlchck.Graphics.Tests;

public sealed class PngEncoderTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(7, 3)]
    [InlineData(64, 65)]
    public void APictureSurvivesTheTripThroughAFile(int width, int height)
    {
        Image image = TestImages.CreateVaried(width, height);

        Image copy = Image.FromPng(image.ToPng(), "test.png");

        Assert.Equal(width, copy.Width);
        Assert.Equal(height, copy.Height);
        Assert.Equal(image.Pixels.ToArray(), copy.Pixels.ToArray());
    }

    [Fact]
    public void TheChecksumIsTheOneInTheStandard()
    {
        // The end of every PNG file in the world is the letters IEND and this checksum.
        Assert.Equal(0xAE426082, PngChecksum.Calculate("IEND"u8));
    }
}
