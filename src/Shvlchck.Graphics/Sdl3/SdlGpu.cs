using System.Runtime.InteropServices;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Graphics.Sdl3;

/// <summary>Stands for SDL_GPUDevice, whose contents are private to SDL.</summary>
internal struct SdlGpuDevice;

/// <summary>Stands for SDL_GPUCommandBuffer, whose contents are private to SDL.</summary>
internal struct SdlGpuCommandBuffer;

/// <summary>Stands for SDL_GPURenderPass, whose contents are private to SDL.</summary>
internal struct SdlGpuRenderPass;

/// <summary>Stands for SDL_GPUTexture, whose contents are private to SDL.</summary>
internal struct SdlGpuTexture;

/// <summary>SDL_GPUShaderFormat. SDL picks a graphics system that accepts one of the formats we offer.</summary>
[Flags]
internal enum SdlGpuShaderFormats : uint
{
    /// <summary>For Direct3D 12 on Windows.</summary>
    Dxil = 1 << 3,

    /// <summary>For Metal on macOS.</summary>
    Msl = 1 << 4,
}

/// <summary>The SDL3 functions for drawing with the graphics card.</summary>
internal static unsafe partial class SdlGpu
{
    /// <summary>A null driver name lets SDL choose.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CreateGPUDevice", StringMarshalling = StringMarshalling.Utf8)]
    public static partial SdlGpuDevice* CreateDevice(
        SdlGpuShaderFormats formats,
        [MarshalAs(UnmanagedType.U1)] bool debugMode,
        string? driverName);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_DestroyGPUDevice")]
    public static partial void DestroyDevice(SdlGpuDevice* device);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ClaimWindowForGPUDevice")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool ClaimWindow(SdlGpuDevice* device, SdlWindow* window);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseWindowFromGPUDevice")]
    public static partial void ReleaseWindow(SdlGpuDevice* device, SdlWindow* window);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_AcquireGPUCommandBuffer")]
    public static partial SdlGpuCommandBuffer* AcquireCommandBuffer(SdlGpuDevice* device);

    /// <summary>Waits for the display. The texture is null when there is nothing to draw on, such as when minimized.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_WaitAndAcquireGPUSwapchainTexture")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool WaitAndAcquireSwapchainTexture(
        SdlGpuCommandBuffer* commandBuffer,
        SdlWindow* window,
        out SdlGpuTexture* texture,
        out uint width,
        out uint height);

    /// <summary>The last argument is a depth target. The engine does not have one yet, so it is always null.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_BeginGPURenderPass")]
    public static partial SdlGpuRenderPass* BeginRenderPass(
        SdlGpuCommandBuffer* commandBuffer,
        in SdlGpuColorTargetInfo colorTargets,
        uint colorTargetCount,
        void* depthStencilTarget);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_EndGPURenderPass")]
    public static partial void EndRenderPass(SdlGpuRenderPass* renderPass);

    /// <summary>Sends the commands to the graphics card, and shows the picture if one was acquired.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_SubmitGPUCommandBuffer")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool SubmitCommandBuffer(SdlGpuCommandBuffer* commandBuffer);

    /// <summary>Only allowed before a swapchain texture has been acquired.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CancelGPUCommandBuffer")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool CancelCommandBuffer(SdlGpuCommandBuffer* commandBuffer);
}
