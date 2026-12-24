using System.Numerics;
using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>
/// What everything in a picture shares, for Sprite.vert.hlsl. The fields are in the same order there. The shaders of meshes read
/// only the matrix.
/// </summary>
/// <remarks>The parts for each <see cref="SpriteFacing"/> are in the order of its values.</remarks>
[StructLayout(LayoutKind.Sequential)]
internal struct SceneUniforms
{
    public Matrix4x4 WorldToClip;
    public Vector4 RightOfFront;
    public Vector4 RightOfCamera;
    public Vector4 RightOfUpright;
    public Vector4 UpOfFront;
    public Vector4 UpOfCamera;
    public Vector4 UpOfUpright;

    /// <summary>For the picture that the player sees.</summary>
    /// <param name="camera">The camera.</param>
    /// <param name="aspectRatio">The shape of the picture.</param>
    public static SceneUniforms ForCamera(in CameraPose camera, float aspectRatio)
    {
        return new SceneUniforms
        {
            WorldToClip = camera.GetWorldToClip(aspectRatio),
            RightOfFront = Vector4.UnitX,
            RightOfCamera = new Vector4(camera.Right, 0f),
            RightOfUpright = new Vector4(UprightAxis.FindRight(camera.Forward), 0f),
            UpOfFront = Vector4.UnitY,
            UpOfCamera = new Vector4(camera.Up, 0f),
            UpOfUpright = Vector4.UnitY,
        };
    }

    /// <summary>For the shadow map.</summary>
    /// <remarks>
    /// Upright sprites stand broadside to the light here, so that a shadow keeps its shape while the camera turns. The others have
    /// no width and no height, so they throw no shadow.
    /// </remarks>
    public static SceneUniforms ForShadows(in ShadowPose shadow)
    {
        return new SceneUniforms
        {
            WorldToClip = shadow.WorldToShadow,
            RightOfUpright = new Vector4(UprightAxis.FindRight(shadow.Direction), 0f),
            UpOfUpright = Vector4.UnitY,
        };
    }
}
