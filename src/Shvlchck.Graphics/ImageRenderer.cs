using System.Runtime.InteropServices;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics;

/// <summary>Draws frames without a window and gives back the pictures.</summary>
/// <remarks>Dispose it before the graphics device.</remarks>
internal sealed unsafe class ImageRenderer : IDisposable
{
    private readonly GraphicsDevice device;
    private readonly ScreenSize size;
    private readonly SceneRenderer scene;
    private readonly SdlGpuTexture* target;
    private readonly SdlGpuTransferBuffer* transferBuffer;
    private bool isDisposed;

    public ImageRenderer(GraphicsDevice device, ScreenSize size, EdgeSmoothing? smoothing = null)
    {
        this.device = device;
        this.size = size;

        SdlGpuTextureCreateInfo createInfo = new()
        {
            Format = SdlGpuTextureFormat.Rgba8,
            Usage = SdlGpuTextureUsages.ColorTarget,
            Width = (uint)size.Width,
            Height = (uint)size.Height,
            LayerCountOrDepth = 1,
            LevelCount = 1,
        };

        target = SdlGpu.CreateTexture(device.Handle, in createInfo);
        SdlGpuError.ThrowIfNull(target, $"Could not make a {size.Width} by {size.Height} picture to draw on.");
        transferBuffer = device.CreateTransferBuffer(SdlGpuTransferBufferUsage.Download, PixelsLength);
        smoothing ??= EdgeSmoothing.Off;
        scene = new SceneRenderer(device, createInfo.Format, smoothing.ChooseSampleCount(device, createInfo.Format));
    }

    private int PixelsLength => size.Width * size.Height * Image.BytesPerPixel;

    /// <summary>Draws the frame and waits until the picture is ready.</summary>
    public Image Draw(Frame frame)
    {
        SdlGpuCommandBuffer* commandBuffer = device.StartCommands();

        try
        {
            scene.Draw(commandBuffer, target, size, frame);
        }
        catch
        {
            SdlGpu.CancelCommandBuffer(commandBuffer);
            throw;
        }

        AddDownload(commandBuffer);
        SubmitAndWait(commandBuffer);
        return ReadImage();
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        scene.Dispose();
        SdlGpu.ReleaseTransferBuffer(device.Handle, transferBuffer);
        SdlGpu.ReleaseTexture(device.Handle, target);
    }

    private void AddDownload(SdlGpuCommandBuffer* commandBuffer)
    {
        SdlGpuTextureRegion source = new()
        {
            Texture = target,
            Width = (uint)size.Width,
            Height = (uint)size.Height,
            Depth = 1,
        };
        SdlGpuTextureTransferInfo destination = new() { TransferBuffer = transferBuffer };

        SdlGpuCopyPass* copyPass = SdlGpu.BeginCopyPass(commandBuffer);
        SdlGpu.DownloadFromTexture(copyPass, in source, in destination);
        SdlGpu.EndCopyPass(copyPass);
    }

    private void SubmitAndWait(SdlGpuCommandBuffer* commandBuffer)
    {
        SdlGpuFence* fence = SdlGpu.SubmitCommandBufferAndAcquireFence(commandBuffer);
        SdlGpuError.ThrowIfNull(fence, "Could not draw a picture.");
        bool isDone = SdlGpu.WaitForFences(device.Handle, waitForAll: true, &fence, fenceCount: 1);

        if (!isDone)
        {
            // Read SDL's error before cleaning up, because cleaning up can replace it.
            Exception error = SdlGpuError.Create("The graphics card did not finish a picture.");
            SdlGpu.ReleaseFence(device.Handle, fence);
            throw error;
        }

        SdlGpu.ReleaseFence(device.Handle, fence);
    }

    private Image ReadImage()
    {
        Image image = new(size.Width, size.Height);
        ReadOnlySpan<PackedColor> drawnPixels =
            MemoryMarshal.Cast<byte, PackedColor>(GpuUpload.Map(device, transferBuffer, PixelsLength));
        Span<PackedColor> pixels = MemoryMarshal.Cast<byte, PackedColor>(image.Pixels);

        for (int index = 0; index < pixels.Length; index++)
        {
            pixels[index] = drawnPixels[index].Unpremultiply();
        }

        SdlGpu.UnmapTransferBuffer(device.Handle, transferBuffer);
        return image;
    }
}
