using System.Numerics;
using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>One mesh vertex in the form that Mesh.vert.hlsl reads. The fields are in the same order there.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct GpuMeshVertex
{
    public Vector3 Position;
    public Vector2 TextureCoordinates;
    public PackedColor Color;

    public static GpuMeshVertex From(in MeshVertex vertex)
    {
        return new GpuMeshVertex
        {
            Position = vertex.Position,
            TextureCoordinates = vertex.TextureCoordinates,
            Color = PackedColor.From(vertex.Color),
        };
    }
}
