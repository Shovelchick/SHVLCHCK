using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Sdl3;
using static Shvlchck.Graphics.Tests.PictureAssert;

namespace Shvlchck.Graphics.Tests;

/// <summary>Draws the same things with and without smooth edges, with the real graphics card.</summary>
[Collection(GraphicsCard.CollectionName)]
public sealed class SmoothEdgesTests : IDisposable
{
    /// <summary>The picture is as many units wide as it has pixels.</summary>
    private const int Size = 32;

    private static readonly Color Red = new(1f, 0f, 0f);
    private static readonly Color Green = new(0f, 1f, 0f);
    private static readonly Color Blue = new(0f, 0f, 1f);
    private static readonly Quaternion Slanted = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 0.3f);

    private readonly GraphicsDevice device;
    private readonly StringWriter warnings = new();
    private readonly ImageRenderer smooth;
    private readonly ImageRenderer rough;
    private readonly Frame frame;
    private readonly SpriteSheet white;
    private readonly Mesh box;

    public SmoothEdgesTests(GraphicsCard graphicsCard)
    {
        device = graphicsCard.Device;
        smooth = new ImageRenderer(device, new ScreenSize(Size, Size), new EdgeSmoothing(isWanted: true, warnings));
        rough = new ImageRenderer(device, new ScreenSize(Size, Size));
        frame = new Frame(device);
        white = new SpriteSheet(device.CreateTexture(TestImages.CreatePlain(1, 1, Color.White)), pixelsPerUnit: 1f);
        box = device.CreateMesh(MeshData.CreateBox(new Vector3(12f)));
        Assert.SkipWhen(warnings.ToString().Length > 0, "This graphics card cannot smooth edges.");
        StartFrame();
    }

    public void Dispose()
    {
        box.Dispose();
        white.Texture.Dispose();
        smooth.Dispose();
        rough.Dispose();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlySmoothEdgesMixTheShapeWithWhatIsBehindIt(bool isLit)
    {
        DrawBox(Green, rotation: Slanted);

        if (isLit)
        {
            frame.UseLight(new Light { Direction = -Vector3.UnitZ, Strength = 1f, AmbientStrength = 0f });
        }

        Assert.Equal(0, CountOtherColors(rough.Draw(frame), Color.Black, Green));
        Image picture = smooth.Draw(frame);
        Assert.InRange(CountOtherColors(picture, Color.Black, Green), 20, 60);
        AssertColor(Green, picture, 16, 16);
        AssertColor(Color.Black, picture, 1, 1);
    }

    [Fact]
    public void TheEdgeOfAWallInFrontOfASpriteIsSmoothToo()
    {
        DrawBox(Green, rotation: Slanted);
        DrawSprite(Red, new Vector3(0f, 0f, -10f), new Vector2(Size));

        Assert.Equal(0, CountOtherColors(rough.Draw(frame), Red, Green));
        Assert.InRange(CountOtherColors(smooth.Draw(frame), Red, Green), 20, 60);
    }

    [Fact]
    public void LayersStillCoverEachOther()
    {
        DrawBox(Green, layer: 0, rotation: Slanted);
        DrawSprite(Red, new Vector3(0f, 0f, -9f), new Vector2(8f), layer: 1);
        DrawBox(Blue, layer: 2, z: -30f, scale: 0.25f);
        DrawSprite(Color.White, new Vector3(0f, 0f, 9f), new Vector2(2f), layer: -1);

        Image picture = smooth.Draw(frame);

        AssertColor(Blue, picture, 16, 16);
        AssertColor(Red, picture, 13, 13);
        AssertColor(Green, picture, 11, 16);

        // The edge of the lowest shape is still mixed after two more passes.
        Assert.InRange(CountOtherColors(picture, Color.Black, Green, Red, Blue), 20, 60);
        Assert.Equal(0, CountOtherColors(rough.Draw(frame), Color.Black, Green, Red, Blue));
    }

    [Fact]
    public void WhatIsOnTheScreenLooksExactlyTheSame()
    {
        // The varied picture stands for letters. The places between pixels and the turned sprite have edges that could change.
        SpriteSheet letters = new(
            device.CreateTexture(TestImages.CreateVaried(TestFonts.PictureWidth, TestFonts.PictureHeight)), pixelsPerUnit: 1f);
        frame.Clear(new Color(0.3f, 0.5f, 0.7f));
        frame.DrawOnScreen(new Sprite(white)
        {
            Position = new Vector3(15.3f, 15.6f, 0f),
            Size = new Vector2(17.5f),
            Rotation = 0.4f,
            Tint = Red with { Alpha = 0.5f },
        });
        frame.DrawOnScreen(new Text(TestFonts.Create(letters), "a b")
        {
            LineHeight = 17f,
            Position = new Vector3(3.3f, 4.6f, 0f),
            Layer = 1,
        });

        Assert.Equal(rough.Draw(frame).Pixels.ToArray(), smooth.Draw(frame).Pixels.ToArray());
    }

    [Fact]
    public void ASeeThroughMenuCoversTheMixedEdgesOfTheWorld()
    {
        DrawBox(Green, rotation: Slanted);
        Image world = smooth.Draw(frame);

        frame.DrawOnScreen(new Sprite(white)
        {
            Position = new Vector3(Size / 2f, Size / 2f, 0f),
            Size = new Vector2(Size),
            Tint = Color.Black with { Alpha = 0.5f },
        });
        Image withMenu = smooth.Draw(frame);

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                AssertColor(new Color(0f, world.GetPixel(x, y).Green / 2f, 0f), withMenu, x, y);
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnEdgeNeverShowsTheOtherSideOfTheTexture(bool isLit)
    {
        // Red on the left and blue on the right. A point just outside the left edge would be blue, because textures repeat.
        Image halves = new(2, 1);
        halves.SetPixel(0, 0, Red);
        halves.SetPixel(1, 0, Blue);
        using Texture texture = device.CreateTexture(halves, TextureFilter.Pixelated);
        using Mesh wall = device.CreateMesh(MeshData.CreateBox(new Vector3(8f)));

        if (isLit)
        {
            frame.UseLight(new Light { Direction = -Vector3.UnitZ, Strength = 1f, AmbientStrength = 0f });
        }

        // Its edges cover less than half of the pixels at both sides, so the middle of those pixels is outside.
        frame.Draw(new MeshInstance(wall, texture) { Scale = new Vector3(1.05f) });
        Image picture = smooth.Draw(frame);

        Color left = picture.GetPixel(11, 16);
        Color right = picture.GetPixel(20, 16);
        Assert.InRange(left.Red, 0.1f, 0.6f);
        Assert.Equal(0f, left.Blue);
        Assert.InRange(right.Blue, 0.1f, 0.6f);
        Assert.Equal(0f, right.Red);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ACardThatCannotSmoothDrawsAsBeforeWithOneWarning(bool canKeepColors)
    {
        // It can do either the colors or the depths, but smoothing needs both.
        SdlGpuTextureFormat impossibleFormat = canKeepColors ? SdlGpuTextureFormat.DepthFloat32 : SdlGpuTextureFormat.Rgba8;
        EdgeSmoothing smoothing = new(isWanted: true, warnings) { CanKeepFourSamples = (_, format) => format != impossibleFormat };
        using ImageRenderer renderer = new(device, new ScreenSize(Size, Size), smoothing);
        DrawBox(Green, rotation: Slanted);

        renderer.Draw(frame);
        Image picture = renderer.Draw(frame);

        Assert.Equal(rough.Draw(frame).Pixels.ToArray(), picture.Pixels.ToArray());
        string warning = Assert.Single(warnings.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
        Assert.StartsWith("Warning: the edges of 3D shapes are not smooth. SHV2006: ", warning);
    }

    [Fact]
    public void AGameThatDoesNotWantItNeverAsksTheCard()
    {
        EdgeSmoothing smoothing = new(isWanted: false, warnings)
        {
            CanKeepFourSamples = (_, _) => throw new InvalidOperationException("Nobody should ask."),
        };

        Assert.Equal(SdlGpuSampleCount.One, smoothing.ChooseSampleCount(device, SdlGpuTextureFormat.Rgba8));
        Assert.Empty(warnings.ToString());
    }

    [Fact]
    public void ThePictureCanChangeItsSize()
    {
        using ResizingRenderer resizing = new(device, SdlGpuSampleCount.Four);
        ScreenSize[] sizes = [new(Size, Size), new(80, 48), new(20, 24), new(Size, Size)];

        foreach (ScreenSize size in sizes)
        {
            frame.Begin(blend: 1f, size);
            frame.UseCamera(new Camera { ViewHeight = size.Height });
            DrawBox(Green, rotation: Slanted);
            DrawSprite(Red, Vector3.Zero, new Vector2(4f), layer: 1);
            frame.DrawOnScreen(new Sprite(white) { Position = Vector3.One, Size = new Vector2(2f), Tint = Blue });

            using ImageRenderer expected = new(device, size, new EdgeSmoothing(isWanted: true, warnings));
            Assert.Equal(expected.Draw(frame).Pixels.ToArray(), resizing.Draw(frame, size));
        }
    }

    [Fact]
    public void SmoothEdgesMakeNoGarbage()
    {
        DrawBox(Green, rotation: Slanted);
        DrawSprite(Red, Vector3.Zero, new Vector2(4f), layer: 1);

        for (int count = 0; count < 5; count++)
        {
            smooth.Draw(frame);
            rough.Draw(frame);
        }

        Assert.Equal(MeasureGarbage(rough), MeasureGarbage(smooth));
    }

    private static int CountOtherColors(Image picture, params Color[] plainColors)
    {
        int count = 0;

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                if (!plainColors.Contains(picture.GetPixel(x, y)))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private long MeasureGarbage(ImageRenderer renderer)
    {
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        renderer.Draw(frame);
        return GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
    }

    private void StartFrame()
    {
        frame.Begin(blend: 1f, new ScreenSize(Size, Size));
        frame.UseCamera(new Camera { ViewHeight = Size });
    }

    private void DrawSprite(Color color, Vector3 position, Vector2 size, int layer = 0)
    {
        frame.Draw(new Sprite(white) { Position = position, Size = size, Tint = color, Layer = layer });
    }

    private void DrawBox(Color color, int layer = 0, float z = 0f, float scale = 1f, Quaternion? rotation = null)
    {
        frame.Draw(new MeshInstance(box, white.Texture)
        {
            Position = new Vector3(0f, 0f, z),
            Rotation = rotation ?? Quaternion.Identity,
            Scale = new Vector3(scale),
            Tint = color,
            Layer = layer,
        });
    }
}
