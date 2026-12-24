using System.Runtime.InteropServices;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Sdl3;

/// <summary>SDL_FColor.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SdlFColor
{
    public float Red;
    public float Green;
    public float Blue;
    public float Alpha;

    /// <summary>Scales the color by its alpha, which is what the blending expects of the picture behind.</summary>
    public static SdlFColor FromPremultiplied(Color color)
    {
        return new SdlFColor
        {
            Red = color.Red * color.Alpha,
            Green = color.Green * color.Alpha,
            Blue = color.Blue * color.Alpha,
            Alpha = color.Alpha,
        };
    }
}

/// <summary>SDL_GPULoadOp: what happens to a picture's old contents when drawing starts.</summary>
internal enum SdlGpuLoadOperation
{
    Load = 0,
    Clear = 1,
    DoNotCare = 2,
}

/// <summary>SDL_GPUStoreOp: what happens to the drawn picture when drawing ends.</summary>
internal enum SdlGpuStoreOperation
{
    Store = 0,
    DoNotCare = 1,
    Resolve = 2,
    ResolveAndStore = 3,
}

/// <summary>SDL_GPUColorTargetInfo: the picture to draw into.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuColorTargetInfo
{
    public SdlGpuTexture* Texture;
    public uint MipLevel;
    public uint LayerOrDepthPlane;
    public SdlFColor ClearColor;
    public SdlGpuLoadOperation LoadOperation;
    public SdlGpuStoreOperation StoreOperation;
    public SdlGpuTexture* ResolveTexture;
    public uint ResolveMipLevel;
    public uint ResolveLayer;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte Cycle;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte CycleResolveTexture;

    public byte Padding1;
    public byte Padding2;
}
