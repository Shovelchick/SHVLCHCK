using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;
using static Shvlchck.Graphics.Tests.PictureAssert;

namespace Shvlchck.Graphics.Tests;

/// <summary>Draws sprites that face the camera, and checks how they are put in order.</summary>
[Collection(GraphicsCard.CollectionName)]
public sealed class SpriteFacingTests
{
    /// <summary>The picture is as many units wide as it has pixels.</summary>
    private const int Size = 32;

    private static readonly Color Red = new(1f, 0f, 0f);
    private static readonly Color Blue = new(0f, 0f, 1f);

    private readonly GraphicsCard graphicsCard;

    public SpriteFacingTests(GraphicsCard graphicsCard)
    {
        this.graphicsCard = graphicsCard;
    }

    [Theory]
    [InlineData(SpriteFacing.Front, 0f, 16, 16)]
    [InlineData(SpriteFacing.Camera, 0f, 16, 16)]
    [InlineData(SpriteFacing.Upright, 0f, 16, 16)]
    [InlineData(SpriteFacing.Front, 90f, 0, 0)]
    [InlineData(SpriteFacing.Camera, 90f, 16, 16)]
    [InlineData(SpriteFacing.Upright, 90f, 16, 16)]
    [InlineData(SpriteFacing.Camera, 180f, 16, 16)]
    [InlineData(SpriteFacing.Upright, 180f, 16, 16)]
    public void ATurnedCameraStillSeesTheWholeSprite(SpriteFacing facing, float degrees, int expectedWidth, int expectedHeight)
    {
        Quaternion rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, float.DegreesToRadians(degrees));

        Assert.Equal((expectedWidth, expectedHeight), MeasureSprite(facing, rotation));
    }

    [Theory]
    [InlineData(SpriteFacing.Front, 8)]
    [InlineData(SpriteFacing.Camera, 16)]
    [InlineData(SpriteFacing.Upright, 8)]
    public void FromAboveAnUprightSpriteStaysUprightAndLooksLower(SpriteFacing facing, int expectedHeight)
    {
        // Looking down by 60 degrees halves the height of something upright.
        Quaternion rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitX, float.DegreesToRadians(-60f));

        Assert.Equal((16, expectedHeight), MeasureSprite(facing, rotation));
    }

    [Theory]
    [InlineData(SpriteFacing.Camera)]
    [InlineData(SpriteFacing.Upright)]
    public void ThePictureIsNeverMirrored(SpriteFacing facing)
    {
        GraphicsDevice device = graphicsCard.Device;
        Image image = new(2, 1);
        image.SetPixel(0, 0, Red);
        image.SetPixel(1, 0, Blue);
        using Texture texture = device.CreateTexture(image, TextureFilter.Pixelated);

        for (int turn = 0; turn < 8; turn++)
        {
            Quaternion rotation = Quaternion.CreateFromYawPitchRoll(turn * MathF.PI / 4f, -0.5f, 0f);
            Image picture = Draw(device, rotation, new Sprite(new SpriteSheet(texture, pixelsPerUnit: 1f))
            {
                Size = new Vector2(16f),
                Facing = facing,
            });

            AssertColor(Red, picture, 12, 16);
            AssertColor(Blue, picture, 20, 16);
        }
    }

    [Theory]
    [InlineData(SpriteFacing.Front)]
    [InlineData(SpriteFacing.Camera)]
    [InlineData(SpriteFacing.Upright)]
    public void OnTheScreenTheFacingMakesNoDifference(SpriteFacing facing)
    {
        GraphicsDevice device = graphicsCard.Device;
        using Texture texture = device.CreateTexture(TestImages.CreatePlain(1, 1, Red));
        using ImageRenderer renderer = new(device, new ScreenSize(Size, Size));
        Frame frame = new(device);
        frame.Begin(blend: 1f, new ScreenSize(Size, Size));
        frame.UseCamera(new Camera { Rotation = Quaternion.CreateFromYawPitchRoll(1f, 1f, 1f) });
        frame.DrawOnScreen(new Sprite(new SpriteSheet(texture, pixelsPerUnit: 1f))
        {
            Position = new Vector3(4f, 4f, 0f),
            Size = new Vector2(8f),
            Facing = facing,
        });

        Assert.Equal((8, 8), Measure(renderer.Draw(frame)));
    }

    [Fact]
    public void AnUnknownFacingIsRejected()
    {
        Sprite sprite = new(FakeGraphics.CreateSheet()) { Facing = (SpriteFacing)3 };

        Assert.Throws<ArgumentException>(() => FakeGraphics.CreateFrame().Draw(sprite));
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void UprightSpritesAreOrderedByTheirDistanceAlongTheGround(CameraView view)
    {
        // The camera looks down and along the negative X direction. Height must not count, or a high sprite would seem near.
        CameraPose pose = new(
            new Camera { View = view, Rotation = Quaternion.CreateFromYawPitchRoll(MathF.PI / 2f, -0.8f, 0f) }, aspectRatio: 1f);

        float far = pose.GetSpriteDistance(new Vector3(-2f, 3f, 5f), SpriteFacing.Upright);
        float near = pose.GetSpriteDistance(new Vector3(2f, -3f, -5f), SpriteFacing.Upright);
        float asFarButLower = pose.GetSpriteDistance(new Vector3(-2f, -4f, 1f), SpriteFacing.Upright);

        Assert.True(far > near);
        Assert.Equal(far, asFarButLower, tolerance: 0.0001f);
    }

    [Theory]
    [InlineData(SpriteFacing.Front)]
    [InlineData(SpriteFacing.Camera)]
    [InlineData(SpriteFacing.Upright)]
    public void EveryFacingMeasuresAlongTheMiddleOfTheView(SpriteFacing facing)
    {
        // Points in the middle of the picture are on every plane through them, so all facings agree there.
        CameraPose pose = new(
            new Camera { View = CameraView.Perspective, Rotation = Quaternion.CreateFromYawPitchRoll(0.4f, -0.6f, 0f) },
            aspectRatio: 1f);
        Vector3 position = pose.Forward * 3f;

        Assert.Equal(pose.GetDistance(position), pose.GetSpriteDistance(position, facing), tolerance: 0.001f);
    }

    [Fact]
    public void FromStraightAboveAnUprightSpriteUsesItsCenter()
    {
        CameraPose pose = new(
            new Camera { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitX, -MathF.PI / 2f) }, aspectRatio: 1f);

        Assert.True(
            pose.GetSpriteDistance(new Vector3(0f, -5f, 0f), SpriteFacing.Upright)
                > pose.GetSpriteDistance(new Vector3(0f, 5f, 0f), SpriteFacing.Upright));
        Assert.Equal(Vector3.UnitX, UprightAxis.FindRight(-Vector3.UnitY));
    }

    [Fact]
    public void ABatchKnowsWhetherItHasUprightSprites()
    {
        Frame frame = FakeGraphics.CreateFrame();
        SpriteSheet sheet = FakeGraphics.CreateSheet();
        SpriteSheet otherSheet = FakeGraphics.CreateSheet();
        frame.Draw(new Sprite(sheet));
        frame.Draw(new Sprite(sheet) { Facing = SpriteFacing.Upright });
        frame.Draw(new Sprite(sheet));
        frame.Draw(new Sprite(otherSheet) { Facing = SpriteFacing.Camera });

        DrawPlan plan = new();
        plan.Build(frame.DrawList, frame.CameraPose);

        Assert.Equal([true, false], plan.Batches.ToArray().Select(batch => batch.HasUprightSprites));
        Assert.Equal(3, plan.Batches[0].Count);
    }

    /// <summary>Draws a sprite of 16 by 16 units and gives its width and height on the picture.</summary>
    private (int Width, int Height) MeasureSprite(SpriteFacing facing, Quaternion cameraRotation)
    {
        GraphicsDevice device = graphicsCard.Device;
        using Texture texture = device.CreateTexture(TestImages.CreatePlain(1, 1, Red));
        return Measure(Draw(device, cameraRotation, new Sprite(new SpriteSheet(texture, pixelsPerUnit: 1f))
        {
            Size = new Vector2(16f),
            Facing = facing,
        }));
    }

    private static Image Draw(GraphicsDevice device, Quaternion cameraRotation, in Sprite sprite)
    {
        using ImageRenderer renderer = new(device, new ScreenSize(Size, Size));
        Frame frame = new(device);
        frame.Begin(blend: 1f, new ScreenSize(Size, Size));
        frame.UseCamera(new Camera { ViewHeight = Size, Rotation = cameraRotation });
        frame.Draw(sprite);
        return renderer.Draw(frame);
    }

    /// <summary>Gives how many columns and rows of the picture are not black.</summary>
    private static (int Width, int Height) Measure(Image picture)
    {
        HashSet<int> columns = [];
        HashSet<int> rows = [];

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                if (picture.GetPixel(x, y).Red > 0.5f)
                {
                    columns.Add(x);
                    rows.Add(y);
                }
            }
        }

        return (columns.Count, rows.Count);
    }
}
