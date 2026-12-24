namespace Shvlchck.Graphics.Tests;

public sealed class PicturePartTests
{
    [Fact]
    public void ThePixelsAreTheSameRectangle()
    {
        PicturePart part = new() { X = 1, Y = 2, Width = 3, Height = 4 };

        Assert.Equal(new PixelRegion(1, 2, 3, 4), part.Pixels);
    }
}
