using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

/// <summary>A game must be able to load and draw on a computer without a graphics card, also when nobody sees the picture.</summary>
public sealed class DeviceWithoutCardTests
{
    [Fact]
    public void EverythingCanBeMadeAndPutOnAFrame()
    {
        using GraphicsDevice device = GraphicsDevice.CreateWithoutCard();
        Texture texture = device.CreateTexture(new Image(4, 2));
        Mesh mesh = device.CreateMesh(MeshData.CreateBox(Vector3.One));
        Frame frame = new(device);

        frame.Begin(blend: 1f, new ScreenSize(320, 200));
        frame.Clear(Color.Black);
        frame.Draw(new Sprite(new SpriteSheet(texture, pixelsPerUnit: 1f)));
        frame.Draw(new MeshInstance(mesh, texture));

        Assert.Equal((4, 2), (texture.Width, texture.Height));
    }

    [Fact]
    public void NothingCanBeMadeAfterTheEnd()
    {
        GraphicsDevice device = GraphicsDevice.CreateWithoutCard();
        ((IDisposable)device).Dispose();

        Assert.Throws<ObjectDisposedException>(() => device.CreateTexture(new Image(1, 1)));
        Assert.Throws<ObjectDisposedException>(() => device.CreateMesh(MeshData.CreateBox(Vector3.One)));
    }
}
