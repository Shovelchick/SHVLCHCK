using System.Numerics;
using Shvlchck.Core;
using static Shvlchck.Graphics.Tests.PictureAssert;

namespace Shvlchck.Graphics.Tests;

/// <summary>Draws lit meshes and their shadows with the real graphics card, and looks at single pixels.</summary>
/// <remarks>
/// The camera looks at a wall, whose surface is at Z 0. Small boxes float 8 units in front of it. The light comes from the left, so
/// their shadows are 8 units to the right of them.
/// </remarks>
[Collection(GraphicsCard.CollectionName)]
public sealed class LightDrawingTests : IDisposable
{
    /// <summary>The picture is as many units wide as it has pixels.</summary>
    private const int Size = 32;
    private const int Middle = Size / 2;

    /// <summary>White that gets a light of 0.25 from everywhere.</summary>
    private static readonly Color WhiteInShadow = CreateGray(0.25f);

    private static readonly Color Red = new(1f, 0f, 0f);

    private readonly GraphicsDevice device;
    private readonly ImageRenderer renderer;
    private readonly Frame frame;
    private readonly Texture white;
    private readonly Mesh wall;
    private readonly Mesh box;

    private readonly Camera camera = new() { ViewHeight = Size };

    private readonly Light light = new()
    {
        Direction = new Vector3(1f, 0f, -1f),
        Strength = 1f,
        AmbientStrength = 0.25f,
        ShadowDistance = 40f,
    };

    public LightDrawingTests(GraphicsCard graphicsCard)
    {
        device = graphicsCard.Device;
        renderer = new ImageRenderer(device, new ScreenSize(Size, Size));
        frame = new Frame(device);
        white = device.CreateTexture(TestImages.CreatePlain(1, 1, Color.White));
        wall = device.CreateMesh(MeshData.CreateBox(new Vector3(60f, 60f, 2f)));
        box = device.CreateMesh(MeshData.CreateBox(new Vector3(4f)));
        StartFrame();
    }

    public void Dispose()
    {
        box.Dispose();
        wall.Dispose();
        white.Dispose();
        renderer.Dispose();
    }

    [Fact]
    public void ASurfaceWithAFullLightHasExactlyItsOwnColor()
    {
        Color color = new(0.2f, 0.5f, 0.8f);
        DrawWall(color);
        frame.UseLight(new Light { Direction = -Vector3.UnitZ, Strength = 1f, AmbientStrength = 0f });

        AssertPlain(color, renderer.Draw(frame));
    }

    [Fact]
    public void TheStrongestLightEndsAtWhite()
    {
        DrawWall(new Color(0.2f, 0.5f, 1f));
        frame.UseLight(new Light { Direction = -Vector3.UnitZ, Strength = 1000f, AmbientStrength = 1000f });

        AssertPlain(Color.White, renderer.Draw(frame));
    }

    [Fact]
    public void ASurfaceThatIsTurnedAwayGetsLessLight()
    {
        // At 60 degrees, half of the light arrives.
        DrawWall(Color.White);
        frame.UseLight(new Light { Direction = new Vector3(MathF.Sqrt(3f), 0f, -1f), Strength = 1f, AmbientStrength = 0f });

        AssertPlain(CreateGray(0.5f), renderer.Draw(frame));
    }

    [Fact]
    public void TheLightFromEverywhereReachesTheSidesThatFaceAway()
    {
        DrawWall(Color.White);
        frame.UseLight(new Light { Direction = Vector3.UnitZ, AmbientStrength = 0.1f, AmbientColor = Red });

        AssertPlain(CreateGray(0.1f) with { Green = 0f, Blue = 0f }, renderer.Draw(frame));
    }

    [Fact]
    public void ALightHasAColor()
    {
        DrawWall(Color.White);
        frame.UseLight(
            new Light { Direction = -Vector3.UnitZ, Strength = 1f, AmbientStrength = 0f, Color = new Color(1f, 0.5f, 0f) });

        AssertPlain(new Color(1f, 0.5f, 0f), renderer.Draw(frame));
    }

    [Fact]
    public void ALightChangesNoSpritesAndNothingOnTheScreen()
    {
        SpriteSheet sheet = new(white, pixelsPerUnit: 1f);
        frame.UseLight(new Light { Strength = 0f, AmbientStrength = 0f });
        frame.Draw(new Sprite(sheet) { Size = new Vector2(Size), Tint = Red });
        frame.DrawOnScreen(new Sprite(sheet) { Size = new Vector2(8f), Tint = new Color(0f, 1f, 0f) });

        Image picture = renderer.Draw(frame);

        AssertColor(Red, picture, 20, 20);
        AssertColor(new Color(0f, 1f, 0f), picture, 0, 0);
    }

    [Fact]
    public void AMeshThatIsNotLitHasItsOwnColorAndThrowsAndShowsNoShadow()
    {
        Color color = new(0.3f, 0.6f, 0.9f);
        DrawWall(Color.White);
        DrawBox(color, isLit: false);
        frame.UseLight(light);
        Image unlitBox = renderer.Draw(frame);

        StartFrame();
        DrawWall(color, isLit: false);
        DrawBox(Color.White);
        frame.UseLight(light);
        Image unlitWall = renderer.Draw(frame);

        AssertColor(color, unlitBox, Middle, Middle);
        AssertColor(CreateWallColor(), unlitBox, Middle + 8, Middle);
        AssertColor(color, unlitWall, Middle + 8, Middle);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    public void AMeshThrowsAShadowOnOthersWhateverTheirLayers(int wallLayer, int boxLayer)
    {
        DrawWall(Color.White, layer: wallLayer);
        DrawBox(Color.White, layer: boxLayer);
        frame.UseLight(light);

        Image picture = renderer.Draw(frame);

        // The shadow is as large as the box. Its edges are soft, but not as wide as one pixel of this picture.
        AssertColor(WhiteInShadow, picture, Middle + 7, Middle);
        AssertColor(WhiteInShadow, picture, Middle + 10, Middle - 1);
        AssertColor(CreateWallColor(), picture, Middle + 14, Middle);
        AssertColor(CreateWallColor(), picture, Middle + 8, Middle + 4);
        AssertColor(CreateWallColor(), picture, Middle - 8, Middle);
    }

    [Fact]
    public void ASurfaceIsNotInItsOwnShadow()
    {
        // The light only just touches the wall, which is where a shadow map is least exact.
        DrawWall(Color.White);
        frame.UseLight(new Light { Direction = new Vector3(1f, 0.3f, -0.1f), Strength = 1f, AmbientStrength = 0f });

        float expected = 0.1f / new Vector3(1f, 0.3f, -0.1f).Length();
        AssertPlain(CreateGray(expected), renderer.Draw(frame));
    }

    [Fact]
    public void ALightCanLeaveOutTheShadows()
    {
        DrawWall(Color.White);
        DrawBox(Color.White);
        light.HasShadows = false;
        frame.UseLight(light);

        AssertColor(CreateWallColor(), renderer.Draw(frame), Middle + 8, Middle);
    }

    [Fact]
    public void ShadowsEndAtTheirDistance()
    {
        DrawWall(Color.White);
        DrawBox(Color.White);
        light.ShadowDistance = 7f;
        frame.UseLight(light);

        AssertColor(CreateWallColor(), renderer.Draw(frame), Middle + 9, Middle);
    }

    [Fact]
    public void SomethingCloserToTheLightThanTheShadowsReachStillThrowsOne()
    {
        // The box is 57 units from the middle of the picture, and shadows reach 40.
        DrawWall(Color.White);
        DrawBox(Color.White, new Vector3(-40f, 0f, 40f));
        frame.UseLight(light);

        AssertColor(WhiteInShadow, renderer.Draw(frame), Middle, Middle);
    }

    [Fact]
    public void ASeeThroughMeshShowsShadowsButThrowsNone()
    {
        DrawWall(Color.White with { Alpha = 0.5f });
        DrawBox(Color.White);
        frame.UseLight(light);
        Image seeThroughWall = renderer.Draw(frame);

        StartFrame();
        DrawWall(Color.White);
        DrawBox(Color.White with { Alpha = 0.5f });
        frame.UseLight(light);
        Image seeThroughBox = renderer.Draw(frame);

        // The background is black, so half of the wall's color is left.
        float half = WhiteInShadow.Red / 2f;
        AssertColor(new Color(half, half, half), seeThroughWall, Middle + 8, Middle);
        AssertColor(CreateWallColor(), seeThroughBox, Middle + 8, Middle);
    }

    [Fact]
    public void ShadowsStandStillWhileTheCameraMoves()
    {
        // At this distance, moving by one unit moves the shadow map by 20.48 of its pixels.
        light.ShadowDistance = 50f;
        Image before = DrawFrom(targetX: 0f);

        for (int moved = 1; moved <= 5; moved++)
        {
            Image after = DrawFrom(moved);

            for (int x = 0; x < Size - moved; x++)
            {
                Assert.Equal(before.GetPixel(x + moved, Middle - 1), after.GetPixel(x, Middle - 1));
            }
        }
    }

    [Theory]
    [InlineData(SpriteFacing.Front, false)]
    [InlineData(SpriteFacing.Camera, false)]
    [InlineData(SpriteFacing.Upright, true)]
    public void OnlyAnUprightSpriteThrowsAShadow(SpriteFacing facing, bool hasShadow)
    {
        DrawWall(Color.White);
        frame.Draw(new Sprite(new SpriteSheet(white, pixelsPerUnit: 1f))
        {
            Position = new Vector3(0f, 0f, 8f),
            Size = new Vector2(4f),
            Facing = facing,
        });
        frame.UseLight(light);

        AssertColor(hasShadow ? WhiteInShadow : CreateWallColor(), renderer.Draw(frame), Middle + 8, Middle);
    }

    [Fact]
    public void TheSeeThroughPartsOfASpriteThrowNoShadow()
    {
        // Only the lower half of the picture is solid.
        Image halfSolid = new(1, 2);
        halfSolid.SetPixel(0, 1, Color.White);
        using Texture texture = device.CreateTexture(halfSolid, TextureFilter.Pixelated);
        DrawWall(Color.White);
        frame.Draw(new Sprite(new SpriteSheet(texture, pixelsPerUnit: 1f))
        {
            Position = new Vector3(0f, 0f, 8f),
            Size = new Vector2(4f, 8f),
            Facing = SpriteFacing.Upright,
        });
        frame.UseLight(light);

        Image picture = renderer.Draw(frame);

        AssertColor(WhiteInShadow, picture, Middle + 8, Middle + 2);
        AssertColor(CreateWallColor(), picture, Middle + 8, Middle - 3);
    }

    [Fact]
    public void AFrameWithoutALightLooksTheSameAfterOneWithALight()
    {
        DrawWall(Red);
        frame.UseLight(light);
        renderer.Draw(frame);

        StartFrame();
        DrawWall(Red);

        AssertPlain(Red, renderer.Draw(frame));
    }

    [Fact]
    public void ALitFrameMakesNoGarbage()
    {
        SpriteSheet sheet = new(white, pixelsPerUnit: 1f);

        for (int count = 0; count < 5; count++)
        {
            DrawBusyFrame(sheet);
        }

        // Reading the picture back makes an image, which is garbage that only screenshots have.
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        Image picture = DrawBusyFrame(sheet);
        long allocatedByOneFrame = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        Image emptyPicture = new(Size, Size);
        long allocatedByOneImage = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        Assert.Equal(emptyPicture.Pixels.Length, picture.Pixels.Length);
        Assert.InRange(allocatedByOneFrame, 0, allocatedByOneImage);
    }

    /// <summary>Gives the color of white with this much light, on the scale of image files.</summary>
    private static Color CreateGray(float light)
    {
        float value = (1.055f * MathF.Pow(light, 1f / 2.4f)) - 0.055f;
        return new Color(value, value, value);
    }

    /// <summary>The light arrives at 45 degrees, and the light from everywhere is added.</summary>
    private static Color CreateWallColor()
    {
        return CreateGray(MathF.Sqrt(0.5f) + 0.25f);
    }

    private void StartFrame()
    {
        frame.Begin(blend: 1f, new ScreenSize(Size, Size));
        frame.UseCamera(camera);
    }

    private void DrawWall(Color color, int layer = 0, bool isLit = true)
    {
        frame.Draw(new MeshInstance(wall, white)
        {
            Position = new Vector3(0f, 0f, -1f),
            Tint = color,
            Layer = layer,
            IsLit = isLit,
        });
    }

    /// <summary>Draws a box that is 4 units wide.</summary>
    private void DrawBox(Color color, Vector3? position = null, int layer = 0, bool isLit = true)
    {
        frame.Draw(new MeshInstance(box, white)
        {
            Position = position ?? new Vector3(0f, 0f, 8f),
            Tint = color,
            Layer = layer,
            IsLit = isLit,
        });
    }

    private Image DrawFrom(float targetX)
    {
        frame.Begin(blend: 1f, new ScreenSize(Size, Size));
        frame.UseCamera(new Camera { ViewHeight = Size, Target = new Vector3(targetX, 0f, 0f) });
        DrawWall(Color.White);
        DrawBox(Color.White, new Vector3(0.3f, 0.2f, 8.1f));
        frame.UseLight(light);
        return renderer.Draw(frame);
    }

    private Image DrawBusyFrame(SpriteSheet sheet)
    {
        StartFrame();
        frame.UseLight(light);

        for (int count = 0; count < 200; count++)
        {
            DrawBox(Color.White, new Vector3(count % 7, count % 5, count % 3), layer: count % 2);
            frame.Draw(new Sprite(sheet) { Facing = (SpriteFacing)(count % 3), Layer = count % 2 });
        }

        return renderer.Draw(frame);
    }
}
