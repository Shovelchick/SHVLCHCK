using Shvlchck.Core;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>A texture that only the graphics card draws on, and that is always as large as the picture.</summary>
/// <param name="device">The device to draw with.</param>
/// <param name="format">The kind of pixels.</param>
/// <param name="usage">Whether it keeps colors or depths.</param>
/// <param name="sampleCount">How many samples it keeps for each pixel.</param>
internal sealed unsafe class ResizableTexture(
    GraphicsDevice device, SdlGpuTextureFormat format, SdlGpuTextureUsages usage, SdlGpuSampleCount sampleCount)
    : IDisposable
{
    private ScreenSize size;

    /// <summary>The texture, or null before the first use.</summary>
    public SdlGpuTexture* Handle { get; private set; }

    /// <summary>Makes the texture as large as the picture, which changes when the player resizes the window.</summary>
    public void Resize(ScreenSize newSize)
    {
        if (Handle != null && newSize == size)
        {
            return;
        }

        Dispose();

        SdlGpuTextureCreateInfo createInfo = new()
        {
            Format = format,
            Usage = usage,
            Width = (uint)newSize.Width,
            Height = (uint)newSize.Height,
            LayerCountOrDepth = 1,
            LevelCount = 1,
            SampleCount = sampleCount,
        };

        Handle = SdlGpu.CreateTexture(device.Handle, in createInfo);
        SdlGpuError.ThrowIfNull(Handle, $"Could not make a {newSize.Width} by {newSize.Height} texture to draw on.");
        size = newSize;
    }

    public void Dispose()
    {
        SdlGpu.ReleaseTexture(device.Handle, Handle);
        Handle = null;
    }
}
