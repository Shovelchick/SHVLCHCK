using System.Runtime.InteropServices;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>The three ways in which the graphics card draws a scene.</summary>
internal sealed unsafe class ScenePipelines : IDisposable
{
    private readonly GraphicsDevice device;
    private readonly SdlGpuTextureFormat targetFormat;

    /// <param name="device">The device to draw with.</param>
    /// <param name="targetFormat">The kind of pixels in the pictures that will be drawn on.</param>
    public ScenePipelines(GraphicsDevice device, SdlGpuTextureFormat targetFormat)
    {
        this.device = device;
        this.targetFormat = targetFormat;
        Sprites = CreateSpritePipeline();
        SolidMeshes = CreateMeshPipeline(isSeeThrough: false);
        SeeThroughMeshes = CreateMeshPipeline(isSeeThrough: true);
    }

    public SdlGpuPipeline* Sprites { get; }

    public SdlGpuPipeline* SolidMeshes { get; }

    public SdlGpuPipeline* SeeThroughMeshes { get; }

    public void Dispose()
    {
        SdlGpu.ReleasePipeline(device.Handle, Sprites);
        SdlGpu.ReleasePipeline(device.Handle, SolidMeshes);
        SdlGpu.ReleasePipeline(device.Handle, SeeThroughMeshes);
    }

    private SdlGpuPipeline* CreateSpritePipeline()
    {
        // One entry of the buffer is a whole sprite, and the shader makes its four corners.
        SdlGpuVertexBufferDescription buffer = new()
        {
            Pitch = (uint)sizeof(SpriteInstance),
            InputRate = SdlGpuVertexInputRate.Instance,
        };

        ReadOnlySpan<SdlGpuVertexAttribute> attributes =
        [
            Attribute<SpriteInstance>(0, nameof(SpriteInstance.Center), SdlGpuVertexElementFormat.Float3),
            Attribute<SpriteInstance>(1, nameof(SpriteInstance.Rotation), SdlGpuVertexElementFormat.Float1),
            Attribute<SpriteInstance>(2, nameof(SpriteInstance.Size), SdlGpuVertexElementFormat.Float2),
            Attribute<SpriteInstance>(3, nameof(SpriteInstance.TextureArea), SdlGpuVertexElementFormat.Float4),
            Attribute<SpriteInstance>(4, nameof(SpriteInstance.Tint), SdlGpuVertexElementFormat.NormalizedByte4),
        ];

        SdlGpuPipelineCreateInfo createInfo = new()
        {
            PrimitiveType = SdlGpuPrimitiveType.TriangleStrip,

            // A mirrored sprite, or one seen from behind, is still visible.
            RasterizerState = new SdlGpuRasterizerState { CullMode = SdlGpuCullMode.None, EnableDepthClip = 1 },
            DepthStencilState = CreateDepthState(isSeeThrough: true),
        };

        return Create("Sprite", createInfo, buffer, attributes, isSeeThrough: true, uniformBufferCount: 1);
    }

    private SdlGpuPipeline* CreateMeshPipeline(bool isSeeThrough)
    {
        SdlGpuVertexBufferDescription buffer = new()
        {
            Pitch = (uint)sizeof(GpuMeshVertex),
            InputRate = SdlGpuVertexInputRate.Vertex,
        };

        ReadOnlySpan<SdlGpuVertexAttribute> attributes =
        [
            Attribute<GpuMeshVertex>(0, nameof(GpuMeshVertex.Position), SdlGpuVertexElementFormat.Float3),
            Attribute<GpuMeshVertex>(1, nameof(GpuMeshVertex.TextureCoordinates), SdlGpuVertexElementFormat.Float2),
            Attribute<GpuMeshVertex>(2, nameof(GpuMeshVertex.Color), SdlGpuVertexElementFormat.NormalizedByte4),
        ];

        SdlGpuPipelineCreateInfo createInfo = new()
        {
            PrimitiveType = SdlGpuPrimitiveType.TriangleList,
            RasterizerState = new SdlGpuRasterizerState { CullMode = SdlGpuCullMode.Back, EnableDepthClip = 1 },
            DepthStencilState = CreateDepthState(isSeeThrough),
        };

        return Create("Mesh", createInfo, buffer, attributes, isSeeThrough, uniformBufferCount: 2);
    }

    /// <summary>Adds the parts that every pipeline has, and makes it.</summary>
    private SdlGpuPipeline* Create(
        string shaderName,
        SdlGpuPipelineCreateInfo createInfo,
        SdlGpuVertexBufferDescription buffer,
        ReadOnlySpan<SdlGpuVertexAttribute> attributes,
        bool isSeeThrough,
        uint uniformBufferCount)
    {
        SdlGpuColorTargetDescription colorTarget = new()
        {
            Format = targetFormat,
            BlendState = isSeeThrough ? CreateSeeThroughBlending() : default,
        };

        SdlGpuShader* vertexShader = null;
        SdlGpuShader* fragmentShader = null;

        try
        {
            vertexShader = ShaderLoader.Load(
                device, shaderName + ".vert", SdlGpuShaderStage.Vertex, samplerCount: 0, uniformBufferCount);
            fragmentShader = ShaderLoader.Load(
                device, shaderName + ".frag", SdlGpuShaderStage.Fragment, samplerCount: 1, uniformBufferCount: 0);

            fixed (SdlGpuVertexAttribute* firstAttribute = attributes)
            {
                createInfo.VertexShader = vertexShader;
                createInfo.FragmentShader = fragmentShader;
                createInfo.VertexInputState = new SdlGpuVertexInputState
                {
                    VertexBufferDescriptions = &buffer,
                    VertexBufferCount = 1,
                    VertexAttributes = firstAttribute,
                    VertexAttributeCount = (uint)attributes.Length,
                };
                createInfo.TargetInfo = new SdlGpuPipelineTargetInfo
                {
                    ColorTargetDescriptions = &colorTarget,
                    ColorTargetCount = 1,
                    DepthStencilFormat = SdlGpuTextureFormat.DepthFloat32,
                    HasDepthStencilTarget = 1,
                };

                SdlGpuPipeline* pipeline = SdlGpu.CreatePipeline(device.Handle, in createInfo);
                SdlGpuError.ThrowIfNull(pipeline, $"Could not prepare the graphics card for '{shaderName}'.");
                return pipeline;
            }
        }
        finally
        {
            // Releasing nothing is allowed, which happens when a shader could not be loaded.
            SdlGpu.ReleaseShader(device.Handle, vertexShader);
            SdlGpu.ReleaseShader(device.Handle, fragmentShader);
        }
    }

    private static SdlGpuVertexAttribute Attribute<TBuffer>(
        uint location, string fieldName, SdlGpuVertexElementFormat format)
        where TBuffer : unmanaged
    {
        return new SdlGpuVertexAttribute
        {
            Location = location,
            Format = format,
            Offset = (uint)Marshal.OffsetOf<TBuffer>(fieldName),
        };
    }

    /// <summary>Everything is hidden by solid things in front of it, but only solid things hide others.</summary>
    private static SdlGpuDepthStencilState CreateDepthState(bool isSeeThrough)
    {
        return new SdlGpuDepthStencilState
        {
            // Nearer things have a larger depth. CameraPose explains why.
            CompareOperation = SdlGpuCompareOperation.GreaterOrEqual,
            EnableDepthTest = 1,
            EnableDepthWrite = (byte)(isSeeThrough ? 0 : 1),
        };
    }

    /// <summary>Colors are already scaled by their alpha, so they are added to what is left of the picture behind.</summary>
    private static SdlGpuColorTargetBlendState CreateSeeThroughBlending()
    {
        return new SdlGpuColorTargetBlendState
        {
            EnableBlend = 1,
            SourceColorFactor = SdlGpuBlendFactor.One,
            DestinationColorFactor = SdlGpuBlendFactor.OneMinusSourceAlpha,
            ColorOperation = SdlGpuBlendOperation.Add,
            SourceAlphaFactor = SdlGpuBlendFactor.One,
            DestinationAlphaFactor = SdlGpuBlendFactor.OneMinusSourceAlpha,
            AlphaOperation = SdlGpuBlendOperation.Add,
        };
    }
}
