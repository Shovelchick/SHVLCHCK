using System.Runtime.InteropServices;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Prepares the graphics card for one way of drawing. Release a pipeline when nothing draws with it anymore.</summary>
internal static unsafe class PipelineFactory
{
    /// <summary>Makes a pipeline for a buffer of <see cref="SpriteInstance"/>.</summary>
    public static SdlGpuPipeline* CreateForSprites(GraphicsDevice device, in PipelineSettings settings)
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
            Attribute<SpriteInstance>(5, nameof(SpriteInstance.Facing), SdlGpuVertexElementFormat.UnsignedInteger1),
        ];

        return Create(device, settings, SdlGpuPrimitiveType.TriangleStrip, buffer, attributes);
    }

    /// <summary>Makes a pipeline for a buffer of <see cref="GpuMeshVertex"/>.</summary>
    public static SdlGpuPipeline* CreateForMeshes(GraphicsDevice device, in PipelineSettings settings)
    {
        SdlGpuVertexBufferDescription buffer = new()
        {
            Pitch = (uint)sizeof(GpuMeshVertex),
            InputRate = SdlGpuVertexInputRate.Vertex,
        };

        // A shader does not have to read all of them.
        ReadOnlySpan<SdlGpuVertexAttribute> attributes =
        [
            Attribute<GpuMeshVertex>(0, nameof(GpuMeshVertex.Position), SdlGpuVertexElementFormat.Float3),
            Attribute<GpuMeshVertex>(1, nameof(GpuMeshVertex.TextureCoordinates), SdlGpuVertexElementFormat.Float2),
            Attribute<GpuMeshVertex>(2, nameof(GpuMeshVertex.Color), SdlGpuVertexElementFormat.NormalizedByte4),
            Attribute<GpuMeshVertex>(3, nameof(GpuMeshVertex.Normal), SdlGpuVertexElementFormat.Float3),
        ];

        return Create(device, settings, SdlGpuPrimitiveType.TriangleList, buffer, attributes);
    }

    private static SdlGpuPipeline* Create(
        GraphicsDevice device,
        in PipelineSettings settings,
        SdlGpuPrimitiveType primitiveType,
        SdlGpuVertexBufferDescription buffer,
        ReadOnlySpan<SdlGpuVertexAttribute> attributes)
    {
        SdlGpuColorTargetDescription colorTarget = new()
        {
            Format = settings.ColorFormat ?? SdlGpuTextureFormat.Invalid,
            BlendState = settings.IsSeeThrough ? CreateSeeThroughBlending() : default,
        };

        SdlGpuShader* vertexShader = null;
        SdlGpuShader* fragmentShader = null;

        try
        {
            vertexShader = ShaderLoader.Load(
                device,
                settings.VertexShader + ".vert",
                SdlGpuShaderStage.Vertex,
                samplerCount: 0,
                settings.VertexUniformBufferCount);
            fragmentShader = ShaderLoader.Load(
                device,
                settings.FragmentShader + ".frag",
                SdlGpuShaderStage.Fragment,
                settings.SamplerCount,
                settings.FragmentUniformBufferCount);

            fixed (SdlGpuVertexAttribute* firstAttribute = attributes)
            {
                SdlGpuPipelineCreateInfo createInfo = new()
                {
                    VertexShader = vertexShader,
                    FragmentShader = fragmentShader,
                    VertexInputState = new SdlGpuVertexInputState
                    {
                        VertexBufferDescriptions = &buffer,
                        VertexBufferCount = 1,
                        VertexAttributes = firstAttribute,
                        VertexAttributeCount = (uint)attributes.Length,
                    },
                    PrimitiveType = primitiveType,
                    RasterizerState = new SdlGpuRasterizerState
                    {
                        CullMode = settings.HidesBacks ? SdlGpuCullMode.Back : SdlGpuCullMode.None,
                        EnableDepthClip = (byte)(settings.KeepsWhatIsOutOfReach ? 0 : 1),
                    },
                    MultisampleState = new SdlGpuMultisampleState { SampleCount = settings.SampleCount },
                    DepthStencilState = CreateDepthState(settings.IsSeeThrough),
                    TargetInfo = new SdlGpuPipelineTargetInfo
                    {
                        ColorTargetDescriptions = &colorTarget,
                        ColorTargetCount = settings.ColorFormat is null ? 0u : 1u,
                        DepthStencilFormat = settings.DepthFormat,
                        HasDepthStencilTarget = 1,
                    },
                };

                SdlGpuPipeline* pipeline = SdlGpu.CreatePipeline(device.Handle, in createInfo);
                SdlGpuError.ThrowIfNull(
                    pipeline, $"Could not prepare the graphics card for '{settings.FragmentShader}'.");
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
