using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

/// <summary>Draws small pictures with the real graphics card and looks at single pixels.</summary>
[Collection(GraphicsCard.CollectionName)]
public sealed class DrawingTests : IDisposable
{
    /// <summary>The picture is as many units wide as it has pixels, so the world and the picture are easy to compare.</summary>
    private const int Size = 32;

    private static readonly Color Red = new(1f, 0f, 0f);
    private static readonly Color Green = new(0f, 1f, 0f);
    private static readonly Color Blue = new(0f, 0f, 1f);

    private readonly GraphicsDevice device;
    private readonly ImageRenderer renderer;
    private readonly Frame frame;
    private readonly SpriteSheet white;
    private Mesh? busyMesh;

    public DrawingTests(GraphicsCard graphicsCard)
    {
        device = graphicsCard.Device;
        renderer = new ImageRenderer(device, new ScreenSize(Size, Size));
        frame = new Frame(device);
        white = CreateSheet(TestImages.CreatePlain(4, 4, Color.White));
        StartFrame();
    }

    public void Dispose()
    {
        renderer.Dispose();
    }

    [Fact]
    public void AnEmptyFrameShowsOnlyTheBackground()
    {
        frame.Clear(new Color(0.2f, 0.4f, 0.6f));

        AssertPlain(new Color(0.2f, 0.4f, 0.6f), renderer.Draw(frame));
    }

    [Fact]
    public void ASeeThroughBackgroundStaysSeeThrough()
    {
        frame.Clear(new Color(1f, 0f, 0f, 0.4f));

        AssertPlain(new Color(1f, 0f, 0f, 0.4f), renderer.Draw(frame));
    }

    [Fact]
    public void ASpriteIsWhereTheWorldSaysItIs()
    {
        // From 4 to 12 to the right of the middle, and from 2 to 6 above it.
        DrawSprite(Red, new Vector3(8f, 4f, 0f), new Vector2(8f, 4f));

        Image picture = renderer.Draw(frame);

        AssertColor(Red, picture, 16 + 4, 16 - 6);
        AssertColor(Red, picture, 16 + 11, 16 - 3);
        AssertColor(Color.Black, picture, 16 + 3, 16 - 6);
        AssertColor(Color.Black, picture, 16 + 12, 16 - 3);
        AssertColor(Color.Black, picture, 16 + 4, 16 - 7);
        AssertColor(Color.Black, picture, 16 + 11, 16 - 2);
    }

    [Fact]
    public void ASpriteTurnsCounterclockwise()
    {
        SpriteSheet sheet = CreateSheet(CreateFourCorners());

        // A quarter turn moves the picture's top right corner to the top left.
        frame.Draw(new Sprite(sheet) { Size = new Vector2(Size, Size), Rotation = MathF.PI / 2f });

        Image picture = renderer.Draw(frame);
        AssertColor(Green, picture, 4, 4);
        AssertColor(Red, picture, 4, 27);
    }

    [Fact]
    public void ThePictureOfASpriteIsUprightAndANegativeSizeMirrorsIt()
    {
        SpriteSheet sheet = CreateSheet(CreateFourCorners());
        frame.Draw(new Sprite(sheet) { Size = new Vector2(Size, Size) });
        Image upright = renderer.Draw(frame);

        StartFrame();
        frame.Draw(new Sprite(sheet) { Size = new Vector2(-Size, Size) });
        Image mirrored = renderer.Draw(frame);

        AssertColor(Red, upright, 4, 4);
        AssertColor(Green, upright, 27, 4);
        AssertColor(Blue, upright, 4, 27);
        AssertColor(Color.White, upright, 27, 27);
        AssertColor(Green, mirrored, 4, 4);
        AssertColor(Red, mirrored, 27, 4);
    }

    [Theory]
    [InlineData(TextureFilter.Smooth)]
    [InlineData(TextureFilter.Pixelated)]
    public void ARegionNeverShowsItsNeighborsOnTheSheet(TextureFilter filter)
    {
        SpriteSheet sheet = new(device.CreateTexture(CreateFourCorners(), filter), pixelsPerUnit: 1f);

        frame.Draw(new Sprite(sheet) { Region = new PixelRegion(2, 0, 2, 2), Size = new Vector2(Size, Size) });

        AssertPlain(Green, renderer.Draw(frame));
    }

    [Fact]
    public void OnlyASmoothTextureMixesItsPixels()
    {
        Image middleSmooth = DrawCorners(TextureFilter.Smooth);
        Image middlePixelated = DrawCorners(TextureFilter.Pixelated);

        Color smooth = middleSmooth.GetPixel(15, 4);
        Assert.InRange(smooth.Red, 0.3f, 0.7f);
        Assert.InRange(smooth.Green, 0.3f, 0.7f);
        AssertColor(Red, middlePixelated, 15, 4);
        AssertColor(Green, middlePixelated, 16, 4);
    }

    [Fact]
    public void ANearerSpriteCoversAFartherOneWhateverTheOrder()
    {
        DrawSprite(Red, new Vector3(0f, 0f, 1f));
        DrawSprite(Blue, new Vector3(0f, 0f, 0f));

        AssertPlain(Red, renderer.Draw(frame));
    }

    [Fact]
    public void AtTheSameDepthTheLaterSpriteIsOnTop()
    {
        DrawSprite(Red);
        DrawSprite(Blue);

        AssertPlain(Blue, renderer.Draw(frame));
    }

    [Fact]
    public void SeeThroughSpritesAreMixedFromBackToFront()
    {
        DrawSprite(Red with { Alpha = 0.5f }, new Vector3(0f, 0f, 1f));
        DrawSprite(Blue with { Alpha = 0.5f }, new Vector3(0f, 0f, 0f));

        // Half of the blue one is left after the red one covers it, and a quarter of the black background.
        AssertPlain(new Color(0.5f, 0f, 0.25f), renderer.Draw(frame));
    }

    [Fact]
    public void ASmoothEdgeDoesNotTurnDark()
    {
        // The see-through half is black in the file, which must not darken the white half next to it.
        Image image = new(2, 1);
        image.SetPixel(0, 0, Color.White);
        image.SetPixel(1, 0, new Color(0f, 0f, 0f, 0f));
        frame.Clear(Color.White);

        frame.Draw(new Sprite(CreateSheet(image)) { Size = new Vector2(Size, Size) });

        AssertPlain(Color.White, renderer.Draw(frame));
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void ASolidMeshHidesOnlyWhatIsBehindIt(CameraView view)
    {
        UseCamera(view);
        DrawBox(Green);
        DrawSprite(Red, new Vector3(-4f, 0f, 6f), new Vector2(4f, 4f));
        DrawSprite(Blue, new Vector3(4f, 0f, -6f), new Vector2(4f, 4f));

        Image picture = renderer.Draw(frame);

        AssertColor(Red, picture, 11, 16);
        AssertColor(Green, picture, 19, 16);
    }

    [Fact]
    public void ASpriteCanPassThroughAMesh()
    {
        // Turned by 45 degrees, the box has an edge in front. The sprite sticks out of the box on both sides.
        DrawBox(Green, Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 4f), z: -4f);
        DrawSprite(Red, new Vector3(0f, 0f, 0f), new Vector2(Size, 2f));

        Image picture = renderer.Draw(frame);

        // The front edge of the box is about 3.1 nearer than the sprite, and its sides get farther toward the left and right.
        AssertColor(Green, picture, 16, 16);
        AssertColor(Red, picture, 16 - 5, 16);
        AssertColor(Red, picture, 16 + 5, 16);
        AssertColor(Green, picture, 16 + 5, 16 - 3);
    }

    [Fact]
    public void AHigherLayerCoversAMeshEvenFromBehind()
    {
        DrawBox(Green);
        DrawSprite(Red, new Vector3(0f, 0f, -8f), new Vector2(4f, 4f), layer: 1);

        Image picture = renderer.Draw(frame);

        AssertColor(Red, picture, 16, 16);
        AssertColor(Green, picture, 16, 12);
    }

    [Fact]
    public void ALowerLayerIsCoveredEvenWhenItIsInFront()
    {
        DrawBox(Green);
        DrawSprite(Red, new Vector3(0f, 0f, 9f), new Vector2(4f, 4f), layer: -1);

        AssertColor(Green, renderer.Draw(frame), 16, 16);
    }

    [Fact]
    public void MeshesInALayerStillHideEachOther()
    {
        DrawBox(Green, layer: 0);
        DrawBox(Blue, z: -20f, layer: 1);
        DrawBox(Red, z: 0f, layer: 1);
        DrawBox(Blue, z: -20f, layer: 1);

        AssertColor(Red, renderer.Draw(frame), 16, 16);
    }

    [Fact]
    public void ASeeThroughMeshShowsWhatIsBehindIt()
    {
        DrawBox(Green with { Alpha = 0.5f });
        DrawSprite(Red, new Vector3(0f, 0f, -8f));

        AssertColor(new Color(0.5f, 0.5f, 0f), renderer.Draw(frame), 16, 16);
    }

    [Fact]
    public void TheScreenPositionOfThePerspectiveCameraMatchesThePicture()
    {
        Camera camera = UseCamera(CameraView.Perspective);
        Vector3 position = new(6f, 3f, -9f);
        DrawSprite(Red, position, new Vector2(3f, 3f));

        Image picture = renderer.Draw(frame);
        Vector2 screenPosition = camera.WorldToScreen(position, frame.ScreenSize)!.Value;

        AssertColor(Red, picture, (int)screenPosition.X, (int)screenPosition.Y);
    }

    [Fact]
    public void ALotOfSpritesArriveInOneFrame()
    {
        // More than the sprite buffer holds at first, and one sprite for each pixel in the last layer.
        for (int count = 0; count < 5000; count++)
        {
            DrawSprite(Blue);
        }

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                DrawSprite(Red, new Vector3(x + 0.5f - (Size / 2f), y + 0.5f - (Size / 2f), 0f), Vector2.One, layer: 1);
            }
        }

        AssertPlain(Red, renderer.Draw(frame));
    }

    [Fact]
    public void TheScreenIsMeasuredFromItsTopLeftCornerWhateverTheCamera()
    {
        frame.UseCamera(new Camera { ViewHeight = 3f, Target = new Vector3(50f, 60f, 70f) });
        DrawOnScreen(Red, new Vector3(4f, 3f, 0f), new Vector2(8f, 6f));

        Image picture = renderer.Draw(frame);

        AssertColor(Red, picture, 0, 0);
        AssertColor(Red, picture, 7, 5);
        AssertColor(Color.Black, picture, 8, 5);
        AssertColor(Color.Black, picture, 7, 6);
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TheScreenCoversEverythingInTheWorld(CameraView view)
    {
        DrawOnScreen(Red, new Vector3(16f, 16f, -50f), new Vector2(4f, 4f), layer: -5);
        UseCamera(view);
        DrawBox(Green, layer: 3);
        DrawSprite(Blue, new Vector3(0f, 0f, 9f), new Vector2(8f, 8f), layer: 4);

        Image picture = renderer.Draw(frame);

        AssertColor(Red, picture, 16, 16);
        AssertColor(Blue, picture, 13, 16);
    }

    [Fact]
    public void OnTheScreenLayerThenZThenOrderDecideWhatCovers()
    {
        Vector2 all = new(Size, Size);
        Vector3 middle = new(Size / 2f, Size / 2f, 0f);

        DrawOnScreen(Red, middle, all);
        DrawOnScreen(Blue, middle, all);
        AssertPlain(Blue, renderer.Draw(frame));

        DrawOnScreen(Green, middle + Vector3.UnitZ, all);
        DrawOnScreen(Red, middle, all);
        AssertPlain(Green, renderer.Draw(frame));

        DrawOnScreen(Color.White, middle - Vector3.UnitZ, all, layer: 1);
        AssertPlain(Color.White, renderer.Draw(frame));
    }

    [Fact]
    public void ASpriteOnTheScreenIsUprightAndTurnsCounterclockwise()
    {
        Sprite corners = new(CreateSheet(CreateFourCorners()))
        {
            Position = new Vector3(Size / 2f, Size / 2f, 0f),
            Size = new Vector2(Size, Size),
        };
        frame.DrawOnScreen(corners);
        Image upright = renderer.Draw(frame);

        StartFrame();
        frame.DrawOnScreen(corners with { Rotation = MathF.PI / 2f });
        Image turned = renderer.Draw(frame);

        AssertColor(Red, upright, 4, 4);
        AssertColor(Green, upright, 27, 4);
        AssertColor(Blue, upright, 4, 27);
        AssertColor(Green, turned, 4, 4);
        AssertColor(Red, turned, 4, 27);
    }

    [Fact]
    public void ATextShowsThePicturesOfItsCharacters()
    {
        // The picture of the letters is 8 by 16, starts at (1, 2) and is plain white.
        SpriteSheet picture = CreateSheet(TestImages.CreatePlain(TestFonts.PictureWidth, TestFonts.PictureHeight, Color.White));
        frame.DrawOnScreen(new Text(TestFonts.Create(picture), "a b") { LineHeight = 20f, Color = Red });

        Image result = renderer.Draw(frame);

        AssertColor(Color.Black, result, 0, 2);
        AssertColor(Color.Black, result, 1, 1);
        AssertColor(Red, result, 1, 2);
        AssertColor(Red, result, 8, 17);
        AssertColor(Color.Black, result, 9, 17);
        AssertColor(Color.Black, result, 8, 18);
        AssertColor(Red, result, 16, 2);
    }

    [Fact]
    public void DrawingMakesNoGarbage()
    {
        // The first pictures make the lists and buffers large enough.
        for (int count = 0; count < 5; count++)
        {
            DrawBusyFrame();
        }

        // Reading the picture back makes an image, which is garbage that only screenshots have.
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        DrawBusyFrame();
        long allocatedByOneFrame = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        Assert.InRange(allocatedByOneFrame, 0, GetImageAllocation());
    }

    [Fact]
    public void ADisposedDeviceMakesNothing()
    {
        GraphicsDevice otherDevice = new(debugMode: true);
        ((IDisposable)otherDevice).Dispose();

        Assert.Throws<ObjectDisposedException>(() => otherDevice.CreateTexture(new Image(1, 1)));
        Assert.Throws<ObjectDisposedException>(() => otherDevice.CreateMesh(MeshData.CreateBox(Vector3.One)));
    }

    private static Image CreateFourCorners()
    {
        Image image = new(4, 4);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Color left = y < 2 ? Red : Blue;
                Color right = y < 2 ? Green : Color.White;
                image.SetPixel(x, y, x < 2 ? left : right);
            }
        }

        return image;
    }

    private static long GetImageAllocation()
    {
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        Image image = new(Size, Size);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
        GC.KeepAlive(image);
        return allocated;
    }

    private static void AssertPlain(Color expected, Image picture)
    {
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                AssertColor(expected, picture, x, y);
            }
        }
    }

    private static void AssertColor(Color expected, Image picture, int x, int y)
    {
        const float Tolerance = 2.5f / 255f;
        Color actual = picture.GetPixel(x, y);

        bool isClose = MathF.Abs(expected.Red - actual.Red) <= Tolerance
            && MathF.Abs(expected.Green - actual.Green) <= Tolerance
            && MathF.Abs(expected.Blue - actual.Blue) <= Tolerance
            && MathF.Abs(expected.Alpha - actual.Alpha) <= Tolerance;

        Assert.True(isClose, $"The pixel at ({x}, {y}) should be {expected}, but it is {actual}.");
    }

    private void StartFrame()
    {
        frame.Begin(blend: 1f, new ScreenSize(Size, Size));
        UseCamera(CameraView.Flat);
    }

    private Camera UseCamera(CameraView view)
    {
        Camera camera = new() { View = view, ViewHeight = Size };
        frame.UseCamera(camera);
        return camera;
    }

    private SpriteSheet CreateSheet(Image image)
    {
        return new SpriteSheet(device.CreateTexture(image), pixelsPerUnit: 1f);
    }

    /// <summary>Draws a plain sprite, which fills the picture unless it gets a size.</summary>
    private void DrawSprite(Color color, Vector3 position = default, Vector2? size = null, int layer = 0)
    {
        frame.Draw(new Sprite(white)
        {
            Position = position,
            Size = size ?? new Vector2(Size, Size),
            Tint = color,
            Layer = layer,
        });
    }

    private void DrawOnScreen(Color color, Vector3 position, Vector2 size, int layer = 0)
    {
        frame.DrawOnScreen(new Sprite(white) { Position = position, Size = size, Tint = color, Layer = layer });
    }

    /// <summary>Draws a box that is 10 units wide in each direction.</summary>
    private void DrawBox(Color color, Quaternion? rotation = null, float z = 0f, int layer = 0)
    {
        frame.Draw(new MeshInstance(device.CreateMesh(MeshData.CreateBox(new Vector3(10f))), white.Texture)
        {
            Position = new Vector3(0f, 0f, z),
            Rotation = rotation ?? Quaternion.Identity,
            Tint = color,
            Layer = layer,
        });
    }

    private Image DrawCorners(TextureFilter filter)
    {
        StartFrame();
        SpriteSheet sheet = new(device.CreateTexture(CreateFourCorners(), filter), pixelsPerUnit: 1f);
        frame.Draw(new Sprite(sheet) { Size = new Vector2(Size, Size) });
        return renderer.Draw(frame);
    }

    /// <summary>Uses everything that a frame can do, without making new textures or meshes.</summary>
    private void DrawBusyFrame()
    {
        frame.Begin(blend: 1f, new ScreenSize(Size, Size));
        frame.Draw(new MeshInstance(busyMesh ??= device.CreateMesh(MeshData.CreateBox(Vector3.One)), white.Texture));

        for (int count = 0; count < 2000; count++)
        {
            DrawSprite(Red, new Vector3(0f, 0f, count % 17), layer: count % 3);
            DrawOnScreen(Red, new Vector3(0f, 0f, count % 17), Vector2.One, layer: count % 3);
        }

        renderer.Draw(frame);
    }
}
