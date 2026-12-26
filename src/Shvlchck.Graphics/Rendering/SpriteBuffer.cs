using System.Runtime.InteropServices;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Holds the sprites of the current frame on the graphics card, and grows when it is too small.</summary>
internal sealed unsafe class SpriteBuffer(GraphicsDevice device) : IDisposable
{
    private const int SmallestCapacity = 1024;

    private int capacity;
    private SdlGpuTransferBuffer* transferBuffer;

    /// <summary>The sprites in drawing order, or null before the first upload.</summary>
    public SdlGpuBuffer* Handle { get; private set; }

    /// <summary>Adds the command that copies the sprites to the graphics card. Do this before drawing starts.</summary>
    /// <param name="commandBuffer">The commands of the current frame.</param>
    /// <param name="list">What has the sprites.</param>
    /// <param name="order">The place of each sprite in <paramref name="list"/>, in the order in which to draw them.</param>
    /// <param name="grid">What puts sprites on whole pixels, or null to leave them where they are.</param>
    public void Upload(SdlGpuCommandBuffer* commandBuffer, DrawList list, ReadOnlySpan<int> order, PixelArtGrid? grid)
    {
        if (order.IsEmpty)
        {
            return;
        }

        EnsureCapacity(order.Length);
        int length = order.Length * sizeof(SpriteInstance);

        // Cycling gives other memory while the graphics card is still busy with the sprites of an earlier frame.
        Span<SpriteInstance> memory =
            MemoryMarshal.Cast<byte, SpriteInstance>(GpuUpload.Map(device, transferBuffer, length, cycle: true));

        if (grid is PixelArtGrid pixelArtGrid)
        {
            CopyToGrid(list, order, pixelArtGrid, memory);
        }
        else
        {
            Copy(list, order, memory);
        }

        SdlGpu.UnmapTransferBuffer(device.Handle, transferBuffer);
        GpuUpload.AddToBuffer(commandBuffer, transferBuffer, Handle, length, cycle: true);
    }

    public void Dispose()
    {
        SdlGpu.ReleaseBuffer(device.Handle, Handle);
        SdlGpu.ReleaseTransferBuffer(device.Handle, transferBuffer);
        Handle = null;
        transferBuffer = null;
        capacity = 0;
    }

    private static void Copy(DrawList list, ReadOnlySpan<int> order, Span<SpriteInstance> memory)
    {
        ReadOnlySpan<SpriteInstance> sprites = list.Sprites;

        for (int index = 0; index < order.Length; index++)
        {
            memory[index] = sprites[order[index]];
        }
    }

    private static void CopyToGrid(
        DrawList list, ReadOnlySpan<int> order, in PixelArtGrid grid, Span<SpriteInstance> memory)
    {
        ReadOnlySpan<SpriteInstance> sprites = list.Sprites;
        ReadOnlySpan<Texture> textures = list.SpriteTextures;

        for (int index = 0; index < order.Length; index++)
        {
            int place = order[index];
            memory[index] = grid.Place(sprites[place], textures[place]);
        }
    }

    private void EnsureCapacity(int spriteCount)
    {
        if (spriteCount <= capacity)
        {
            return;
        }

        int newCapacity = Math.Max(spriteCount, Math.Max(SmallestCapacity, capacity * 2));
        int length = checked(newCapacity * sizeof(SpriteInstance));

        Dispose();
        Handle = device.CreateBuffer(SdlGpuBufferUsages.Vertex, length);
        transferBuffer = device.CreateTransferBuffer(SdlGpuTransferBufferUsage.Upload, length);
        capacity = newCapacity;
    }
}
