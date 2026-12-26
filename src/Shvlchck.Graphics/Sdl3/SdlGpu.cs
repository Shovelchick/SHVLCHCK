using System.Runtime.InteropServices;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Graphics.Sdl3;

/// <summary>Stands for SDL_GPUDevice, whose contents are private to SDL.</summary>
internal struct SdlGpuDevice;

/// <summary>Stands for SDL_GPUCommandBuffer, whose contents are private to SDL.</summary>
internal struct SdlGpuCommandBuffer;

/// <summary>Stands for SDL_GPURenderPass, whose contents are private to SDL.</summary>
internal struct SdlGpuRenderPass;

/// <summary>Stands for SDL_GPUCopyPass, whose contents are private to SDL.</summary>
internal struct SdlGpuCopyPass;

/// <summary>Stands for SDL_GPUTexture, whose contents are private to SDL.</summary>
internal struct SdlGpuTexture;

/// <summary>Stands for SDL_GPUSampler, whose contents are private to SDL.</summary>
internal struct SdlGpuSampler;

/// <summary>Stands for SDL_GPUBuffer, whose contents are private to SDL.</summary>
internal struct SdlGpuBuffer;

/// <summary>Stands for SDL_GPUTransferBuffer, whose contents are private to SDL.</summary>
internal struct SdlGpuTransferBuffer;

/// <summary>Stands for SDL_GPUShader, whose contents are private to SDL.</summary>
internal struct SdlGpuShader;

/// <summary>Stands for SDL_GPUGraphicsPipeline, whose contents are private to SDL.</summary>
internal struct SdlGpuPipeline;

/// <summary>Stands for SDL_GPUFence, whose contents are private to SDL.</summary>
internal struct SdlGpuFence;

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
/// <remarks>The Release functions wait until the graphics card has finished with what they release.</remarks>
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

    /// <summary>Says which of the offered formats the chosen graphics system accepts.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_GetGPUShaderFormats")]
    public static partial SdlGpuShaderFormats GetShaderFormats(SdlGpuDevice* device);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ClaimWindowForGPUDevice")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool ClaimWindow(SdlGpuDevice* device, SdlWindow* window);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseWindowFromGPUDevice")]
    public static partial void ReleaseWindow(SdlGpuDevice* device, SdlWindow* window);

    /// <summary>Only allowed after the window has been claimed.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_GetGPUSwapchainTextureFormat")]
    public static partial SdlGpuTextureFormat GetSwapchainTextureFormat(SdlGpuDevice* device, SdlWindow* window);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CreateGPUTexture")]
    public static partial SdlGpuTexture* CreateTexture(SdlGpuDevice* device, in SdlGpuTextureCreateInfo createInfo);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseGPUTexture")]
    public static partial void ReleaseTexture(SdlGpuDevice* device, SdlGpuTexture* texture);

    /// <summary>Says whether pictures of a format can keep that many samples for each pixel.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_GPUTextureSupportsSampleCount")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool TextureSupportsSampleCount(
        SdlGpuDevice* device,
        SdlGpuTextureFormat format,
        SdlGpuSampleCount sampleCount);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CreateGPUSampler")]
    public static partial SdlGpuSampler* CreateSampler(SdlGpuDevice* device, in SdlGpuSamplerCreateInfo createInfo);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseGPUSampler")]
    public static partial void ReleaseSampler(SdlGpuDevice* device, SdlGpuSampler* sampler);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CreateGPUBuffer")]
    public static partial SdlGpuBuffer* CreateBuffer(SdlGpuDevice* device, in SdlGpuBufferCreateInfo createInfo);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseGPUBuffer")]
    public static partial void ReleaseBuffer(SdlGpuDevice* device, SdlGpuBuffer* buffer);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CreateGPUTransferBuffer")]
    public static partial SdlGpuTransferBuffer* CreateTransferBuffer(
        SdlGpuDevice* device,
        in SdlGpuTransferBufferCreateInfo createInfo);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseGPUTransferBuffer")]
    public static partial void ReleaseTransferBuffer(SdlGpuDevice* device, SdlGpuTransferBuffer* transferBuffer);

    /// <summary>Cycling gives new memory when the graphics card still uses the old contents.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_MapGPUTransferBuffer")]
    public static partial void* MapTransferBuffer(
        SdlGpuDevice* device,
        SdlGpuTransferBuffer* transferBuffer,
        [MarshalAs(UnmanagedType.U1)] bool cycle);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_UnmapGPUTransferBuffer")]
    public static partial void UnmapTransferBuffer(SdlGpuDevice* device, SdlGpuTransferBuffer* transferBuffer);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CreateGPUShader")]
    public static partial SdlGpuShader* CreateShader(SdlGpuDevice* device, in SdlGpuShaderCreateInfo createInfo);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseGPUShader")]
    public static partial void ReleaseShader(SdlGpuDevice* device, SdlGpuShader* shader);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CreateGPUGraphicsPipeline")]
    public static partial SdlGpuPipeline* CreatePipeline(SdlGpuDevice* device, in SdlGpuPipelineCreateInfo createInfo);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseGPUGraphicsPipeline")]
    public static partial void ReleasePipeline(SdlGpuDevice* device, SdlGpuPipeline* pipeline);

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

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_BeginGPUCopyPass")]
    public static partial SdlGpuCopyPass* BeginCopyPass(SdlGpuCommandBuffer* commandBuffer);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_UploadToGPUTexture")]
    public static partial void UploadToTexture(
        SdlGpuCopyPass* copyPass,
        in SdlGpuTextureTransferInfo source,
        in SdlGpuTextureRegion destination,
        [MarshalAs(UnmanagedType.U1)] bool cycle);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_UploadToGPUBuffer")]
    public static partial void UploadToBuffer(
        SdlGpuCopyPass* copyPass,
        in SdlGpuTransferBufferLocation source,
        in SdlGpuBufferRegion destination,
        [MarshalAs(UnmanagedType.U1)] bool cycle);

    /// <summary>The pixels are there only after the fence of the command buffer says so.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_DownloadFromGPUTexture")]
    public static partial void DownloadFromTexture(
        SdlGpuCopyPass* copyPass,
        in SdlGpuTextureRegion source,
        in SdlGpuTextureTransferInfo destination);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_EndGPUCopyPass")]
    public static partial void EndCopyPass(SdlGpuCopyPass* copyPass);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_BeginGPURenderPass")]
    public static partial SdlGpuRenderPass* BeginRenderPass(
        SdlGpuCommandBuffer* commandBuffer,
        in SdlGpuColorTargetInfo colorTargets,
        uint colorTargetCount,
        in SdlGpuDepthStencilTargetInfo depthTarget);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_BindGPUGraphicsPipeline")]
    public static partial void BindPipeline(SdlGpuRenderPass* renderPass, SdlGpuPipeline* pipeline);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_BindGPUVertexBuffers")]
    public static partial void BindVertexBuffers(
        SdlGpuRenderPass* renderPass,
        uint firstSlot,
        in SdlGpuBufferBinding bindings,
        uint bindingCount);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_BindGPUIndexBuffer")]
    public static partial void BindIndexBuffer(
        SdlGpuRenderPass* renderPass,
        in SdlGpuBufferBinding binding,
        SdlGpuIndexElementSize elementSize);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_BindGPUFragmentSamplers")]
    public static partial void BindFragmentSamplers(
        SdlGpuRenderPass* renderPass,
        uint firstSlot,
        in SdlGpuTextureSamplerBinding bindings,
        uint bindingCount);

    /// <summary>The data stays in its slot for the rest of the command buffer, or until it is replaced.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_PushGPUVertexUniformData")]
    public static partial void PushVertexUniformData(
        SdlGpuCommandBuffer* commandBuffer,
        uint slot,
        void* data,
        uint length);

    /// <summary>The data stays in its slot for the rest of the command buffer, or until it is replaced.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_PushGPUFragmentUniformData")]
    public static partial void PushFragmentUniformData(
        SdlGpuCommandBuffer* commandBuffer,
        uint slot,
        void* data,
        uint length);

    /// <summary>
    /// The first vertex must be 0 when the shader reads SV_VertexID. The first instance may be anything, as long as the
    /// shader reads its instances from a vertex buffer and not from SV_InstanceID.
    /// </summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_DrawGPUPrimitives")]
    public static partial void DrawPrimitives(
        SdlGpuRenderPass* renderPass,
        uint vertexCount,
        uint instanceCount,
        uint firstVertex,
        uint firstInstance);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_DrawGPUIndexedPrimitives")]
    public static partial void DrawIndexedPrimitives(
        SdlGpuRenderPass* renderPass,
        uint indexCount,
        uint instanceCount,
        uint firstIndex,
        int vertexOffset,
        uint firstInstance);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_EndGPURenderPass")]
    public static partial void EndRenderPass(SdlGpuRenderPass* renderPass);

    /// <summary>Sends the commands to the graphics card, and shows the picture if one was acquired.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_SubmitGPUCommandBuffer")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool SubmitCommandBuffer(SdlGpuCommandBuffer* commandBuffer);

    /// <summary>Also gives a fence that says when the graphics card is done. Release the fence afterwards.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_SubmitGPUCommandBufferAndAcquireFence")]
    public static partial SdlGpuFence* SubmitCommandBufferAndAcquireFence(SdlGpuCommandBuffer* commandBuffer);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_WaitForGPUFences")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool WaitForFences(
        SdlGpuDevice* device,
        [MarshalAs(UnmanagedType.U1)] bool waitForAll,
        SdlGpuFence** fences,
        uint fenceCount);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_ReleaseGPUFence")]
    public static partial void ReleaseFence(SdlGpuDevice* device, SdlGpuFence* fence);

    /// <summary>Only allowed before a swapchain texture has been acquired.</summary>
    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CancelGPUCommandBuffer")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool CancelCommandBuffer(SdlGpuCommandBuffer* commandBuffer);
}
