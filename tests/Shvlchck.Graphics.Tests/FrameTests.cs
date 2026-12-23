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
        frame.Draw(FakeGraphics.CreateMesh());

        frame.Begin(blend: 0.5f, Screen);

        Assert.Equal(Color.Black, frame.BackgroundColor);
        Assert.Empty(frame.DrawList.Items.ToArray());
        Assert.Empty(frame.DrawList.Sprites.ToArray());
        Assert.Empty(frame.DrawList.SpriteTextures.ToArray());
        Assert.Empty(frame.DrawList.Meshes.ToArray());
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
        Assert.Throws<InvalidOperationException>(() => frame.Draw(FakeGraphics.CreateMesh()));
        Assert.Empty(frame.DrawList.Items.ToArray());
    }
}
