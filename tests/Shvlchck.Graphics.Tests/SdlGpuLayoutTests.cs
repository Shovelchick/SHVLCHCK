using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Shvlchck.Core;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Tests;

/// <summary>Compares our structures with SDL_gpu.h and SDL_pixels.h from SDL 3.4.22, on a 64-bit system.</summary>
public sealed class SdlGpuLayoutTests
{
    [Fact]
    public void StructuresAreAsLargeAsInSdl()
    {
        Assert.Equal(16, Unsafe.SizeOf<SdlFColor>());
        Assert.Equal(64, Unsafe.SizeOf<SdlGpuColorTargetInfo>());
    }

    [Theory]
    [InlineData(nameof(SdlFColor.Red), 0)]
    [InlineData(nameof(SdlFColor.Green), 4)]
    [InlineData(nameof(SdlFColor.Blue), 8)]
    [InlineData(nameof(SdlFColor.Alpha), 12)]
    public void ColorFieldsAreWhereSdlPutsThem(string fieldName, int expectedOffset)
    {
        Assert.Equal(expectedOffset, (int)Marshal.OffsetOf<SdlFColor>(fieldName));
    }

    [Theory]
    [InlineData(nameof(SdlGpuColorTargetInfo.Texture), 0)]
    [InlineData(nameof(SdlGpuColorTargetInfo.MipLevel), 8)]
    [InlineData(nameof(SdlGpuColorTargetInfo.LayerOrDepthPlane), 12)]
    [InlineData(nameof(SdlGpuColorTargetInfo.ClearColor), 16)]
    [InlineData(nameof(SdlGpuColorTargetInfo.LoadOperation), 32)]
    [InlineData(nameof(SdlGpuColorTargetInfo.StoreOperation), 36)]
    [InlineData(nameof(SdlGpuColorTargetInfo.ResolveTexture), 40)]
    [InlineData(nameof(SdlGpuColorTargetInfo.ResolveMipLevel), 48)]
    [InlineData(nameof(SdlGpuColorTargetInfo.ResolveLayer), 52)]
    [InlineData(nameof(SdlGpuColorTargetInfo.Cycle), 56)]
    [InlineData(nameof(SdlGpuColorTargetInfo.CycleResolveTexture), 57)]
    [InlineData(nameof(SdlGpuColorTargetInfo.Padding1), 58)]
    [InlineData(nameof(SdlGpuColorTargetInfo.Padding2), 59)]
    public void ColorTargetFieldsAreWhereSdlPutsThem(string fieldName, int expectedOffset)
    {
        Assert.Equal(expectedOffset, (int)Marshal.OffsetOf<SdlGpuColorTargetInfo>(fieldName));
    }

    [Fact]
    public void EnumsAreAsWideAsInSdl()
    {
        Assert.Equal(4, Unsafe.SizeOf<SdlGpuLoadOperation>());
        Assert.Equal(4, Unsafe.SizeOf<SdlGpuStoreOperation>());
        Assert.Equal(4, Unsafe.SizeOf<SdlGpuShaderFormats>());
    }

    [Fact]
    public void ColorsKeepTheirPartsInOrder()
    {
        SdlFColor converted = SdlFColor.FromPremultiplied(new Color(0.1f, 0.2f, 0.3f, 1f));

        Assert.Equal(0.1f, converted.Red);
        Assert.Equal(0.2f, converted.Green);
        Assert.Equal(0.3f, converted.Blue);
        Assert.Equal(1f, converted.Alpha);
    }
}
