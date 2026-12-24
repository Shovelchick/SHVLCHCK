using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Gives the commands that draw sprites and meshes, after a pipeline has been chosen.</summary>
internal static unsafe class DrawCommands
{
    private const uint CornersPerSprite = 4;
    private const uint SceneUniformSlot = 0;
    private const uint MeshUniformSlot = 1;

    /// <summary>Says how to place everything that is drawn from here on.</summary>
    public static void PushScene(SdlGpuCommandBuffer* commandBuffer, SceneUniforms uniforms)
    {
        SdlGpu.PushVertexUniformData(commandBuffer, SceneUniformSlot, &uniforms, (uint)sizeof(SceneUniforms));
    }

    public static void BindTexture(SdlGpuRenderPass* renderPass, Texture texture)
    {
        SdlGpuTextureSamplerBinding binding = new()
        {
            Texture = texture.Handle,
            Sampler = texture.Device.GetSampler(texture.Filter),
        };

        SdlGpu.BindFragmentSamplers(renderPass, firstSlot: 0, in binding, bindingCount: 1);
    }

    /// <summary>Draws sprites that share a texture.</summary>
    public static void DrawSprites(SdlGpuRenderPass* renderPass, in DrawBatch batch, in Scene scene)
    {
        BindTexture(renderPass, scene.List.SpriteTextures[scene.Plan.SpriteOrder[batch.First]]);

        SdlGpuBufferBinding sprites = new() { Buffer = scene.Sprites.Handle };
        SdlGpu.BindVertexBuffers(renderPass, firstSlot: 0, in sprites, bindingCount: 1);
        SdlGpu.DrawPrimitives(
            renderPass, CornersPerSprite, (uint)batch.Count, firstVertex: 0, firstInstance: (uint)batch.First);
    }

    /// <summary>Draws the shape of a mesh. A pipeline that shows its texture needs <see cref="BindTexture"/> too.</summary>
    public static void DrawMesh(SdlGpuCommandBuffer* commandBuffer, SdlGpuRenderPass* renderPass, in MeshInstance mesh)
    {
        MeshUniforms uniforms = MeshUniforms.From(mesh);
        SdlGpu.PushVertexUniformData(commandBuffer, MeshUniformSlot, &uniforms, (uint)sizeof(MeshUniforms));

        SdlGpuBufferBinding vertices = new() { Buffer = mesh.Mesh.VertexBuffer };
        SdlGpuBufferBinding indices = new() { Buffer = mesh.Mesh.IndexBuffer };
        SdlGpu.BindVertexBuffers(renderPass, firstSlot: 0, in vertices, bindingCount: 1);
        SdlGpu.BindIndexBuffer(renderPass, in indices, SdlGpuIndexElementSize.ThirtyTwoBits);
        SdlGpu.DrawIndexedPrimitives(
            renderPass, (uint)mesh.Mesh.IndexCount, instanceCount: 1, firstIndex: 0, vertexOffset: 0, firstInstance: 0);
    }
}
