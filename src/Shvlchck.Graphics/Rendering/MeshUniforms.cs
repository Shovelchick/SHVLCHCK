using System.Numerics;
using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>
/// The place and color of one mesh for Mesh.vert.hlsl and LitMesh.vert.hlsl. The fields are in the same order there. The first
/// one reads only the start.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct MeshUniforms
{
    public Matrix4x4 MeshToWorld;

    /// <summary>Red, green, blue and alpha.</summary>
    public Vector4 Tint;

    /// <summary>Turns the direction that a surface faces. The result can have any length.</summary>
    public Matrix4x4 NormalToWorld;

    public static MeshUniforms From(in MeshInstance mesh)
    {
        Matrix4x4 rotation = Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(mesh.Rotation));

        return new MeshUniforms
        {
            MeshToWorld = Matrix4x4.CreateScale(mesh.Scale) * rotation * Matrix4x4.CreateTranslation(mesh.Position),
            Tint = new Vector4(mesh.Tint.Red, mesh.Tint.Green, mesh.Tint.Blue, mesh.Tint.Alpha),
            NormalToWorld = Matrix4x4.CreateScale(GetNormalScale(mesh.Scale)) * rotation,
        };
    }

    /// <summary>
    /// A shape that gets wider has flatter slopes, so directions scale the other way round. Multiplying the other two parts gives
    /// the same direction as dividing by this one, and also works for a mesh that is flattened to 0.
    /// </summary>
    private static Vector3 GetNormalScale(Vector3 scale)
    {
        return new Vector3(scale.Y * scale.Z, scale.X * scale.Z, scale.X * scale.Y);
    }
}
