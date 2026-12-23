using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Draws a frame on a picture, which is either the window's next picture or one that will be saved.</summary>
internal sealed unsafe class SceneRenderer : IDisposable
{
    private const uint CornersPerSprite = 4;
    private const uint SceneUniformSlot = 0;
    private const uint MeshUniformSlot = 1;

    private readonly ScenePipelines pipelines;
    private readonly SpriteBuffer worldSprites;
    private readonly SpriteBuffer screenSprites;
    private readonly DepthBuffer depthBuffer;
    private readonly GraphicsDevice device;
    private readonly DrawPlan worldPlan = new();
    private readonly DrawPlan screenPlan = new();

    /// <param name="device">The device to draw with.</param>
    /// <param name="targetFormat">The kind of pixels in the pictures that will be drawn on.</param>
    public SceneRenderer(GraphicsDevice device, SdlGpuTextureFormat targetFormat)
    {
        this.device = device;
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

        PushCamera(commandBuffer, frame.CameraPose, targetSize);
        SdlGpuRenderPass* renderPass = BeginFirstPass(commandBuffer, target, frame);
        renderPass = DrawBatches(commandBuffer, renderPass, target, new Scene(frame.DrawList, worldPlan, worldSprites));

        if (!screenPlan.Batches.IsEmpty)
        {
            // The new pass forgets the depth of the world, so that no mesh hides what is on the screen.
            SdlGpu.EndRenderPass(renderPass);
            PushCamera(commandBuffer, frame.ScreenPose, targetSize);
            renderPass = BeginNextPass(commandBuffer, target);
            renderPass = DrawBatches(
                commandBuffer, renderPass, target, new Scene(frame.ScreenDrawList, screenPlan, screenSprites));
        }

        SdlGpu.EndRenderPass(renderPass);
    }

    public void Dispose()
    {
        depthBuffer.Dispose();
        screenSprites.Dispose();
        worldSprites.Dispose();
        pipelines.Dispose();
    }

    private static void PushCamera(SdlGpuCommandBuffer* commandBuffer, in CameraPose pose, ScreenSize targetSize)
    {
        Matrix4x4 worldToClip = pose.GetWorldToClip(targetSize.AspectRatio);
        SdlGpu.PushVertexUniformData(commandBuffer, SceneUniformSlot, &worldToClip, (uint)sizeof(Matrix4x4));
    }

    /// <summary>Draws the world or the screen. Returns the pass that is open at the end, which can be a new one.</summary>
    private SdlGpuRenderPass* DrawBatches(
        SdlGpuCommandBuffer* commandBuffer, SdlGpuRenderPass* renderPass, SdlGpuTexture* target, in Scene scene)
    {
        SdlGpuPipeline* boundPipeline = null;

        foreach (DrawBatch batch in scene.Plan.Batches)
        {
            if (batch.ClearsDepth)
            {
                SdlGpu.EndRenderPass(renderPass);
                renderPass = BeginNextPass(commandBuffer, target);
                boundPipeline = null;
            }

            SdlGpuPipeline* pipeline = GetPipeline(batch.Kind);

            if (pipeline != boundPipeline)
            {
                SdlGpu.BindPipeline(renderPass, pipeline);
                boundPipeline = pipeline;
            }

            if (batch.Kind == DrawKind.Sprite)
            {
                DrawSprites(renderPass, batch, scene);
            }
            else
            {
                DrawMesh(commandBuffer, renderPass, scene.List.Meshes[batch.First]);
            }
        }

        return renderPass;
    }

    private SdlGpuPipeline* GetPipeline(DrawKind kind)
    {
        return kind switch
        {
            DrawKind.SolidMesh => pipelines.SolidMeshes,
            DrawKind.SeeThroughMesh => pipelines.SeeThroughMeshes,
            _ => pipelines.Sprites,
        };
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

    private void DrawSprites(SdlGpuRenderPass* renderPass, in DrawBatch batch, in Scene scene)
    {
        BindTexture(renderPass, scene.List.SpriteTextures[scene.Plan.SpriteOrder[batch.First]]);

        SdlGpuBufferBinding sprites = new() { Buffer = scene.Sprites.Handle };
        SdlGpu.BindVertexBuffers(renderPass, firstSlot: 0, in sprites, bindingCount: 1);
        SdlGpu.DrawPrimitives(
            renderPass, CornersPerSprite, (uint)batch.Count, firstVertex: 0, firstInstance: (uint)batch.First);
    }

    private void DrawMesh(SdlGpuCommandBuffer* commandBuffer, SdlGpuRenderPass* renderPass, in MeshInstance mesh)
    {
        BindTexture(renderPass, mesh.Texture);

        MeshUniforms uniforms = MeshUniforms.From(mesh);
        SdlGpu.PushVertexUniformData(commandBuffer, MeshUniformSlot, &uniforms, (uint)sizeof(MeshUniforms));

        SdlGpuBufferBinding vertices = new() { Buffer = mesh.Mesh.VertexBuffer };
        SdlGpuBufferBinding indices = new() { Buffer = mesh.Mesh.IndexBuffer };
        SdlGpu.BindVertexBuffers(renderPass, firstSlot: 0, in vertices, bindingCount: 1);
        SdlGpu.BindIndexBuffer(renderPass, in indices, SdlGpuIndexElementSize.ThirtyTwoBits);
        SdlGpu.DrawIndexedPrimitives(
            renderPass, (uint)mesh.Mesh.IndexCount, instanceCount: 1, firstIndex: 0, vertexOffset: 0, firstInstance: 0);
    }

    private void BindTexture(SdlGpuRenderPass* renderPass, Texture texture)
    {
        SdlGpuTextureSamplerBinding binding = new()
        {
            Texture = texture.Handle,
            Sampler = device.GetSampler(texture.Filter),
        };

        SdlGpu.BindFragmentSamplers(renderPass, firstSlot: 0, in binding, bindingCount: 1);
    }

    /// <summary>What belongs together: the things to draw, their order, and the sprites on the graphics card.</summary>
    private readonly record struct Scene(DrawList List, DrawPlan Plan, SpriteBuffer Sprites);
}
