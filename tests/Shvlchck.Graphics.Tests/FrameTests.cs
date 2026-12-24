using System.Numerics;
using System.Runtime.CompilerServices;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

public sealed class FrameTests
{
    private static readonly ScreenSize Screen = new(1280, 720);

    [Fact]
    public void ClearSetsTheBackground()
    {
        Frame frame = new(device: null);
        frame.Begin(blend: 0.25f, Screen);

        frame.Clear(Color.White);

        Assert.Equal(Color.White, frame.BackgroundColor);
        Assert.Equal(0.25f, frame.Blend);
        Assert.Equal(Screen, frame.ScreenSize);
    }

    [Fact]
    public void EachFrameStartsBlackAndEmpty()
    {
        Frame frame = FakeGraphics.CreateFrame();
        frame.Clear(Color.White);
        frame.Draw(new Sprite(FakeGraphics.CreateSheet()));
        frame.DrawOnScreen(new Sprite(FakeGraphics.CreateSheet()));
        frame.Draw(FakeGraphics.CreateMesh());

        frame.Begin(blend: 0.5f, Screen);

        Assert.Equal(Color.Black, frame.BackgroundColor);
        Assert.Empty(frame.DrawList.Items.ToArray());
        Assert.Empty(frame.DrawList.Sprites.ToArray());
        Assert.Empty(frame.DrawList.SpriteTextures.ToArray());
        Assert.Empty(frame.DrawList.Meshes.ToArray());
        Assert.Empty(frame.ScreenDrawList.Items.ToArray());
    }

    [Fact]
    public void EachFrameStartsWithTheUsualCamera()
    {
        Frame frame = FakeGraphics.CreateFrame();
        Matrix4x4 usual = frame.CameraPose.GetWorldToClip(Screen.AspectRatio);

        frame.UseCamera(new Camera { ViewHeight = 3f });
        Assert.NotEqual(usual, frame.CameraPose.GetWorldToClip(Screen.AspectRatio));

        frame.Begin(blend: 0f, Screen);
        Assert.Equal(usual, frame.CameraPose.GetWorldToClip(Screen.AspectRatio));
    }

    [Fact]
    public void ChangingTheCameraAfterwardsHasNoEffect()
    {
        Frame frame = FakeGraphics.CreateFrame();
        Camera camera = new() { ViewHeight = 3f };
        frame.UseCamera(camera);
        Matrix4x4 expected = frame.CameraPose.GetWorldToClip(Screen.AspectRatio);

        camera.ViewHeight = 30f;

        Assert.Equal(expected, frame.CameraPose.GetWorldToClip(Screen.AspectRatio));
    }

    [Fact]
    public void AFrameShowsTheMinimumWidthOfItsCamera()
    {
        Frame frame = FakeGraphics.CreateFrame();
        ScreenSize narrow = new(200, 400);
        frame.Begin(blend: 0f, narrow);

        frame.UseCamera(new Camera { ViewHeight = 3f, MinimumViewWidth = 8f });

        Vector4 rightEdge = Vector4.Transform(new Vector3(4f, 0f, 0f), frame.CameraPose.GetWorldToClip(narrow.AspectRatio));
        Assert.Equal(1f, rightEdge.X / rightEdge.W, tolerance: 0.0001f);
    }

    [Fact]
    public void ASpriteOnTheScreenIsMeasuredInPixels()
    {
        Frame frame = FakeGraphics.CreateFrame();
        Sprite sprite = new(FakeGraphics.CreateSheet(64, 32)) { Position = new Vector3(10f, 20f, 0f) };

        frame.DrawOnScreen(sprite);
        frame.DrawOnScreen(sprite with { Size = new Vector2(5f, 6f) });

        Assert.Equal(new Vector2(64f, 32f), frame.ScreenDrawList.Sprites[0].Size);
        Assert.Equal(new Vector2(5f, 6f), frame.ScreenDrawList.Sprites[1].Size);
        Assert.Empty(frame.DrawList.Items.ToArray());
    }

    [Fact]
    public void ThePlacesOnTheScreenDoNotDependOnTheCamera()
    {
        Frame frame = FakeGraphics.CreateFrame();
        frame.UseCamera(new Camera { ViewHeight = 3f, Target = new Vector3(50f, 60f, 70f) });
        Matrix4x4 screenToClip = frame.ScreenPose.GetWorldToClip(Screen.AspectRatio);

        Vector4 topLeft = Vector4.Transform(new Vector4(0f, 0f, 0f, 1f), screenToClip);
        Vector4 bottomRight = Vector4.Transform(new Vector4(1280f, -720f, 0f, 1f), screenToClip);

        Assert.Equal(-1f, topLeft.X, tolerance: 0.0001f);
        Assert.Equal(1f, topLeft.Y, tolerance: 0.0001f);
        Assert.Equal(1f, bottomRight.X, tolerance: 0.0001f);
        Assert.Equal(-1f, bottomRight.Y, tolerance: 0.0001f);
    }

    [Fact]
    public void AMeshWithoutItsPartsIsRejected()
    {
        Frame frame = FakeGraphics.CreateFrame();

        Assert.Throws<ArgumentException>(() => frame.Draw(default(MeshInstance)));
        Assert.Throws<ArgumentException>(() => frame.Draw(FakeGraphics.CreateMesh() with { Texture = null! }));
    }

    [Fact]
    public void AMeshNeedsAPossiblePlace()
    {
        Frame frame = FakeGraphics.CreateFrame();
        MeshInstance mesh = FakeGraphics.CreateMesh();

        Assert.Throws<ArgumentException>(() => frame.Draw(mesh with { Position = new Vector3(float.NaN) }));
        Assert.Throws<ArgumentException>(() => frame.Draw(mesh with { Scale = new Vector3(1f, -1f, 1f) }));
        Assert.Throws<ArgumentException>(() => frame.Draw(mesh with { Rotation = default }));
    }

    [Fact]
    public void ThingsFromAnotherGraphicsDeviceAreRejected()
    {
        // The device is only compared and never used, so the test does not need a graphics card.
        GraphicsDevice otherDevice = (GraphicsDevice)RuntimeHelpers.GetUninitializedObject(typeof(GraphicsDevice));
        Frame frame = new(otherDevice);
        frame.Begin(blend: 1f, Screen);

        Assert.Throws<InvalidOperationException>(() => frame.Draw(new Sprite(FakeGraphics.CreateSheet())));
        Assert.Throws<InvalidOperationException>(
            () => frame.DrawOnScreen(new Sprite(FakeGraphics.CreateSheet())));
        Assert.Throws<InvalidOperationException>(() => frame.Draw(FakeGraphics.CreateMesh()));
        Assert.Empty(frame.DrawList.Items.ToArray());
    }
}
