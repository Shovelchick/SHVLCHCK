using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Sdl3;

/// <summary>SDL_GPUShaderStage.</summary>
internal enum SdlGpuShaderStage
{
    Vertex = 0,
    Fragment = 1,
}

/// <summary>SDL_GPUPrimitiveType.</summary>
internal enum SdlGpuPrimitiveType
{
    TriangleList = 0,
    TriangleStrip = 1,
}

/// <summary>The SDL_GPUVertexElementFormat values that the engine uses.</summary>
internal enum SdlGpuVertexElementFormat
{
    /// <summary>A whole number without a sign.</summary>
    UnsignedInteger1 = 5,

    Float1 = 9,
    Float2 = 10,
    Float3 = 11,
    Float4 = 12,

    /// <summary>Four bytes that the shader sees as numbers from 0 to 1.</summary>
    NormalizedByte4 = 20,
}

/// <summary>SDL_GPUVertexInputRate.</summary>
internal enum SdlGpuVertexInputRate
{
    Vertex = 0,
    Instance = 1,
}

/// <summary>SDL_GPUCullMode: which side of a triangle is not drawn.</summary>
internal enum SdlGpuCullMode
{
    None = 0,
    Front = 1,
    Back = 2,
}

/// <summary>The SDL_GPUCompareOp values that the engine uses.</summary>
internal enum SdlGpuCompareOperation
{
    Invalid = 0,
    GreaterOrEqual = 7,
}

/// <summary>The SDL_GPUBlendFactor values that the engine uses.</summary>
internal enum SdlGpuBlendFactor
{
    Invalid = 0,
    One = 2,
    OneMinusSourceAlpha = 8,
}

/// <summary>The SDL_GPUBlendOp values that the engine uses.</summary>
internal enum SdlGpuBlendOperation
{
    Invalid = 0,
    Add = 1,
}

/// <summary>SDL_GPUShaderCreateInfo.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuShaderCreateInfo
{
    public nuint CodeSize;
    public byte* Code;

    /// <summary>UTF-8 text that ends with a zero.</summary>
    public byte* EntryPoint;

    public SdlGpuShaderFormats Format;
    public SdlGpuShaderStage Stage;
    public uint SamplerCount;
    public uint StorageTextureCount;
    public uint StorageBufferCount;
    public uint UniformBufferCount;
    public uint Properties;
}

/// <summary>SDL_GPUVertexBufferDescription.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuVertexBufferDescription
{
    public uint Slot;
    public uint Pitch;
    public SdlGpuVertexInputRate InputRate;
    public uint InstanceStepRate;
}

/// <summary>SDL_GPUVertexAttribute.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuVertexAttribute
{
    public uint Location;
    public uint BufferSlot;
    public SdlGpuVertexElementFormat Format;
    public uint Offset;
}

/// <summary>SDL_GPUVertexInputState.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuVertexInputState
{
    public SdlGpuVertexBufferDescription* VertexBufferDescriptions;
    public uint VertexBufferCount;
    public SdlGpuVertexAttribute* VertexAttributes;
    public uint VertexAttributeCount;
}

/// <summary>SDL_GPURasterizerState.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuRasterizerState
{
    /// <summary>SDL_GPUFillMode, where 0 fills the triangles.</summary>
    public int FillMode;

    public SdlGpuCullMode CullMode;

    /// <summary>SDL_GPUFrontFace, where 0 means that the corners of a front face run counterclockwise.</summary>
    public int FrontFace;

    public float DepthBiasConstantFactor;
    public float DepthBiasClamp;
    public float DepthBiasSlopeFactor;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableDepthBias;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableDepthClip;

    public byte Padding1;
    public byte Padding2;
}

/// <summary>SDL_GPUMultisampleState. All zeros means one sample for each pixel.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuMultisampleState
{
    public SdlGpuSampleCount SampleCount;
    public uint SampleMask;
    public byte EnableMask;
    public byte EnableAlphaToCoverage;
    public byte Padding2;
    public byte Padding3;
}

/// <summary>SDL_GPUStencilOpState. The engine does not use stencils, so it is always zeros.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuStencilOperationState
{
    public int FailOperation;
    public int PassOperation;
    public int DepthFailOperation;
    public SdlGpuCompareOperation CompareOperation;
}

/// <summary>SDL_GPUDepthStencilState.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuDepthStencilState
{
    public SdlGpuCompareOperation CompareOperation;
    public SdlGpuStencilOperationState BackStencilState;
    public SdlGpuStencilOperationState FrontStencilState;
    public byte CompareMask;
    public byte WriteMask;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableDepthTest;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableDepthWrite;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableStencilTest;

    public byte Padding1;
    public byte Padding2;
    public byte Padding3;
}

/// <summary>SDL_GPUColorTargetBlendState.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuColorTargetBlendState
{
    public SdlGpuBlendFactor SourceColorFactor;
    public SdlGpuBlendFactor DestinationColorFactor;
    public SdlGpuBlendOperation ColorOperation;
    public SdlGpuBlendFactor SourceAlphaFactor;
    public SdlGpuBlendFactor DestinationAlphaFactor;
    public SdlGpuBlendOperation AlphaOperation;
    public byte ColorWriteMask;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableBlend;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableColorWriteMask;

    public byte Padding1;
    public byte Padding2;
}

/// <summary>SDL_GPUColorTargetDescription.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuColorTargetDescription
{
    public SdlGpuTextureFormat Format;
    public SdlGpuColorTargetBlendState BlendState;
}

/// <summary>SDL_GPUGraphicsPipelineTargetInfo.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuPipelineTargetInfo
{
    public SdlGpuColorTargetDescription* ColorTargetDescriptions;
    public uint ColorTargetCount;
    public SdlGpuTextureFormat DepthStencilFormat;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte HasDepthStencilTarget;

    public byte Padding1;
    public byte Padding2;
    public byte Padding3;
}

/// <summary>SDL_GPUGraphicsPipelineCreateInfo.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuPipelineCreateInfo
{
    public SdlGpuShader* VertexShader;
    public SdlGpuShader* FragmentShader;
    public SdlGpuVertexInputState VertexInputState;
    public SdlGpuPrimitiveType PrimitiveType;
    public SdlGpuRasterizerState RasterizerState;
    public SdlGpuMultisampleState MultisampleState;
    public SdlGpuDepthStencilState DepthStencilState;
    public SdlGpuPipelineTargetInfo TargetInfo;
    public uint Properties;
}
