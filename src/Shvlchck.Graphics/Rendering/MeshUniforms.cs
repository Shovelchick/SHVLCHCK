using System.Numerics;
using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>The place and color of one mesh for Mesh.vert.hlsl. The fields are in the same order there.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct MeshUniforms
{
    public Matrix4x4 MeshToWorld;

    /// <summary>Red, green, blue and alpha.</summary>
    public Vector4 Tint;

    public static MeshUniforms From(in MeshInstance mesh)
    {
        return new MeshUniforms
        {
            MeshToWorld = Matrix4x4.CreateScale(mesh.Scale)
                * Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(mesh.Rotation))
                * Matrix4x4.CreateTranslation(mesh.Position),
            Tint = new Vector4(mesh.Tint.Red, mesh.Tint.Green, mesh.Tint.Blue, mesh.Tint.Alpha),
        };
    }
}
