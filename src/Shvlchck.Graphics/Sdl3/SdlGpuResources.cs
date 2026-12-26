using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Sdl3;

/// <summary>The SDL_GPUTextureFormat values that the engine uses.</summary>
internal enum SdlGpuTextureFormat
{
    Invalid = 0,
    Rgba8 = 4,
    DepthInteger16 = 58,
    DepthFloat32 = 60,
}

/// <summary>SDL_GPUTextureUsageFlags.</summary>
[Flags]
internal enum SdlGpuTextureUsages : uint
{
    Sampler = 1 << 0,
    ColorTarget = 1 << 1,
    DepthStencilTarget = 1 << 2,
}

/// <summary>The SDL_GPUSampleCount values that the engine uses: how many samples a picture keeps for each pixel.</summary>
internal enum SdlGpuSampleCount
{
    One = 0,
    Four = 2,
}

/// <summary>SDL_GPUBufferUsageFlags.</summary>
[Flags]
internal enum SdlGpuBufferUsages : uint
{
    Vertex = 1 << 0,
    Index = 1 << 1,
}

/// <summary>SDL_GPUTransferBufferUsage.</summary>
internal enum SdlGpuTransferBufferUsage
{
    Upload = 0,
    Download = 1,
}

/// <summary>SDL_GPUIndexElementSize.</summary>
internal enum SdlGpuIndexElementSize
{
    SixteenBits = 0,
    ThirtyTwoBits = 1,
}

/// <summary>SDL_GPUFilter, and SDL_GPUSamplerMipmapMode, which has the same values.</summary>
internal enum SdlGpuFilter
{
    Nearest = 0,
    Linear = 1,
}

/// <summary>SDL_GPUSamplerAddressMode: what a texture shows beyond its edges.</summary>
internal enum SdlGpuSamplerAddressMode
{
    Repeat = 0,
    MirroredRepeat = 1,
    ClampToEdge = 2,
}

/// <summary>SDL_GPUTextureCreateInfo.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuTextureCreateInfo
{
    /// <summary>SDL_GPUTextureType, where 0 is an ordinary flat texture.</summary>
    public int Type;

    public SdlGpuTextureFormat Format;
    public SdlGpuTextureUsages Usage;
    public uint Width;
    public uint Height;
    public uint LayerCountOrDepth;
    public uint LevelCount;

    public SdlGpuSampleCount SampleCount;

    public uint Properties;
}

/// <summary>SDL_GPUSamplerCreateInfo.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuSamplerCreateInfo
{
    public SdlGpuFilter MinifyFilter;
    public SdlGpuFilter MagnifyFilter;
    public SdlGpuFilter MipmapMode;
    public SdlGpuSamplerAddressMode AddressModeU;
    public SdlGpuSamplerAddressMode AddressModeV;
    public SdlGpuSamplerAddressMode AddressModeW;
    public float MipLodBias;
    public float MaxAnisotropy;
    public SdlGpuCompareOperation CompareOperation;
    public float MinLod;
    public float MaxLod;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableAnisotropy;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte EnableCompare;

    public byte Padding1;
    public byte Padding2;
    public uint Properties;
}

/// <summary>SDL_GPUBufferCreateInfo.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuBufferCreateInfo
{
    public SdlGpuBufferUsages Usage;
    public uint Size;
    public uint Properties;
}

/// <summary>SDL_GPUTransferBufferCreateInfo.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlGpuTransferBufferCreateInfo
{
    public SdlGpuTransferBufferUsage Usage;
    public uint Size;
    public uint Properties;
}

/// <summary>SDL_GPUTextureTransferInfo: where the pixels are in a transfer buffer.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuTextureTransferInfo
{
    public SdlGpuTransferBuffer* TransferBuffer;
    public uint Offset;

    /// <summary>0 means that the rows follow each other without a gap.</summary>
    public uint PixelsPerRow;

    /// <summary>0 means that the layers follow each other without a gap.</summary>
    public uint RowsPerLayer;
}

/// <summary>SDL_GPUTransferBufferLocation.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuTransferBufferLocation
{
    public SdlGpuTransferBuffer* TransferBuffer;
    public uint Offset;
}

/// <summary>SDL_GPUTextureRegion.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuTextureRegion
{
    public SdlGpuTexture* Texture;
    public uint MipLevel;
    public uint Layer;
    public uint X;
    public uint Y;
    public uint Z;
    public uint Width;
    public uint Height;
    public uint Depth;
}

/// <summary>SDL_GPUBufferRegion.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuBufferRegion
{
    public SdlGpuBuffer* Buffer;
    public uint Offset;
    public uint Size;
}

/// <summary>SDL_GPUBufferBinding.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuBufferBinding
{
    public SdlGpuBuffer* Buffer;
    public uint Offset;
}

/// <summary>SDL_GPUTextureSamplerBinding.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuTextureSamplerBinding
{
    public SdlGpuTexture* Texture;
    public SdlGpuSampler* Sampler;
}
