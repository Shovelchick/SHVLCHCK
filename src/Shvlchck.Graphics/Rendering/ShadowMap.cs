using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>A picture of the world as the light sees it, which keeps for each pixel how near to the light the nearest thing is.</summary>
/// <remarks>What is farther from the light than that thing is in its shadow.</remarks>
internal sealed unsafe class ShadowMap : IDisposable
{
    /// <summary>The width and height in pixels.</summary>
    public const int Size = 2048;

    /// <summary>
    /// 16 bits are exact enough, because the depth of the map is only as large as its width. Every graphics card can also smooth
    /// this format, which is not certain for 32 bits.
    /// </summary>
    public const SdlGpuTextureFormat Format = SdlGpuTextureFormat.DepthInteger16;

    private readonly GraphicsDevice device;
    private readonly SdlGpuTexture* texture;
    private readonly SdlGpuSampler* sampler;

    public ShadowMap(GraphicsDevice device)
    {
        this.device = device;

        SdlGpuTextureCreateInfo textureInfo = new()
        {
            Format = Format,
            Usage = SdlGpuTextureUsages.DepthStencilTarget | SdlGpuTextureUsages.Sampler,
            Width = Size,
            Height = Size,
            LayerCountOrDepth = 1,
            LevelCount = 1,
        };
        texture = SdlGpu.CreateTexture(device.Handle, in textureInfo);
        SdlGpuError.ThrowIfNull(texture, $"Could not make a {Size} by {Size} shadow map.");

        // It does not give a depth, but how much of the light passes: all of it where a point is at least as near as the map says.
        SdlGpuSamplerCreateInfo samplerInfo = new()
        {
            MinifyFilter = SdlGpuFilter.Linear,
            MagnifyFilter = SdlGpuFilter.Linear,
            AddressModeU = SdlGpuSamplerAddressMode.ClampToEdge,
            AddressModeV = SdlGpuSamplerAddressMode.ClampToEdge,
            AddressModeW = SdlGpuSamplerAddressMode.ClampToEdge,
            EnableCompare = 1,
            CompareOperation = SdlGpuCompareOperation.GreaterOrEqual,
        };
        sampler = SdlGpu.CreateSampler(device.Handle, in samplerInfo);
        SdlGpuError.ThrowIfNull(sampler, "Could not prepare the graphics card for shadows.");
    }

    /// <summary>What a shader needs to read the map.</summary>
    public SdlGpuTextureSamplerBinding Binding => new() { Texture = texture, Sampler = sampler };

    /// <summary>Starts drawing on the map. It is empty then, so that nothing is in a shadow.</summary>
    public SdlGpuRenderPass* BeginPass(SdlGpuCommandBuffer* commandBuffer)
    {
        SdlGpuDepthStencilTargetInfo depthTarget = new()
        {
            Texture = texture,

            // As far from the light as possible. CameraPose explains why it is 0.
            ClearDepth = 0f,
            LoadOperation = SdlGpuLoadOperation.Clear,
            StoreOperation = SdlGpuStoreOperation.Store,
            StencilLoadOperation = SdlGpuLoadOperation.DoNotCare,
            StencilStoreOperation = SdlGpuStoreOperation.DoNotCare,

            // Gives other memory while the graphics card is still busy with the shadows of an earlier frame.
            Cycle = 1,
        };

        SdlGpuColorTargetInfo noColorTarget = default;
        SdlGpuRenderPass* renderPass =
            SdlGpu.BeginRenderPass(commandBuffer, in noColorTarget, colorTargetCount: 0, in depthTarget);
        SdlGpuError.ThrowIfNull(renderPass, "Could not start drawing the shadows.");
        return renderPass;
    }

    public void Dispose()
    {
        SdlGpu.ReleaseSampler(device.Handle, sampler);
        SdlGpu.ReleaseTexture(device.Handle, texture);
    }
}
