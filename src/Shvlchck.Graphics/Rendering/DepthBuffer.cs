using Shvlchck.Core;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Remembers for each pixel how near the solid things there are, so that they hide what is behind them.</summary>
internal sealed unsafe class DepthBuffer(GraphicsDevice device) : IDisposable
{
    private ScreenSize size;

    /// <summary>The depth texture, or null before the first use.</summary>
    public SdlGpuTexture* Handle { get; private set; }

    /// <summary>Makes the buffer as large as the picture, which changes when the player resizes the window.</summary>
    public void Resize(ScreenSize newSize)
    {
        if (Handle != null && newSize == size)
        {
            return;
        }

        Dispose();

        SdlGpuTextureCreateInfo createInfo = new()
        {
            Format = SdlGpuTextureFormat.DepthFloat32,
            Usage = SdlGpuTextureUsages.DepthStencilTarget,
            Width = (uint)newSize.Width,
            Height = (uint)newSize.Height,
            LayerCountOrDepth = 1,
            LevelCount = 1,
        };

        Handle = SdlGpu.CreateTexture(device.Handle, in createInfo);
        SdlGpuError.ThrowIfNull(Handle, $"Could not make a {newSize.Width} by {newSize.Height} depth buffer.");
        size = newSize;
    }

    public void Dispose()
    {
        SdlGpu.ReleaseTexture(device.Handle, Handle);
        Handle = null;
    }
}
