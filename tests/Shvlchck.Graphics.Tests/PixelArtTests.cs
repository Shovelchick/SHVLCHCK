using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;
using static Shvlchck.Graphics.Tests.PictureAssert;

namespace Shvlchck.Graphics.Tests;

/// <summary>Draws pixel art in windows of many sizes, with the real graphics card.</summary>
[Collection(GraphicsCard.CollectionName)]
public sealed class PixelArtTests : IDisposable
{
    private const int PixelsPerUnit = 4;

    /// <summary>The sheet has two by two tiles, and each tile is one unit wide.</summary>
    private const int TilesPerSide = 2;

    /// <summary>The world has this many tiles on each side of its origin, more than any picture here shows.</summary>
    private const int WorldReach = 16;

    private readonly GraphicsDevice device;
    private readonly Frame frame;
    private readonly Image tilePicture = CreateTilePicture();
    private readonly SpriteSheet tiles;
    private readonly SpriteSheet white;
    private readonly SpriteSheet smoothWhite;

    public PixelArtTests(GraphicsCard graphicsCard)
    {
        device = graphicsCard.Device;
        frame = new Frame(device);
        tiles = new SpriteSheet(device.CreateTexture(tilePicture, TextureFilter.Pixelated), PixelsPerUnit);
        Image plain = TestImages.CreatePlain(1, 1, Color.White);
        white = new SpriteSheet(device.CreateTexture(plain, TextureFilter.Pixelated), pixelsPerUnit: 1f);
        smoothWhite = new SpriteSheet(device.CreateTexture(plain, TextureFilter.Smooth), pixelsPerUnit: 1f);
    }

    public void Dispose()
    {
        tiles.Texture.Dispose();
        white.Texture.Dispose();
        smoothWhite.Texture.Dispose();
    }

    /// <summary>
    /// Every pixel must have the color of the art that <see cref="Camera.ScreenToWorld"/> finds there. A line between two tiles, a
    /// piece of the wrong tile or a picture that is moved a little would all give another color.
    /// </summary>
    [Theory]
    [InlineData(64, 48)]
    [InlineData(65, 49)]
    [InlineData(97, 40)]
    [InlineData(40, 97)]
    [InlineData(31, 23)]
    public void EveryPixelShowsTheArtThatTheCameraFindsThere(int width, int height)
    {
        ScreenSize screen = new(width, height) { ArtPixelsPerUnit = PixelsPerUnit };
        using ImageRenderer renderer = new(device, screen);

        for (int place = 0; place < 40; place++)
        {
            // Small uneven steps give the camera many different places between two pixels.
            Camera camera = CreateCamera(new Vector3((place * 0.0371f) - 0.7f, 0.4f - (place * 0.0293f), 0f));

            Image picture = DrawWorld(renderer, screen, camera);

            AssertShowsTheWorld(picture, screen, camera);
        }
    }

    [Fact]
    public void FarFromTheOriginTheArtIsStillExact()
    {
        ScreenSize screen = new(64, 48) { ArtPixelsPerUnit = PixelsPerUnit };
        using ImageRenderer renderer = new(device, screen);
        Vector3 far = new(2000f, -1000f, 0f);
        Camera camera = CreateCamera(far + new Vector3(0.37f, 0.12f, 0f));

        AssertShowsTheWorld(DrawWorld(renderer, screen, camera, far), screen, camera);
    }

    [Theory]
    [InlineData(64, 48, 3)]
    [InlineData(65, 49, 3)]
    [InlineData(128, 96, 6)]
    public void EveryPixelOfTheArtBecomesASquareOfTheSameSize(int width, int height, int expectedSide)
    {
        ScreenSize screen = new(width, height) { ArtPixelsPerUnit = PixelsPerUnit };
        using ImageRenderer renderer = new(device, screen);
        Camera camera = CreateCamera(new Vector3(0.123f, 0.456f, 0f));

        Image picture = DrawWorld(renderer, screen, camera);

        Vector2 corner = camera.WorldToScreen(new Vector3(0f, 1f, 0f), screen)!.Value;
        int left = (int)MathF.Round(corner.X);
        int top = (int)MathF.Round(corner.Y);

        for (int y = 0; y < expectedSide * PixelsPerUnit; y++)
        {
            for (int x = 0; x < expectedSide * PixelsPerUnit; x++)
            {
                // The tile at the origin is the first one of the sheet, and its picture starts at the top.
                AssertColor(tilePicture.GetPixel(x / expectedSide, y / expectedSide), picture, left + x, top + y);
            }
        }
    }

    [Fact]
    public void AThingThatMovesWithTheCameraStaysOnTheSamePixels()
    {
        ScreenSize screen = new(65, 49) { ArtPixelsPerUnit = PixelsPerUnit };
        using ImageRenderer renderer = new(device, screen);
        byte[]? firstPicture = null;

        for (int place = 0; place < 60; place++)
        {
            Vector3 target = new(place * 0.0371f, place * -0.0293f, 0f);
            Start(screen, CreateCamera(target));
            frame.Draw(new Sprite(white) { Position = target + new Vector3(0.31f, 0.17f, 0f), Size = new Vector2(0.8f, 1.7f) });

            byte[] picture = renderer.Draw(frame).Pixels.ToArray();

            firstPicture ??= picture;
            Assert.Equal(firstPicture, picture);
        }
    }

    [Fact]
    public void AMovingThingAlwaysCoversTheSameNumberOfPixels()
    {
        ScreenSize screen = new(64, 48) { ArtPixelsPerUnit = PixelsPerUnit };
        using ImageRenderer renderer = new(device, screen);

        for (int place = 0; place < 40; place++)
        {
            Start(screen, CreateCamera(Vector3.Zero));
            frame.Draw(new Sprite(white) { Position = new Vector3(place * 0.0137f, 0f, 0f), Size = new Vector2(1f, 1f) });

            // A unit is 4 pixels of the art, and each of them is 3 pixels wide here.
            Assert.Equal(12 * 12, CountPixels(renderer.Draw(frame), Color.White));
        }
    }

    /// <summary>Texts have smooth pictures. They must not jump from pixel to pixel in a way that looks uneven.</summary>
    [Fact]
    public void ASmoothPictureStaysWhereItIs()
    {
        ScreenSize screen = new(64, 48) { ArtPixelsPerUnit = PixelsPerUnit };
        Sprite wide = new(smoothWhite) { Position = new Vector3(0.0417f, 0f, 0f), Size = Vector2.One };

        Assert.Equal(wide.Position, FindPlace(screen, wide));
        Assert.NotEqual(wide.Position, FindPlace(screen, wide with { Sheet = white }));
    }

    [Fact]
    public void ATurnedPictureStaysWhereItIs()
    {
        ScreenSize screen = new(64, 48) { ArtPixelsPerUnit = PixelsPerUnit };
        Sprite turned = new(white) { Position = new Vector3(0.0417f, 0f, 0f), Rotation = 0.2f };

        Assert.Equal(turned.Position, FindPlace(screen, turned));
    }

    [Theory]
    [InlineData(CameraView.Perspective, 0f)]
    [InlineData(CameraView.Flat, 0.2f)]
    public void ADeepOrTurnedViewIsDrawnAsUsual(CameraView view, float turn)
    {
        Camera camera = CreateCamera(new Vector3(0.123f, 0.456f, 0f));
        camera.View = view;
        camera.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitX, turn);

        AssertPixelArtChangesNothing(() => DrawTiles(Vector3.Zero), camera);
    }

    [Fact]
    public void WhatIsOnTheScreenIsDrawnAsUsual()
    {
        AssertPixelArtChangesNothing(
            () =>
            {
                frame.DrawOnScreen(new Sprite(tiles) { Position = new Vector3(20.3f, 17.8f, 0f), Size = new Vector2(21.7f, 9.2f) });
                frame.DrawOnScreen(new Sprite(smoothWhite) { Position = new Vector3(40.3f, 30.1f, 0f), Size = new Vector2(5.5f) });
            },
            CreateCamera(new Vector3(0.123f, 0.456f, 0f)));
    }

    [Fact]
    public void PixelArtMakesNoGarbage()
    {
        ScreenSize screen = new(64, 48) { ArtPixelsPerUnit = PixelsPerUnit };
        using ImageRenderer renderer = new(device, screen);
        Camera camera = CreateCamera(Vector3.Zero);

        // The first pictures make the lists and buffers large enough.
        for (int count = 0; count < 5; count++)
        {
            DrawWorld(renderer, screen, camera);
        }

        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        DrawWorld(renderer, screen, camera);
        long allocatedByPicture = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        // Reading the picture back makes an image, which is garbage that only screenshots have.
        long imageBefore = GC.GetAllocatedBytesForCurrentThread();
        GC.KeepAlive(new Image(screen.Width, screen.Height));
        Assert.InRange(allocatedByPicture, 0, GC.GetAllocatedBytesForCurrentThread() - imageBefore);
    }

    private static Camera CreateCamera(Vector3 target)
    {
        return new Camera { Target = target, ViewHeight = 4f, MinimumViewWidth = 5f };
    }

    /// <summary>Makes a picture in which every pixel has another color, so that no mistake can hide.</summary>
    private static Image CreateTilePicture()
    {
        const int Side = TilesPerSide * PixelsPerUnit;
        Image picture = new(Side, Side);

        for (int y = 0; y < Side; y++)
        {
            for (int x = 0; x < Side; x++)
            {
                picture.SetPixel(x, y, new Color((x + 1f) / Side, (y + 1f) / Side, (x + y) % 2));
            }
        }

        return picture;
    }

    private static int CountPixels(Image picture, Color color)
    {
        return (from y in Enumerable.Range(0, picture.Height)
                from x in Enumerable.Range(0, picture.Width)
                where picture.GetPixel(x, y) == color
                select x).Count();
    }

    private static int FindInSheet(int tile)
    {
        return ((tile % TilesPerSide) + TilesPerSide) % TilesPerSide * PixelsPerUnit;
    }

    private void Start(ScreenSize screen, Camera camera)
    {
        frame.Begin(blend: 1f, screen);
        frame.UseCamera(camera);
    }

    private Image DrawWorld(ImageRenderer renderer, ScreenSize screen, Camera camera, Vector3 middle = default)
    {
        Start(screen, camera);
        DrawTiles(middle);
        return renderer.Draw(frame);
    }

    private void DrawTiles(Vector3 middle)
    {
        for (int row = (int)middle.Y - WorldReach; row < middle.Y + WorldReach; row++)
        {
            for (int column = (int)middle.X - WorldReach; column < middle.X + WorldReach; column++)
            {
                frame.Draw(new Sprite(tiles)
                {
                    Region = new PixelRegion(FindInSheet(column), FindInSheet(row), PixelsPerUnit, PixelsPerUnit),
                    Position = new Vector3(column + 0.5f, row + 0.5f, 0f),
                });
            }
        }
    }

    private void AssertShowsTheWorld(Image picture, ScreenSize screen, Camera camera)
    {
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                Vector3 point = camera.ScreenToWorld(new Vector2(x + 0.5f, y + 0.5f), screen)!.Value;
                int column = (int)MathF.Floor(point.X);
                int row = (int)MathF.Floor(point.Y);
                int artX = (int)((point.X - column) * PixelsPerUnit);
                int artY = (int)((row + 1 - point.Y) * PixelsPerUnit);

                AssertColor(tilePicture.GetPixel(FindInSheet(column) + artX, FindInSheet(row) + artY), picture, x, y);
            }
        }
    }

    private void AssertPixelArtChangesNothing(Action draw, Camera camera)
    {
        ScreenSize screen = new(65, 49);
        using ImageRenderer renderer = new(device, screen);
        Start(screen, camera);
        draw();
        byte[] usual = renderer.Draw(frame).Pixels.ToArray();

        Start(screen with { ArtPixelsPerUnit = PixelsPerUnit }, camera);
        draw();

        Assert.Equal(usual, renderer.Draw(frame).Pixels.ToArray());
        Assert.Contains(usual, part => part is not (0 or 255));
    }

    /// <summary>Finds where the engine puts a sprite.</summary>
    private static Vector3 FindPlace(ScreenSize screen, Sprite sprite)
    {
        PixelArtGrid grid = new CameraPose(CreateCamera(Vector3.Zero), screen).Grid!.Value;
        return grid.Place(SpriteInstance.Create(sprite), sprite.Sheet.Texture).Center;
    }
}
