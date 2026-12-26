using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Drawing;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.DeepSett.Tests.Drawing;

public sealed class ShapePainterTests
{
    private const int PixelsPerTile = 16;
    private static readonly Color Red = new(1f, 0f, 0f);
    private static readonly Color Blue = new(0f, 0f, 1f);

    [Fact]
    public void ThePictureIsAsLargeAsAllShapesTogether()
    {
        (Image picture, Vector2 middle) = Paint(
            Create(ShapeKind.Box, right: 0f, up: -0.5f, width: 1f, height: 1f, Red),
            Create(ShapeKind.Box, right: 1f, up: 1f, width: 1f, height: 1f, Blue));

        // From half a tile to the left of the feet to one and a half to the right, and from half a tile below to two above.
        Assert.Equal((32, 40), (picture.Width, picture.Height));
        Assert.Equal(new Vector2(0.5f, 0.75f), middle);

        // Red is at the lower left and blue at the upper right. Between them is nothing.
        Assert.Equal(Red, picture.GetPixel(0, 39));
        Assert.Equal(Blue, picture.GetPixel(31, 0));
        Assert.Equal(0f, picture.GetPixel(0, 0).Alpha);
    }

    [Fact]
    public void ALaterShapeCoversAnEarlierOne()
    {
        (Image picture, _) = Paint(
            Create(ShapeKind.Box, right: 0f, up: 0f, width: 1f, height: 1f, Red),
            Create(ShapeKind.Box, right: 0f, up: 0f, width: 0.5f, height: 1f, Blue));

        Assert.Equal((Red, Blue), (picture.GetPixel(0, 8), picture.GetPixel(8, 8)));
    }

    [Fact]
    public void AnOvalLeavesOutItsCornersAndIsTheSameOnBothSides()
    {
        (Image picture, _) = Paint(Create(ShapeKind.Oval, right: 0f, up: 0f, width: 1f, height: 0.5f, Red));

        Assert.Equal(0f, picture.GetPixel(0, 0).Alpha);
        Assert.Equal(Red, picture.GetPixel(8, 0));
        Assert.Equal(Red, picture.GetPixel(0, 4));

        for (int x = 0; x < picture.Width; x++)
        {
            for (int y = 0; y < picture.Height; y++)
            {
                Assert.Equal(picture.GetPixel(x, y), picture.GetPixel(picture.Width - 1 - x, picture.Height - 1 - y));
            }
        }
    }

    private static (Image Picture, Vector2 Middle) Paint(params ShapeLook[] shapes)
    {
        return ShapePainter.Paint(new ShapesLook { Shapes = shapes }, PixelsPerTile);
    }

    private static ShapeLook Create(ShapeKind kind, float right, float up, float width, float height, Color color)
    {
        return new ShapeLook { Kind = kind, Right = right, Up = up, Width = width, Height = height, Color = color };
    }
}
