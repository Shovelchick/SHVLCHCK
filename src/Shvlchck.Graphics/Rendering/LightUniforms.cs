using System.Numerics;
using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>The light on a picture for LitMesh.frag.hlsl. The fields are in the same order there.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct LightUniforms
{
    public Matrix4x4 WorldToShadow;

    /// <summary>The direction to the light, which is against the way that it travels.</summary>
    public Vector3 TowardLight;

    /// <summary>How much of the world one pixel of the shadow map covers.</summary>
    public float ShadowPixelSize;

    public Vector3 DirectLight;

    /// <summary>The graphics card wants each group of four numbers to be complete.</summary>
    public float Unused1;

    public Vector3 AmbientLight;
    public float Unused2;

    public static LightUniforms From(in LightPose light, in ShadowPose shadow)
    {
        return new LightUniforms
        {
            WorldToShadow = shadow.WorldToShadow,
            TowardLight = -light.Direction,
            ShadowPixelSize = shadow.PixelSize,
            DirectLight = light.DirectLight,
            AmbientLight = light.AmbientLight,
        };
    }
}
