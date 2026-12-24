using System.Numerics;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Works out which way the surface of a mesh faces at each vertex.</summary>
internal static class MeshNormals
{
    private const int CornersPerTriangle = 3;

    /// <summary>Gives one direction for each vertex, all with a length of 1. A vertex that has its own keeps it.</summary>
    public static Vector3[] Find(MeshData data)
    {
        Vector3[] normals = AddTriangles(data);

        for (int index = 0; index < normals.Length; index++)
        {
            normals[index] = Normalize(data.Vertices[index].Normal ?? normals[index]);
        }

        return normals;
    }

    /// <summary>Adds the directions of the triangles that use each vertex. Larger triangles count for more.</summary>
    private static Vector3[] AddTriangles(MeshData data)
    {
        ReadOnlySpan<MeshVertex> vertices = data.Vertices;
        ReadOnlySpan<int> indices = data.Indices;
        Vector3[] sums = new Vector3[vertices.Length];

        for (int first = 0; first < indices.Length; first += CornersPerTriangle)
        {
            Vector3 corner = vertices[indices[first]].Position;

            // The length of a cross product is twice the size of the triangle.
            Vector3 facing = Vector3.Cross(
                vertices[indices[first + 1]].Position - corner,
                vertices[indices[first + 2]].Position - corner);

            sums[indices[first]] += facing;
            sums[indices[first + 1]] += facing;
            sums[indices[first + 2]] += facing;
        }

        return sums;
    }

    private static Vector3 Normalize(Vector3 direction)
    {
        // Dividing by the largest part first keeps tiny and huge triangles inside the range of a float.
        Vector3 parts = Vector3.Abs(direction);
        float largest = MathF.Max(parts.X, MathF.Max(parts.Y, parts.Z));

        // A vertex without a triangle that has a size is never seen, so any direction will do.
        return largest > 0f && float.IsFinite(largest) ? Vector3.Normalize(direction / largest) : Vector3.UnitY;
    }
}
