using Shvlchck.Cli.Tests;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

public sealed class ImageTests
{
    [Fact]
    public void ANewImageIsSeeThrough()
    {
        Image image = new(2, 3);

        Assert.Equal(2, image.Width);
        Assert.Equal(3, image.Height);
        Assert.Equal(new Color(0f, 0f, 0f, 0f), image.GetPixel(1, 2));
    }

    [Fact]
    public void APixelKeepsItsColor()
    {
        Color color = new(1f, 0.2f, 0.6f, 0.4f);
        Image image = new(3, 2);

        image.SetPixel(2, 1, color);

        Assert.Equal(color, image.GetPixel(2, 1));
        Assert.Equal(new Color(0f, 0f, 0f, 0f), image.GetPixel(1, 1));
        Assert.Equal([255, 51, 153, 102], image.Pixels[^4..].ToArray());
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(Image.MaximumSize + 1, 1)]
    [InlineData(1, Image.MaximumSize + 1)]
    public void ImpossibleSizesAreRejected(int width, int height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Image(width, height));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(2, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 3)]
    public void PixelsOutsideThePictureAreRejected(int x, int y)
    {
        Image image = new(2, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => image.GetPixel(x, y));
        Assert.Throws<ArgumentOutOfRangeException>(() => image.SetPixel(x, y, Color.White));
    }

    [Fact]
    public void LoadReadsAPictureFromTheGamesData()
    {
        using TemporaryFolder folder = new();
        Image image = TestImages.CreateVaried(9, 5);
        image.SavePng(folder.PathTo("ball.png"));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        Assert.Equal(image.Pixels.ToArray(), Image.Load(data, "ball.png").Pixels.ToArray());
        Assert.Contains("missing.png", Assert.Throws<ShvlchckException>(() => Image.Load(data, "missing.png")).Message);
    }

    [Fact]
    public void SavePngWritesAFileThatCanBeReadAgain()
    {
        Image image = TestImages.CreateVaried(9, 5);
        string path = Path.Combine(Path.GetTempPath(), $"shvlchck-{Guid.NewGuid()}.png");

        try
        {
            image.SavePng(path);
            Image copy = Image.FromPng(File.ReadAllBytes(path), path);

            Assert.Equal(image.Pixels.ToArray(), copy.Pixels.ToArray());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
