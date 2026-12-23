using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>The shape of a mesh in ordinary memory. Make a <see cref="Mesh"/> from it to draw it.</summary>
public sealed class MeshData
{
    private const int CornersPerTriangle = 3;

    private readonly MeshVertex[] vertices;
    private readonly int[] indices;

    /// <summary>Creates a shape from triangles.</summary>
    /// <param name="vertices">The corners. Triangles can share them.</param>
    /// <param name="indices">
    /// Three numbers for each triangle, which say which vertices are its corners. Seen from the front they run
    /// counterclockwise. The back of a triangle is not drawn.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when there are no triangles, a triangle is not complete, a triangle uses a vertex that does not exist, or a
    /// vertex has a number that is not finite.
    /// </exception>
    public MeshData(ReadOnlySpan<MeshVertex> vertices, ReadOnlySpan<int> indices)
    {
        CheckVertices(vertices);
        CheckIndices(indices, vertices.Length);

        this.vertices = vertices.ToArray();
        this.indices = indices.ToArray();
    }

    /// <summary>Gets the corners.</summary>
    public ReadOnlySpan<MeshVertex> Vertices => vertices;

    /// <summary>Gets three numbers for each triangle, which say which vertices are its corners.</summary>
    public ReadOnlySpan<int> Indices => indices;

    /// <summary>Creates a white box around the center, with the whole texture on every side.</summary>
    /// <remarks>
    /// Each side has its own four vertices, so sides can have different colors. The sides come in this order: front
    /// (positive Z), back, right (positive X), left, top (positive Y), bottom.
    /// </remarks>
    /// <param name="size">The width (X), height (Y) and depth (Z).</param>
    /// <returns>The box.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when a part of <paramref name="size"/> is not an ordinary number above 0.
    /// </exception>
    public static MeshData CreateBox(Vector3 size)
    {
        NumberCheck.ThrowIfNotAboveZero(size.X, nameof(size));
        NumberCheck.ThrowIfNotAboveZero(size.Y, nameof(size));
        NumberCheck.ThrowIfNotAboveZero(size.Z, nameof(size));

        // Where each side faces, and which way its picture points right.
        (Vector3 Outward, Vector3 Right)[] sides =
        [
            (Vector3.UnitZ, Vector3.UnitX),
            (-Vector3.UnitZ, -Vector3.UnitX),
            (Vector3.UnitX, -Vector3.UnitZ),
            (-Vector3.UnitX, Vector3.UnitZ),
            (Vector3.UnitY, Vector3.UnitX),
            (-Vector3.UnitY, Vector3.UnitX),
        ];

        List<MeshVertex> vertices = [];
        List<int> indices = [];

        foreach ((Vector3 outward, Vector3 right) in sides)
        {
            Vector3 up = Vector3.Cross(outward, right);
            int first = vertices.Count;

            vertices.Add(CreateBoxCorner(outward - right - up, size, new Vector2(0f, 1f)));
            vertices.Add(CreateBoxCorner(outward + right - up, size, new Vector2(1f, 1f)));
            vertices.Add(CreateBoxCorner(outward + right + up, size, new Vector2(1f, 0f)));
            vertices.Add(CreateBoxCorner(outward - right + up, size, new Vector2(0f, 0f)));
            indices.AddRange([first, first + 1, first + 2, first, first + 2, first + 3]);
        }

        return new MeshData([.. vertices], [.. indices]);
    }

    /// <summary>Places a corner whose parts are all 1 or -1 on a box of the given size.</summary>
    private static MeshVertex CreateBoxCorner(Vector3 corner, Vector3 size, Vector2 textureCoordinates)
    {
        return new MeshVertex(corner * size / 2f, textureCoordinates, Color.White);
    }

    private static void CheckVertices(ReadOnlySpan<MeshVertex> vertices)
    {
        foreach (MeshVertex vertex in vertices)
        {
            NumberCheck.ThrowIfNotFinite(vertex.Position, nameof(vertices));
            NumberCheck.ThrowIfNotFinite(vertex.TextureCoordinates, nameof(vertices));
        }
    }

    private static void CheckIndices(ReadOnlySpan<int> indices, int vertexCount)
    {
        if (indices.IsEmpty || indices.Length % CornersPerTriangle != 0)
        {
            throw new ArgumentException(
                $"There are {indices.Length} indices, but there must be {CornersPerTriangle} for each triangle and at "
                    + "least one triangle.",
                nameof(indices));
        }

        foreach (int index in indices)
        {
            if (index < 0 || index >= vertexCount)
            {
                throw new ArgumentException(
                    $"A triangle uses vertex {index}, but the vertices are numbered from 0 to {vertexCount - 1}.",
                    nameof(indices));
            }
        }
    }
}
