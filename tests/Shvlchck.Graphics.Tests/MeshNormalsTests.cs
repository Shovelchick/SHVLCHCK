using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class MeshNormalsTests
{
    [Fact]
    public void ABoxHasSharpEdges()
    {
        Vector3[] expected =
            [Vector3.UnitZ, -Vector3.UnitZ, Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY];

        Vector3[] normals = MeshNormals.Find(MeshData.CreateBox(new Vector3(1f, 20f, 0.3f)));

        for (int index = 0; index < normals.Length; index++)
        {
            Assert.Equal(expected[index / 4], normals[index]);
        }
    }

    [Fact]
    public void ABallFacesAwayFromItsCenterEverywhere()
    {
        MeshData ball = MeshData.CreateBall(radius: 3f, sides: 12);
        Vector3[] normals = MeshNormals.Find(ball);

        for (int index = 0; index < normals.Length; index++)
        {
            Assert.True(Vector3.Distance(ball.Vertices[index].Position / 3f, normals[index]) < 0.0001f);
        }
    }

    [Fact]
    public void ASharedVertexIsRound()
    {
        // A roof with its ridge along Z. The two corners of the ridge belong to both sides.
        MeshData roof = new(
            [Corner(-1f, 0f, 0f), Corner(-1f, 0f, 1f), Corner(0f, 1f, 0f), Corner(0f, 1f, 1f), Corner(1f, 0f, 0f), Corner(1f, 0f, 1f)],
            [0, 1, 3, 0, 3, 2, 2, 3, 5, 2, 5, 4]);

        Vector3[] normals = MeshNormals.Find(roof);

        Assert.True(normals[0].X < -0.7f);
        Assert.True(normals[5].X > 0.7f);
        Assert.InRange(normals[2].X, -0.4f, 0.4f);
        Assert.True(normals[2].Y > 0.9f);
        Assert.All(normals, normal => Assert.Equal(1f, normal.Length(), tolerance: 0.0001f));
    }

    [Fact]
    public void AVertexCanSayItself()
    {
        MeshVertex tilted = Corner(0f, 1f, 0f) with { Normal = new Vector3(0f, 5f, 0f) };
        MeshData triangle = new([Corner(0f, 0f, 0f), Corner(1f, 0f, 0f), tilted], [0, 1, 2]);

        Assert.Equal([Vector3.UnitZ, Vector3.UnitZ, Vector3.UnitY], MeshNormals.Find(triangle));
    }

    [Fact]
    public void AVertexWithoutAnyRealTriangleStillGetsADirection()
    {
        MeshData line = new([Corner(0f, 0f, 0f), Corner(1f, 0f, 0f), Corner(2f, 0f, 0f), Corner(9f, 9f, 9f)], [0, 1, 2]);

        Assert.All(MeshNormals.Find(line), normal => Assert.Equal(1f, normal.Length()));
    }

    [Theory]
    [InlineData(1e-15f)]
    [InlineData(1e15f)]
    public void TheSizeOfATriangleMakesNoDifference(float size)
    {
        MeshData triangle = new([Corner(0f, 0f, 0f), Corner(size, 0f, 0f), Corner(0f, size, 0f)], [0, 1, 2]);

        Assert.All(MeshNormals.Find(triangle), normal => Assert.Equal(Vector3.UnitZ, normal));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(float.NaN)]
    public void ANormalMustPointSomewhere(float length)
    {
        MeshVertex broken = Corner(0f, 1f, 0f) with { Normal = new Vector3(length) };

        Assert.Throws<ArgumentException>(
            () => new MeshData([Corner(0f, 0f, 0f), Corner(1f, 0f, 0f), broken], [0, 1, 2]));
    }

    [Fact]
    public void AStretchedMeshHasFlatterSlopes()
    {
        MeshInstance wide = FakeGraphics.CreateMesh() with { Scale = new Vector3(2f, 1f, 1f) };

        Vector3 normal = Vector3.Normalize(
            Vector3.TransformNormal(new Vector3(1f, 1f, 0f), MeshUniforms.From(wide).NormalToWorld));

        // The slope from (0, 1) to (1, 0) becomes one from (0, 1) to (2, 0).
        Assert.True(Vector3.Distance(Vector3.Normalize(new Vector3(1f, 2f, 0f)), normal) < 0.0001f);
    }

    private static MeshVertex Corner(float x, float y, float z)
    {
        return new MeshVertex(new Vector3(x, y, z), Vector2.Zero, Color.White);
    }
}
