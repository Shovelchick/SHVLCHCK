using Shvlchck.Graphics.Sdl3;
using Shvlchck.Platform;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Graphics;

/// <summary>Owns the connection to the graphics card and shows frames in one window.</summary>
/// <remarks>Dispose it before the window, on the thread that created the window.</remarks>
internal sealed unsafe class WindowRenderer : IDisposable
{
    private readonly PlatformWindow window;
    private SdlGpuDevice* device;

    public WindowRenderer(PlatformWindow window)
    {
        this.window = window;
        device = SdlGpu.CreateDevice(
            SdlGpuShaderFormats.Dxil | SdlGpuShaderFormats.Msl, debugMode: false, driverName: null);

        if (device == null)
        {
            throw SdlError.Create(
                "No suitable graphics card was found. The engine needs Direct3D 12 on Windows or Metal on macOS. "
                    + "Updating the graphics driver may help.",
                GraphicsErrorCodes.NoSuitableGraphicsCard);
        }

        if (!SdlGpu.ClaimWindow(device, window.Handle))
        {
            // Read SDL's error before cleaning up, because cleaning up can replace it.
            Exception error = CreateDrawingError("Could not connect the window to the graphics card.");
            SdlGpu.DestroyDevice(device);
            throw error;
        }
    }

    /// <summary>Draws the frame and shows it, waiting for the display when it is not ready for another picture.</summary>
    /// <remarks>Does nothing when the window has no visible area.</remarks>
    public void Present(Frame frame)
    {
        SdlGpuCommandBuffer* commandBuffer = SdlGpu.AcquireCommandBuffer(device);

        if (commandBuffer == null)
        {
            throw CreateDrawingError("Could not start a frame.");
        }

        if (!SdlGpu.WaitAndAcquireSwapchainTexture(commandBuffer, window.Handle, out SdlGpuTexture* texture, out _, out _))
        {
            Exception error = CreateDrawingError("Could not get the window's next picture.");
            SdlGpu.CancelCommandBuffer(commandBuffer);
            throw error;
        }

        if (texture != null)
        {
            DrawBackground(commandBuffer, texture, frame);
        }

        if (!SdlGpu.SubmitCommandBuffer(commandBuffer))
        {
            throw CreateDrawingError("Could not show a frame.");
        }
    }

    public void Dispose()
    {
        if (device == null)
        {
            return;
        }

        SdlGpu.ReleaseWindow(device, window.Handle);
        SdlGpu.DestroyDevice(device);
        device = null;
    }

    private static void DrawBackground(SdlGpuCommandBuffer* commandBuffer, SdlGpuTexture* texture, Frame frame)
    {
        SdlGpuColorTargetInfo target = new()
        {
            Texture = texture,
            ClearColor = SdlFColor.From(frame.BackgroundColor),
            LoadOperation = SdlGpuLoadOperation.Clear,
            StoreOperation = SdlGpuStoreOperation.Store,
        };

        SdlGpuRenderPass* renderPass = SdlGpu.BeginRenderPass(commandBuffer, in target, colorTargetCount: 1, null);

        if (renderPass == null)
        {
            Exception error = CreateDrawingError("Could not draw a frame.");
            // SDL does not allow a command buffer to be canceled once it holds a window picture.
            SdlGpu.SubmitCommandBuffer(commandBuffer);
            throw error;
        }

        SdlGpu.EndRenderPass(renderPass);
    }

    private static Exception CreateDrawingError(string failedAction)
    {
        return SdlError.Create(failedAction, GraphicsErrorCodes.DrawingFailed);
    }
}
