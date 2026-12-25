using Shvlchck.Core;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Starts the passes that draw on a picture, and keeps the depth of what is drawn. It can smooth the edges of shapes.</summary>
/// <remarks>
/// With one sample for each pixel, everything goes straight to the picture. With four, it goes to a texture of its own, where
/// each pixel keeps four samples. The last pass mixes them and puts the result on the picture.
/// </remarks>
internal sealed unsafe class Canvas : IDisposable
{
    /// <summary>The kind of depth that every canvas keeps.</summary>
    public const SdlGpuTextureFormat DepthFormat = SdlGpuTextureFormat.DepthFloat32;

    private readonly ResizableTexture depths;

    /// <summary>The samples of all pixels, or null when everything goes straight to the picture.</summary>
    private readonly ResizableTexture? samples;

    private SdlGpuTexture* target;

    /// <param name="device">The device to draw with.</param>
    /// <param name="targetFormat">The kind of pixels in the pictures that will be drawn on.</param>
    /// <param name="sampleCount">How many samples to keep for each pixel.</param>
    public Canvas(GraphicsDevice device, SdlGpuTextureFormat targetFormat, SdlGpuSampleCount sampleCount)
    {
        SampleCount = sampleCount;
        Pipelines = new ScenePipelines(device, targetFormat, sampleCount);
        depths = new ResizableTexture(device, DepthFormat, SdlGpuTextureUsages.DepthStencilTarget, sampleCount);
        samples = sampleCount == SdlGpuSampleCount.One
            ? null
            : new ResizableTexture(device, targetFormat, SdlGpuTextureUsages.ColorTarget, sampleCount);
    }

    /// <summary>How many samples there are for each pixel. Everything that draws here needs pipelines with the same number.</summary>
    public SdlGpuSampleCount SampleCount { get; }

    /// <summary>The ways to draw here without a light.</summary>
    public ScenePipelines Pipelines { get; }

    /// <summary>Gets ready to draw on another picture. Do this before the first pass.</summary>
    public void Prepare(SdlGpuTexture* newTarget, ScreenSize size)
    {
        target = newTarget;
        depths.Resize(size);
        samples?.Resize(size);
    }

    /// <summary>Starts with nothing but the background.</summary>
    /// <param name="commandBuffer">Where the commands go.</param>
    /// <param name="background">The color of the background.</param>
    /// <param name="isLast">Whether the picture must be finished when this pass ends.</param>
    public SdlGpuRenderPass* BeginFirstPass(SdlGpuCommandBuffer* commandBuffer, Color background, bool isLast)
    {
        SdlGpuColorTargetInfo colorTarget = CreateColorTarget(isLast);
        colorTarget.ClearColor = SdlFColor.FromPremultiplied(background);
        colorTarget.LoadOperation = SdlGpuLoadOperation.Clear;

        // Cycling gives other memory while the graphics card is still busy with an earlier frame. The picture itself is new.
        colorTarget.Cycle = (byte)(samples is null ? 0 : 1);
        return BeginPass(commandBuffer, colorTarget, cycleDepth: true);
    }

    /// <summary>Continues on the same picture, but forgets how near everything is.</summary>
    /// <param name="commandBuffer">Where the commands go.</param>
    /// <param name="isLast">Whether the picture must be finished when this pass ends.</param>
    public SdlGpuRenderPass* BeginNextPass(SdlGpuCommandBuffer* commandBuffer, bool isLast)
    {
        SdlGpuColorTargetInfo colorTarget = CreateColorTarget(isLast);
        colorTarget.LoadOperation = SdlGpuLoadOperation.Load;
        return BeginPass(commandBuffer, colorTarget, cycleDepth: false);
    }

    public void Dispose()
    {
        samples?.Dispose();
        depths.Dispose();
        Pipelines.Dispose();
    }

    private SdlGpuColorTargetInfo CreateColorTarget(bool isLast)
    {
        if (samples is null)
        {
            return new SdlGpuColorTargetInfo { Texture = target, StoreOperation = SdlGpuStoreOperation.Store };
        }

        // Mixing the samples between two passes would lose them, and the edges in the next pass would not fit together.
        return isLast
            ? new SdlGpuColorTargetInfo
            {
                Texture = samples.Handle,
                StoreOperation = SdlGpuStoreOperation.Resolve,
                ResolveTexture = target,
            }
            : new SdlGpuColorTargetInfo { Texture = samples.Handle, StoreOperation = SdlGpuStoreOperation.Store };
    }

    private SdlGpuRenderPass* BeginPass(
        SdlGpuCommandBuffer* commandBuffer, SdlGpuColorTargetInfo colorTarget, bool cycleDepth)
    {
        SdlGpuDepthStencilTargetInfo depthTarget = new()
        {
            Texture = depths.Handle,

            // The farthest possible depth. CameraPose explains why it is 0.
            ClearDepth = 0f,
            LoadOperation = SdlGpuLoadOperation.Clear,
            StoreOperation = SdlGpuStoreOperation.DoNotCare,
            StencilLoadOperation = SdlGpuLoadOperation.DoNotCare,
            StencilStoreOperation = SdlGpuStoreOperation.DoNotCare,
            Cycle = (byte)(cycleDepth ? 1 : 0),
        };

        SdlGpuRenderPass* renderPass =
            SdlGpu.BeginRenderPass(commandBuffer, in colorTarget, colorTargetCount: 1, in depthTarget);
        SdlGpuError.ThrowIfNull(renderPass, "Could not start drawing a frame.");
        return renderPass;
    }
}
