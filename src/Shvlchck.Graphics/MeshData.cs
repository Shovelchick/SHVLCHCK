using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>The shape of a mesh in ordinary memory. Make a <see cref="Mesh"/> from it to draw it.</summary>
public sealed class MeshData
{
    private const int CornersPerTriangle = 3;
    private const int FewestBallSides = 4;
    private const int MostBallSides = 256;

    private readonly MeshVertex[] vertices;
    private readonly int[] indices;

    /// <summary>Creates a shape from triangles.</summary>
    /// <param name="vertices">The corners. Triangles can share them.</param>
    /// <param name="indices">
    /// Three numbers for each triangle, which say which vertices are its corners. Seen from the front they run
    /// counterclockwise. The back of a triangle is not drawn.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when there are no triangles, a triangle is not complete, a triangle uses a vertex that does not exist, a vertex
    /// has a number that is not finite, or a vertex has a normal that points nowhere.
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

    /// <summary>Creates a white ball around the center, with the texture wrapped around it once, like a map around a globe.</summary>
    /// <remarks>
    /// The top edge of the texture is at the top of the ball (positive Y) and its bottom edge at the bottom, so both are
    /// squeezed into a point. The middle of the texture is at the front (positive Z). The left and right edges meet at the back.
    /// </remarks>
    /// <param name="radius">The distance from the center to the surface.</param>
    /// <param name="sides">
    /// How many flat pieces go around the ball, from 4 to 256. It has half as many from top to bottom. More pieces look rounder.
    /// </param>
    /// <returns>The ball.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="radius"/> is not an ordinary number above 0, or <paramref name="sides"/> is outside its range.
    /// </exception>
    public static MeshData CreateBall(float radius, int sides = 32)
    {
        NumberCheck.ThrowIfNotAboveZero(radius, nameof(radius));
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, FewestBallSides);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(sides, MostBallSides);

        int rows = sides / 2;
        List<MeshVertex> vertices = [];
        List<int> indices = [];

        // The last column is at the same place as the first one, but it has the other edge of the texture.
        for (int row = 0; row <= rows; row++)
        {
            for (int column = 0; column <= sides; column++)
            {
                vertices.Add(CreateBallCorner(row, rows, column, sides, radius));
            }
        }

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < sides; column++)
            {
                int topLeft = (row * (sides + 1)) + column;
                int bottomLeft = topLeft + sides + 1;

                // At the top and the bottom of the ball, one of the two triangles would have no size.
                if (row > 0)
                {
                    indices.AddRange([topLeft, bottomLeft + 1, topLeft + 1]);
                }

                if (row < rows - 1)
                {
                    indices.AddRange([topLeft, bottomLeft, bottomLeft + 1]);
                }
            }
        }

        return new MeshData([.. vertices], [.. indices]);
    }

    /// <summary>Places a corner whose parts are all 1 or -1 on a box of the given size.</summary>
    private static MeshVertex CreateBoxCorner(Vector3 corner, Vector3 size, Vector2 textureCoordinates)
    {
        return new MeshVertex(corner * size / 2f, textureCoordinates, Color.White);
    }

    /// <summary>Places a corner of a ball. Row 0 is the top, and the first and the last column are at the back.</summary>
    private static MeshVertex CreateBallCorner(int row, int rows, int column, int sides, float radius)
    {
        float across = (float)column / sides;
        float down = (float)row / rows;
        (float sine, float cosine) = MathF.SinCos((across - 0.5f) * MathF.Tau);
        (float distanceFromAxis, float height) = MathF.SinCos(down * MathF.PI);

        // All corners of the first and the last row are in one point. Each of them belongs to one triangle, and takes the middle
        // of that triangle's part of the texture.
        if (row == 0)
        {
            return CreateRoundVertex(Vector3.UnitY, radius, new Vector2((column + 0.5f) / sides, 0f));
        }

        if (row == rows)
        {
            return CreateRoundVertex(-Vector3.UnitY, radius, new Vector2((column - 0.5f) / sides, 1f));
        }

        Vector3 direction = new(sine * distanceFromAxis, height, cosine * distanceFromAxis);
        return CreateRoundVertex(direction, radius, new Vector2(across, down));
    }

    /// <summary>
    /// The surface of a ball faces away from its center. The vertices say so themselves, because the two columns at the back share
    /// a place but not their triangles, and light would show a line between them.
    /// </summary>
    private static MeshVertex CreateRoundVertex(Vector3 direction, float radius, Vector2 textureCoordinates)
    {
        return new MeshVertex(direction * radius, textureCoordinates, Color.White) { Normal = direction };
    }

    private static void CheckVertices(ReadOnlySpan<MeshVertex> vertices)
    {
        foreach (MeshVertex vertex in vertices)
        {
            NumberCheck.ThrowIfNotFinite(vertex.Position, nameof(vertices));
            NumberCheck.ThrowIfNotFinite(vertex.TextureCoordinates, nameof(vertices));

            if (vertex.Normal is Vector3 normal)
            {
                NumberCheck.ThrowIfNotDirection(normal, nameof(MeshVertex.Normal));
            }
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
