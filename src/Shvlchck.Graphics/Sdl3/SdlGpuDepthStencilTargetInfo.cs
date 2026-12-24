using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Sdl3;

/// <summary>SDL_GPUDepthStencilTargetInfo: the depth buffer to use while drawing.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SdlGpuDepthStencilTargetInfo
{
    public SdlGpuTexture* Texture;
    public float ClearDepth;
    public SdlGpuLoadOperation LoadOperation;
    public SdlGpuStoreOperation StoreOperation;
    public SdlGpuLoadOperation StencilLoadOperation;
    public SdlGpuStoreOperation StencilStoreOperation;

    /// <summary>A C bool, where 0 is false.</summary>
    public byte Cycle;

    public byte ClearStencil;
    public byte MipLevel;
    public byte Layer;
}
