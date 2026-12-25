using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Tests;

/// <summary>Draws pictures of different sizes with the same renderer, as a window does when the player resizes it.</summary>
internal sealed unsafe class ResizingRenderer(GraphicsDevice device, SdlGpuSampleCount sampleCount) : IDisposable
{
    private readonly SceneRenderer scene = new(device, SdlGpuTextureFormat.Rgba8, sampleCount);

    /// <summary>Draws the frame and gives back the bytes of the picture, which must not have see-through parts.</summary>
    public byte[] Draw(Frame frame, ScreenSize size)
    {
        int length = size.Width * size.Height * Image.BytesPerPixel;
        SdlGpuTextureCreateInfo createInfo = new()
        {
            Format = SdlGpuTextureFormat.Rgba8,
            Usage = SdlGpuTextureUsages.ColorTarget,
            Width = (uint)size.Width,
            Height = (uint)size.Height,
            LayerCountOrDepth = 1,
            LevelCount = 1,
        };
        SdlGpuTexture* target = SdlGpu.CreateTexture(device.Handle, in createInfo);
        SdlGpuTransferBuffer* download = device.CreateTransferBuffer(SdlGpuTransferBufferUsage.Download, length);

        SdlGpuCommandBuffer* commandBuffer = device.StartCommands();
        scene.Draw(commandBuffer, target, size, frame);
        AddDownload(commandBuffer, target, size, download);

        SdlGpuFence* fence = SdlGpu.SubmitCommandBufferAndAcquireFence(commandBuffer);
        SdlGpu.WaitForFences(device.Handle, waitForAll: true, &fence, fenceCount: 1);
        SdlGpu.ReleaseFence(device.Handle, fence);

        byte[] pixels = new ReadOnlySpan<byte>(
            SdlGpu.MapTransferBuffer(device.Handle, download, cycle: false), length).ToArray();
        SdlGpu.UnmapTransferBuffer(device.Handle, download);
        SdlGpu.ReleaseTransferBuffer(device.Handle, download);
        SdlGpu.ReleaseTexture(device.Handle, target);
        return pixels;
    }

    public void Dispose()
    {
        scene.Dispose();
    }

    private static void AddDownload(
        SdlGpuCommandBuffer* commandBuffer, SdlGpuTexture* target, ScreenSize size, SdlGpuTransferBuffer* download)
    {
        SdlGpuTextureRegion source = new()
        {
            Texture = target,
            Width = (uint)size.Width,
            Height = (uint)size.Height,
            Depth = 1,
        };
        SdlGpuTextureTransferInfo destination = new() { TransferBuffer = download };
        SdlGpuCopyPass* copyPass = SdlGpu.BeginCopyPass(commandBuffer);
        SdlGpu.DownloadFromTexture(copyPass, in source, in destination);
        SdlGpu.EndCopyPass(copyPass);
    }
}
