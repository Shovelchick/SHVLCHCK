using Shvlchck.Core;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Draws a frame on a picture, which is either the window's next picture or one that will be saved.</summary>
internal sealed unsafe class SceneRenderer : IDisposable
{
    private readonly GraphicsDevice device;
    private readonly SdlGpuTextureFormat targetFormat;
    private readonly ScenePipelines pipelines;
    private readonly SpriteBuffer worldSprites;
    private readonly SpriteBuffer screenSprites;
    private readonly DepthBuffer depthBuffer;
    private readonly DrawPlan worldPlan = new();
    private readonly DrawPlan screenPlan = new();
    private LightRenderer? lightRenderer;

    /// <param name="device">The device to draw with.</param>
    /// <param name="targetFormat">The kind of pixels in the pictures that will be drawn on.</param>
    public SceneRenderer(GraphicsDevice device, SdlGpuTextureFormat targetFormat)
    {
        this.device = device;
        this.targetFormat = targetFormat;
        pipelines = new ScenePipelines(device, targetFormat);
        worldSprites = new SpriteBuffer(device);
        screenSprites = new SpriteBuffer(device);
        depthBuffer = new DepthBuffer(device);
    }

    /// <summary>Adds the commands that draw the frame. The caller submits them.</summary>
    public void Draw(SdlGpuCommandBuffer* commandBuffer, SdlGpuTexture* target, ScreenSize targetSize, Frame frame)
    {
        worldPlan.Build(frame.DrawList, frame.CameraPose);
        screenPlan.Build(frame.ScreenDrawList, frame.ScreenPose);
        depthBuffer.Resize(targetSize);
        worldSprites.Upload(commandBuffer, frame.DrawList.Sprites, worldPlan.SpriteOrder);
        screenSprites.Upload(commandBuffer, frame.ScreenDrawList.Sprites, screenPlan.SpriteOrder);

        Scene world = new(frame.DrawList, worldPlan, worldSprites);
        LightRenderer? worldLight = PrepareLight(commandBuffer, frame, world);

        PushCamera(commandBuffer, frame.CameraPose, targetSize);
        SdlGpuRenderPass* renderPass = BeginFirstPass(commandBuffer, target, frame);
        renderPass = DrawBatches(commandBuffer, renderPass, target, world, worldLight);

        if (!screenPlan.Batches.IsEmpty)
        {
            // The new pass forgets the depth of the world, so that no mesh hides what is on the screen.
            SdlGpu.EndRenderPass(renderPass);
            PushCamera(commandBuffer, frame.ScreenPose, targetSize);
            renderPass = BeginNextPass(commandBuffer, target);
            Scene screen = new(frame.ScreenDrawList, screenPlan, screenSprites);
            renderPass = DrawBatches(commandBuffer, renderPass, target, screen, light: null);
        }

        SdlGpu.EndRenderPass(renderPass);
    }

    public void Dispose()
    {
        lightRenderer?.Dispose();
        depthBuffer.Dispose();
        screenSprites.Dispose();
        worldSprites.Dispose();
        pipelines.Dispose();
    }

    private static void PushCamera(SdlGpuCommandBuffer* commandBuffer, in CameraPose pose, ScreenSize targetSize)
    {
        DrawCommands.PushScene(commandBuffer, SceneUniforms.ForCamera(pose, targetSize.AspectRatio));
    }

    /// <summary>Draws the shadows. Returns null when the frame has no light.</summary>
    private LightRenderer? PrepareLight(SdlGpuCommandBuffer* commandBuffer, Frame frame, in Scene world)
    {
        if (frame.LightPose is not LightPose light)
        {
            return null;
        }

        lightRenderer ??= new LightRenderer(device, targetFormat);
        lightRenderer.Prepare(commandBuffer, light, frame.CameraPose, world);
        return lightRenderer;
    }

    /// <summary>Draws the world or the screen. Returns the pass that is open at the end, which can be a new one.</summary>
    private SdlGpuRenderPass* DrawBatches(
        SdlGpuCommandBuffer* commandBuffer,
        SdlGpuRenderPass* renderPass,
        SdlGpuTexture* target,
        in Scene scene,
        LightRenderer? light)
    {
        SdlGpuPipeline* boundPipeline = null;
        light?.BindShadowMap(renderPass);

        foreach (DrawBatch batch in scene.Plan.Batches)
        {
            if (batch.ClearsDepth)
            {
                SdlGpu.EndRenderPass(renderPass);
                renderPass = BeginNextPass(commandBuffer, target);
                boundPipeline = null;
                light?.BindShadowMap(renderPass);
            }

            SdlGpuPipeline* pipeline = GetPipeline(batch, scene.List, light);

            if (pipeline != boundPipeline)
            {
                SdlGpu.BindPipeline(renderPass, pipeline);
                boundPipeline = pipeline;
            }

            if (batch.Kind == DrawKind.Sprite)
            {
                DrawCommands.DrawSprites(renderPass, batch, scene);
            }
            else
            {
                MeshInstance mesh = scene.List.Meshes[batch.First];
                DrawCommands.BindTexture(renderPass, mesh.Texture);
                DrawCommands.DrawMesh(commandBuffer, renderPass, mesh);
            }
        }

        return renderPass;
    }

    private SdlGpuPipeline* GetPipeline(in DrawBatch batch, DrawList list, LightRenderer? light)
    {
        if (batch.Kind == DrawKind.Sprite)
        {
            return pipelines.Sprites;
        }

        bool isSolid = batch.Kind == DrawKind.SolidMesh;

        if (light is not null && list.Meshes[batch.First].IsLit)
        {
            return isSolid ? light.SolidMeshes : light.SeeThroughMeshes;
        }

        return isSolid ? pipelines.SolidMeshes : pipelines.SeeThroughMeshes;
    }

    /// <summary>Starts with nothing but the background.</summary>
    private SdlGpuRenderPass* BeginFirstPass(SdlGpuCommandBuffer* commandBuffer, SdlGpuTexture* target, Frame frame)
    {
        SdlGpuColorTargetInfo colorTarget = new()
        {
            Texture = target,
            ClearColor = SdlFColor.FromPremultiplied(frame.BackgroundColor),
            LoadOperation = SdlGpuLoadOperation.Clear,
            StoreOperation = SdlGpuStoreOperation.Store,
        };

        // Cycling gives other memory while the graphics card is still busy with the depth of an earlier frame.
        return BeginPass(commandBuffer, colorTarget, cycleDepth: true);
    }

    /// <summary>Continues on the same picture, but forgets how near everything is.</summary>
    private SdlGpuRenderPass* BeginNextPass(SdlGpuCommandBuffer* commandBuffer, SdlGpuTexture* target)
    {
        SdlGpuColorTargetInfo colorTarget = new()
        {
            Texture = target,
            LoadOperation = SdlGpuLoadOperation.Load,
            StoreOperation = SdlGpuStoreOperation.Store,
        };

        return BeginPass(commandBuffer, colorTarget, cycleDepth: false);
    }

    private SdlGpuRenderPass* BeginPass(
        SdlGpuCommandBuffer* commandBuffer, SdlGpuColorTargetInfo colorTarget, bool cycleDepth)
    {
        SdlGpuDepthStencilTargetInfo depthTarget = new()
        {
            Texture = depthBuffer.Handle,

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
