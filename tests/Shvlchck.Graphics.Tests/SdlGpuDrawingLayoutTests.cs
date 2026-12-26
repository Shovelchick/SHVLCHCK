using System.Reflection;
using System.Runtime.InteropServices;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Tests;

/// <summary>
/// Compares our drawing structures with SDL 3.4.22 on a 64-bit system. The numbers were printed by a C program that was
/// compiled with SDL's own SDL_gpu.h.
/// </summary>
public sealed class SdlGpuDrawingLayoutTests
{
    /// <summary>Each structure, its size in bytes, and every field with its offset.</summary>
    public static TheoryData<Type, int, string> Structures => new()
    {
        { typeof(SdlGpuTextureCreateInfo), 36, "Type 0, Format 4, Usage 8, Width 12, Height 16, LayerCountOrDepth 20, LevelCount 24, SampleCount 28, Properties 32" },
        { typeof(SdlGpuSamplerCreateInfo), 52, "MinifyFilter 0, MagnifyFilter 4, MipmapMode 8, AddressModeU 12, AddressModeV 16, AddressModeW 20, MipLodBias 24, MaxAnisotropy 28, CompareOperation 32, MinLod 36, MaxLod 40, EnableAnisotropy 44, EnableCompare 45, Padding1 46, Padding2 47, Properties 48" },
        { typeof(SdlGpuBufferCreateInfo), 12, "Usage 0, Size 4, Properties 8" },
        { typeof(SdlGpuTransferBufferCreateInfo), 12, "Usage 0, Size 4, Properties 8" },
        { typeof(SdlGpuTextureTransferInfo), 24, "TransferBuffer 0, Offset 8, PixelsPerRow 12, RowsPerLayer 16" },
        { typeof(SdlGpuTransferBufferLocation), 16, "TransferBuffer 0, Offset 8" },
        { typeof(SdlGpuTextureRegion), 40, "Texture 0, MipLevel 8, Layer 12, X 16, Y 20, Z 24, Width 28, Height 32, Depth 36" },
        { typeof(SdlGpuBufferRegion), 16, "Buffer 0, Offset 8, Size 12" },
        { typeof(SdlGpuBufferBinding), 16, "Buffer 0, Offset 8" },
        { typeof(SdlGpuTextureSamplerBinding), 16, "Texture 0, Sampler 8" },
        { typeof(SdlGpuShaderCreateInfo), 56, "CodeSize 0, Code 8, EntryPoint 16, Format 24, Stage 28, SamplerCount 32, StorageTextureCount 36, StorageBufferCount 40, UniformBufferCount 44, Properties 48" },
        { typeof(SdlGpuVertexBufferDescription), 16, "Slot 0, Pitch 4, InputRate 8, InstanceStepRate 12" },
        { typeof(SdlGpuVertexAttribute), 16, "Location 0, BufferSlot 4, Format 8, Offset 12" },
        { typeof(SdlGpuVertexInputState), 32, "VertexBufferDescriptions 0, VertexBufferCount 8, VertexAttributes 16, VertexAttributeCount 24" },
        { typeof(SdlGpuRasterizerState), 28, "FillMode 0, CullMode 4, FrontFace 8, DepthBiasConstantFactor 12, DepthBiasClamp 16, DepthBiasSlopeFactor 20, EnableDepthBias 24, EnableDepthClip 25, Padding1 26, Padding2 27" },
        { typeof(SdlGpuMultisampleState), 12, "SampleCount 0, SampleMask 4, EnableMask 8, EnableAlphaToCoverage 9, Padding2 10, Padding3 11" },
        { typeof(SdlGpuStencilOperationState), 16, "FailOperation 0, PassOperation 4, DepthFailOperation 8, CompareOperation 12" },
        { typeof(SdlGpuDepthStencilState), 44, "CompareOperation 0, BackStencilState 4, FrontStencilState 20, CompareMask 36, WriteMask 37, EnableDepthTest 38, EnableDepthWrite 39, EnableStencilTest 40, Padding1 41, Padding2 42, Padding3 43" },
        { typeof(SdlGpuColorTargetBlendState), 32, "SourceColorFactor 0, DestinationColorFactor 4, ColorOperation 8, SourceAlphaFactor 12, DestinationAlphaFactor 16, AlphaOperation 20, ColorWriteMask 24, EnableBlend 25, EnableColorWriteMask 26, Padding1 27, Padding2 28" },
        { typeof(SdlGpuColorTargetDescription), 36, "Format 0, BlendState 4" },
        { typeof(SdlGpuPipelineTargetInfo), 24, "ColorTargetDescriptions 0, ColorTargetCount 8, DepthStencilFormat 12, HasDepthStencilTarget 16, Padding1 17, Padding2 18, Padding3 19" },
        { typeof(SdlGpuPipelineCreateInfo), 168, "VertexShader 0, FragmentShader 8, VertexInputState 16, PrimitiveType 48, RasterizerState 52, MultisampleState 80, DepthStencilState 92, TargetInfo 136, Properties 160" },
        { typeof(SdlGpuDepthStencilTargetInfo), 32, "Texture 0, ClearDepth 8, LoadOperation 12, StoreOperation 16, StencilLoadOperation 20, StencilStoreOperation 24, Cycle 28, ClearStencil 29, MipLevel 30, Layer 31" },
    };

    [Theory]
    [MemberData(nameof(Structures))]
    public void StructuresMatchSdl(Type structure, int expectedSize, string expectedFields)
    {
        IEnumerable<string> actualFields = structure
            .GetFields(BindingFlags.Public | BindingFlags.Instance)
            .Select(field => $"{field.Name} {Marshal.OffsetOf(structure, field.Name)}");

        Assert.Equal(expectedSize, Marshal.SizeOf(structure));
        Assert.Equal(expectedFields, string.Join(", ", actualFields));
    }

    [Theory]
    [InlineData(SdlGpuTextureFormat.Rgba8, 4)]
    [InlineData(SdlGpuTextureFormat.DepthInteger16, 58)]
    [InlineData(SdlGpuTextureFormat.DepthFloat32, 60)]
    [InlineData(SdlGpuSampleCount.One, 0)]
    [InlineData(SdlGpuSampleCount.Four, 2)]
    [InlineData(SdlGpuStoreOperation.Resolve, 2)]
    [InlineData(SdlGpuVertexElementFormat.UnsignedInteger1, 5)]
    [InlineData(SdlGpuVertexElementFormat.Float1, 9)]
    [InlineData(SdlGpuVertexElementFormat.Float2, 10)]
    [InlineData(SdlGpuVertexElementFormat.Float3, 11)]
    [InlineData(SdlGpuVertexElementFormat.Float4, 12)]
    [InlineData(SdlGpuVertexElementFormat.NormalizedByte4, 20)]
    [InlineData(SdlGpuCompareOperation.GreaterOrEqual, 7)]
    [InlineData(SdlGpuBlendFactor.One, 2)]
    [InlineData(SdlGpuBlendFactor.OneMinusSourceAlpha, 8)]
    [InlineData(SdlGpuBlendOperation.Add, 1)]
    [InlineData(SdlGpuCullMode.None, 0)]
    [InlineData(SdlGpuCullMode.Back, 2)]
    [InlineData(SdlGpuPrimitiveType.TriangleStrip, 1)]
    [InlineData(SdlGpuSamplerAddressMode.Repeat, 0)]
    [InlineData(SdlGpuSamplerAddressMode.ClampToEdge, 2)]
    public void ConstantsMatchSdl(object constant, int expectedValue)
    {
        Assert.Equal(expectedValue, Convert.ToInt32(constant));
        Assert.Equal(sizeof(int), Marshal.SizeOf(Enum.GetUnderlyingType(constant.GetType())));
    }
}
