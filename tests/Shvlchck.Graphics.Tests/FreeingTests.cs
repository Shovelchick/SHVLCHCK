using System.Numerics;
using Shvlchck.Core;
using static Shvlchck.Graphics.Tests.PictureAssert;

namespace Shvlchck.Graphics.Tests;

/// <summary>Frees textures and meshes before the game ends, with and without a graphics card.</summary>
[Collection(GraphicsCard.CollectionName)]
public sealed class FreeingTests : IDisposable
{
    private static readonly ScreenSize Size = new(8, 8);

    private readonly GraphicsCard graphicsCard;
    private readonly GraphicsDevice deviceWithoutCard = GraphicsDevice.CreateWithoutCard();

    public FreeingTests(GraphicsCard graphicsCard)
    {
        this.graphicsCard = graphicsCard;
    }

    public void Dispose()
    {
        ((IDisposable)deviceWithoutCard).Dispose();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AFreedTextureGivesAClearError(bool hasCard)
    {
        GraphicsDevice device = GetDevice(hasCard);
        Texture texture = device.CreateTexture(new Image(4, 2));
        Mesh mesh = device.CreateMesh(MeshData.CreateBox(Vector3.One));
        Sprite sprite = new(new SpriteSheet(texture, pixelsPerUnit: 1f));
        Frame frame = StartFrame(device);

        texture.Dispose();
        texture.Dispose();

        AssertSaysWhatToDo(Assert.Throws<ObjectDisposedException>(() => frame.Draw(sprite)), "This 4 by 2 texture");
        AssertSaysWhatToDo(Assert.Throws<ObjectDisposedException>(() => frame.DrawOnScreen(sprite)), "This 4 by 2 texture");
        AssertSaysWhatToDo(
            Assert.Throws<ObjectDisposedException>(() => frame.Draw(new MeshInstance(mesh, texture))), "This 4 by 2 texture");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AFreedMeshGivesAClearError(bool hasCard)
    {
        GraphicsDevice device = GetDevice(hasCard);
        Texture texture = device.CreateTexture(new Image(1, 1));
        Mesh mesh = device.CreateMesh(MeshData.CreateBox(Vector3.One));
        Frame frame = StartFrame(device);

        mesh.Dispose();
        mesh.Dispose();

        AssertSaysWhatToDo(
            Assert.Throws<ObjectDisposedException>(() => frame.Draw(new MeshInstance(mesh, texture))), "This mesh with 12 triangles");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FreeingSomethingThatIsAlreadyOnThePictureIsNoticed(bool hasCard)
    {
        GraphicsDevice device = GetDevice(hasCard);
        Texture used = device.CreateTexture(new Image(1, 1));
        Texture unused = device.CreateTexture(new Image(1, 1));
        Frame frame = StartFrame(device);
        frame.DrawOnScreen(new Sprite(new SpriteSheet(used, pixelsPerUnit: 1f)));

        unused.Dispose();
        frame.ThrowIfSomethingWasFreed();

        used.Dispose();
        ObjectDisposedException error = Assert.Throws<ObjectDisposedException>(frame.ThrowIfSomethingWasFreed);
        Assert.Contains("Free it in the game's Update method instead.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AMeshThatIsAlreadyOnThePictureIsNoticedToo()
    {
        Texture texture = deviceWithoutCard.CreateTexture(new Image(1, 1));
        Mesh mesh = deviceWithoutCard.CreateMesh(MeshData.CreateBox(Vector3.One));
        Frame frame = StartFrame(deviceWithoutCard);
        frame.Draw(new MeshInstance(mesh, texture));

        mesh.Dispose();

        Assert.Throws<ObjectDisposedException>(frame.ThrowIfSomethingWasFreed);
    }

    [Fact]
    public void ThingsCanBeFreedRightAfterTheirLastPicture()
    {
        GraphicsDevice device = graphicsCard.Device;
        using ImageRenderer renderer = new(device, Size);
        Frame frame = new(device);

        for (int count = 0; count < 20; count++)
        {
            using Texture texture = device.CreateTexture(TestImages.CreatePlain(2, 2, Color.White));
            using Mesh mesh = device.CreateMesh(MeshData.CreateBox(new Vector3(20f)));
            frame.Begin(blend: 1f, Size);
            frame.Draw(new MeshInstance(mesh, texture) { Tint = new Color(0f, 1f, 0f) });

            AssertPlain(new Color(0f, 1f, 0f), renderer.Draw(frame));
        }
    }

    /// <summary>The device here has SDL's checks, which end the program when something is released twice.</summary>
    [Fact]
    public void ARendererCanBeDisposedTwice()
    {
        GraphicsDevice device = graphicsCard.Device;
        Frame frame = StartFrame(device);
        frame.Clear(new Color(0f, 1f, 0f));
        ImageRenderer renderer = new(device, Size);
        renderer.Draw(frame);

        renderer.Dispose();
        renderer.Dispose();

        using ImageRenderer nextRenderer = new(device, Size);
        AssertPlain(new Color(0f, 1f, 0f), nextRenderer.Draw(frame));
    }

    [Fact]
    public void ARendererCanBeDisposedAgainAfterItsDevice()
    {
        _ = graphicsCard.Device;
        GraphicsDevice device = new(debugMode: true);
        ImageRenderer renderer = new(device, Size);
        renderer.Dispose();
        ((IDisposable)device).Dispose();

        renderer.Dispose();

        using ImageRenderer nextRenderer = new(graphicsCard.Device, Size);
        Assert.Equal(Size.Width, nextRenderer.Draw(StartFrame(graphicsCard.Device)).Width);
    }

    [Fact]
    public void FreeingAfterTheGameEndedDoesNothing()
    {
        _ = graphicsCard.Device;
        GraphicsDevice device = new(debugMode: true);
        Texture texture = device.CreateTexture(new Image(1, 1));
        Mesh mesh = device.CreateMesh(MeshData.CreateBox(Vector3.One));
        ((IDisposable)device).Dispose();

        texture.Dispose();
        mesh.Dispose();

        Assert.True(texture.IsFreed);
        Assert.True(mesh.IsFreed);
    }

    private static Frame StartFrame(GraphicsDevice device)
    {
        Frame frame = new(device);
        frame.Begin(blend: 1f, Size);
        return frame;
    }

    private static void AssertSaysWhatToDo(ObjectDisposedException error, string expectedStart)
    {
        Assert.StartsWith(expectedStart + " no longer exists.", error.Message, StringComparison.Ordinal);
        Assert.Contains("only when nothing draws it anymore", error.Message, StringComparison.Ordinal);
    }

    private GraphicsDevice GetDevice(bool hasCard)
    {
        return hasCard ? graphicsCard.Device : deviceWithoutCard;
    }
}
