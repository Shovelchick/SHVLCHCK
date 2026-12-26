using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

/// <summary>Draws backgrounds with the real graphics card, one pixel of the art for each pixel of the window.</summary>
[Collection(GraphicsCard.CollectionName)]
public sealed class ScrollingBackgroundTests(GraphicsCard graphicsCard)
{
    private const int PixelsPerUnit = 4;

    /// <summary>The window shows 10 x 6 units.</summary>
    private static readonly ScreenSize Screen = new(40, 24) { ArtPixelsPerUnit = PixelsPerUnit };
    private static readonly Vector2 HalfView = new(5f, 3f);

    /// <summary>As high as the window, and narrower than it. No two pixels in a row have the same color.</summary>
    private static readonly Image Art = CreateArt(16, 24);

    /// <summary>Every pixel has to show the right column of the art, without a gap between two copies of it.</summary>
    [Theory]
    [InlineData(0f, 5f)]
    [InlineData(0f, 25f)]
    [InlineData(1f, 5f)]
    [InlineData(1f, 6.25f)]
    [InlineData(1f, 105.5f)]
    [InlineData(0.5f, 5f)]
    [InlineData(0.5f, 15.5f)]
    [InlineData(0.25f, -31f)]
    public void ThePictureIsRepeatedAndMovesWithItsSpeed(float speed, float centerX)
    {
        Image picture = Draw(new Vector2(centerX, HalfView.Y), new BackgroundLayer(Art, speed));

        int movedPixels = (int)(((centerX * speed) - HalfView.X) * PixelsPerUnit);

        for (int x = 0; x < Screen.Width; x++)
        {
            int column = (((x + movedPixels) % Art.Width) + Art.Width) % Art.Width;
            PictureAssert.AssertColor(Art.GetPixel(column, 7), picture, x, 7);
        }
    }

    /// <summary>When the view goes up by 2 units, a picture with half the speed goes down by 1 unit in the window.</summary>
    [Fact]
    public void AboveThePictureIsTheAir()
    {
        Image picture = Draw(HalfView + new Vector2(0f, 2f), new BackgroundLayer(Art, 0.5f));

        PictureAssert.AssertColor(Art.GetPixel(0, 0), picture, 9, PixelsPerUnit - 1);
        PictureAssert.AssertColor(Art.GetPixel(9, 0), picture, 19, PixelsPerUnit);
    }

    [Fact]
    public void NearerPicturesAreInFrontOfFartherOnes()
    {
        Image near = TestImages.CreatePlain(8, 8, Color.White);

        Image picture = Draw(HalfView, new BackgroundLayer(Art, 0.5f), new BackgroundLayer(near, 1f));

        PictureAssert.AssertColor(Color.White, picture, 11, Screen.Height - 1);
        Assert.NotEqual(Color.White, picture.GetPixel(11, 0));
    }

    [Fact]
    public void WhatCannotWorkIsRefusedWithAdvice()
    {
        Assert.Contains("at least one", Assert.Throws<ArgumentException>(() => Draw(HalfView)).Message);
        Assert.Contains("from 0", Assert.Throws<ArgumentException>(() => Draw(HalfView, new BackgroundLayer(Art, 1.5f))).Message);
        Assert.Contains("from 0", Assert.Throws<ArgumentException>(() => Draw(HalfView, new BackgroundLayer(Art, float.NaN))).Message);
    }

    private Image Draw(Vector2 center, params BackgroundLayer[] layers)
    {
        using ScrollingBackground background = new(layers, PixelsPerUnit, graphicsCard.Device);
        using ImageRenderer renderer = new(graphicsCard.Device, Screen);
        Frame frame = new(graphicsCard.Device);
        Camera camera = new() { ViewHeight = 2f * HalfView.Y, Target = new Vector3(center, 0f) };

        frame.Begin(blend: 1f, Screen);
        frame.Clear(background.Air);
        frame.UseCamera(camera);
        background.Draw(frame, camera, layer: -1);
        return renderer.Draw(frame);
    }

    private static Image CreateArt(int width, int height)
    {
        Image image = new(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                image.SetPixel(x, y, new Color((x + 1f) / width, (y + 1f) / height, x % 2));
            }
        }

        return image;
    }
}
