using System.Numerics;
using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>
/// One mesh vertex in the form that Mesh.vert.hlsl and LitMesh.vert.hlsl read. The fields are in the same order there. Only
/// the lit one reads the normal.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct GpuMeshVertex
{
    public Vector3 Position;
    public Vector2 TextureCoordinates;
    public PackedColor Color;
    public Vector3 Normal;

    /// <param name="vertex">The vertex.</param>
    /// <param name="normal">Which way the surface faces there, also when the vertex does not say it.</param>
    public static GpuMeshVertex From(in MeshVertex vertex, Vector3 normal)
    {
        return new GpuMeshVertex
        {
            Position = vertex.Position,
            TextureCoordinates = vertex.TextureCoordinates,
            Color = PackedColor.From(vertex.Color),
            Normal = normal,
        };
    }
}
