using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

public sealed class MeshDataTests
{
    private static readonly MeshVertex[] Corners =
    [
        new(Vector3.Zero, Vector2.Zero, Color.White),
        new(Vector3.UnitX, Vector2.UnitX, Color.White),
        new(Vector3.UnitY, Vector2.UnitY, Color.White),
    ];

    [Fact]
    public void ABoxHasSixSidesThatFaceOutward()
    {
        MeshData box = MeshData.CreateBox(new Vector3(2f, 4f, 6f));

        Assert.Equal(24, box.Vertices.Length);
        Assert.Equal(36, box.Indices.Length);

        for (int index = 0; index < box.Indices.Length; index += 3)
        {
            Vector3 first = box.Vertices[box.Indices[index]].Position;
            Vector3 second = box.Vertices[box.Indices[index + 1]].Position;
            Vector3 third = box.Vertices[box.Indices[index + 2]].Position;

            // Counterclockwise corners have a cross product that points away from the center of the box.
            Vector3 facing = Vector3.Cross(second - first, third - first);
            Assert.True(Vector3.Dot(facing, first + second + third) > 0f);
        }
    }

    [Fact]
    public void ABoxHasTheGivenSize()
    {
        MeshData box = MeshData.CreateBox(new Vector3(2f, 4f, 6f));

        foreach (MeshVertex vertex in box.Vertices)
        {
            Assert.Equal(new Vector3(1f, 2f, 3f), Vector3.Abs(vertex.Position));
        }
    }

    [Fact]
    public void TheSidesOfABoxComeInTheDocumentedOrder()
    {
        Vector3[] expectedDirections =
            [Vector3.UnitZ, -Vector3.UnitZ, Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY];
        MeshVertex[] vertices = MeshData.CreateBox(new Vector3(2f)).Vertices.ToArray();

        for (int side = 0; side < expectedDirections.Length; side++)
        {
            Vector3 center = vertices.Skip(side * 4).Take(4).Aggregate(Vector3.Zero, (sum, vertex) => sum + vertex.Position) / 4f;
            Assert.Equal(expectedDirections[side], center);
        }
    }

    [Fact]
    public void ThePictureOnTheFrontOfABoxIsUpright()
    {
        MeshVertex topLeft = MeshData.CreateBox(new Vector3(2f)).Vertices.ToArray().First(
            vertex => vertex.Position == new Vector3(-1f, 1f, 1f));

        Assert.Equal(Vector2.Zero, topLeft.TextureCoordinates);
    }

    [Theory]
    [InlineData(0f, 1f, 1f)]
    [InlineData(1f, -1f, 1f)]
    [InlineData(1f, 1f, float.NaN)]
    public void ABoxNeedsASize(float width, float height, float depth)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MeshData.CreateBox(new Vector3(width, height, depth)));
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 0, 1 })]
    [InlineData(new[] { 0, 1, 3 })]
    [InlineData(new[] { 0, 1, -1 })]
    public void BrokenTrianglesAreRejected(int[] indices)
    {
        Assert.Throws<ArgumentException>(() => new MeshData(Corners, indices));
    }

    [Fact]
    public void VerticesNeedOrdinaryNumbers()
    {
        MeshVertex[] vertices = [.. Corners];
        vertices[1] = vertices[1] with { Position = new Vector3(float.NaN, 0f, 0f) };

        Assert.Throws<ArgumentException>(() => new MeshData(vertices, [0, 1, 2]));
    }

    [Fact]
    public void ChangingTheOriginalArraysDoesNotChangeTheShape()
    {
        MeshVertex[] vertices = [.. Corners];
        int[] indices = [0, 1, 2];
        MeshData data = new(vertices, indices);

        vertices[0] = default;
        indices[0] = 2;

        Assert.Equal(Corners, data.Vertices.ToArray());
        Assert.Equal([0, 1, 2], data.Indices.ToArray());
    }

    [Fact]
    public void ABallIsRoundAndFacesOutward()
    {
        MeshData ball = MeshData.CreateBall(radius: 2f);

        Assert.All(ball.Vertices.ToArray(), vertex => Assert.Equal(2f, vertex.Position.Length(), 0.0001f));

        for (int index = 0; index < ball.Indices.Length; index += 3)
        {
            Vector3 first = ball.Vertices[ball.Indices[index]].Position;
            Vector3 second = ball.Vertices[ball.Indices[index + 1]].Position;
            Vector3 third = ball.Vertices[ball.Indices[index + 2]].Position;

            // A triangle without a size would have a cross product of 0, so this finds those too.
            Vector3 facing = Vector3.Cross(second - first, third - first);
            Assert.True(Vector3.Dot(facing, first + second + third) > 0f, $"Triangle {index / 3} does not face outward.");
        }
    }

    [Theory]
    [InlineData(4, 8)]
    [InlineData(5, 10)]
    [InlineData(32, 960)]
    public void ABallHasAsManyPiecesAsAskedFor(int sides, int expectedTriangles)
    {
        Assert.Equal(expectedTriangles, MeshData.CreateBall(1f, sides).Indices.Length / 3);
    }

    /// <summary>The surface has no holes when every edge of a triangle is also the edge of another one, in the other direction.</summary>
    [Fact]
    public void ABallHasNoHoles()
    {
        MeshData ball = MeshData.CreateBall(1f, sides: 12);
        HashSet<(Vector3 From, Vector3 To)> edges = [];

        for (int index = 0; index < ball.Indices.Length; index += 3)
        {
            Vector3[] corners = [.. ball.Indices.Slice(index, 3).ToArray().Select(corner => Round(ball.Vertices[corner].Position))];
            Assert.True(edges.Add((corners[0], corners[1])));
            Assert.True(edges.Add((corners[1], corners[2])));
            Assert.True(edges.Add((corners[2], corners[0])));
        }

        Assert.All(edges, edge => Assert.Contains((edge.To, edge.From), edges));
    }

    [Fact]
    public void TheTextureIsWrappedAroundABallLikeAMap()
    {
        MeshVertex[] vertices = MeshData.CreateBall(1f, sides: 8).Vertices.ToArray();

        AssertTexture(Vector3.UnitZ, new Vector2(0.5f, 0.5f));
        AssertTexture(Vector3.UnitX, new Vector2(0.75f, 0.5f));
        AssertTexture(-Vector3.UnitX, new Vector2(0.25f, 0.5f));
        Assert.All(vertices.Where(vertex => vertex.Position == Vector3.UnitY), vertex => Assert.Equal(0f, vertex.TextureCoordinates.Y));
        Assert.All(vertices.Where(vertex => vertex.Position == -Vector3.UnitY), vertex => Assert.Equal(1f, vertex.TextureCoordinates.Y));

        void AssertTexture(Vector3 place, Vector2 expected)
        {
            MeshVertex vertex = vertices.MinBy(vertex => Vector3.Distance(vertex.Position, place));
            Assert.Equal(place, Round(vertex.Position));
            Assert.Equal(expected, vertex.TextureCoordinates);
        }
    }

    [Theory]
    [InlineData(0f, 32)]
    [InlineData(-1f, 32)]
    [InlineData(float.NaN, 32)]
    [InlineData(1f, 3)]
    [InlineData(1f, 257)]
    public void ABallNeedsASizeAndEnoughSides(float radius, int sides)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MeshData.CreateBall(radius, sides));
    }

    /// <summary>Corners at the same place can differ in the last digit, because each one is calculated for itself.</summary>
    private static Vector3 Round(Vector3 position)
    {
        return new Vector3(MathF.Round(position.X, 4), MathF.Round(position.Y, 4), MathF.Round(position.Z, 4)) + Vector3.Zero;
    }
}
