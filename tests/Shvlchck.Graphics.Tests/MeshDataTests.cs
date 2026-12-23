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
}
