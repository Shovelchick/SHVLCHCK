using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;
using Shvlchck.Graphics.Sdl3;
using Shvlchck.Platform;

namespace Shvlchck.Graphics;

/// <summary>Shows frames in one window.</summary>
/// <remarks>Dispose it before the graphics device and the window, on the thread that created the window.</remarks>
internal sealed unsafe class WindowRenderer : IDisposable
{
    private readonly GraphicsDevice device;
    private readonly PlatformWindow window;
    private readonly SceneRenderer scene;
    private bool isDisposed;

    public WindowRenderer(GraphicsDevice device, PlatformWindow window, EdgeSmoothing smoothing)
    {
        this.device = device;
        this.window = window;

        if (!SdlGpu.ClaimWindow(device.Handle, window.Handle))
        {
            throw SdlGpuError.Create("Could not connect the window to the graphics card.");
        }

        SdlGpuTextureFormat format = SdlGpu.GetSwapchainTextureFormat(device.Handle, window.Handle);
        scene = new SceneRenderer(device, format, smoothing.ChooseSampleCount(device, format));
    }

    /// <summary>Draws the frame and shows it, waiting for the display when it is not ready for another picture.</summary>
    /// <remarks>Does nothing when the window has no visible area.</remarks>
    public void Present(Frame frame)
    {
        SdlGpuCommandBuffer* commandBuffer = device.StartCommands();

        if (!SdlGpu.WaitAndAcquireSwapchainTexture(
            commandBuffer, window.Handle, out SdlGpuTexture* texture, out uint width, out uint height))
        {
            // Read SDL's error before cleaning up, because cleaning up can replace it.
            Exception error = SdlGpuError.Create("Could not get the window's next picture.");
            SdlGpu.CancelCommandBuffer(commandBuffer);
            throw error;
        }

        if (texture != null)
        {
            DrawScene(commandBuffer, texture, new ScreenSize((int)width, (int)height), frame);
        }

        if (!SdlGpu.SubmitCommandBuffer(commandBuffer))
        {
            throw SdlGpuError.Create("Could not show a frame.");
        }
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        scene.Dispose();
        SdlGpu.ReleaseWindow(device.Handle, window.Handle);
    }

    private void DrawScene(SdlGpuCommandBuffer* commandBuffer, SdlGpuTexture* texture, ScreenSize size, Frame frame)
    {
        try
        {
            scene.Draw(commandBuffer, texture, size, frame);
        }
        catch
        {
            // SDL does not allow a command buffer to be canceled once it holds a window picture.
            SdlGpu.SubmitCommandBuffer(commandBuffer);
            throw;
        }
    }
}
