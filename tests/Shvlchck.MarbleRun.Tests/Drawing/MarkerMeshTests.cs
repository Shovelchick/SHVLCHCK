using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Drawing;
using Shvlchck.Graphics;

namespace Shvlchck.MarbleRun.Tests.Drawing;

public sealed class MarkerMeshTests
{
    private static readonly Color First = new(1f, 0f, 0f);
    private static readonly Color Second = new(0f, 1f, 0f);

    /// <summary>A plate lies flat, so its front has to face up.</summary>
    [Fact]
    public void APlateHasFieldsInTwoColorsThatFaceUp()
    {
        MeshData mesh = MarkerMesh.Create(new Vector3(4f, 0f, 0f), new Vector3(0f, 0f, 2f), columns: 2, rows: 1, First, Second);

        Assert.Equal(12, mesh.Indices.Length);
        Assert.Equal([First, First, First, First, Second, Second, Second, Second], mesh.Vertices.ToArray().Select(vertex => vertex.Color));
        Assert.All(Enumerable.Range(0, mesh.Indices.Length / 3), triangle => Assert.Equal(Vector3.UnitY, GetNormal(mesh, triangle)));
        Assert.Equal(new Vector3(4f, 0f, 2f), mesh.Vertices.ToArray().Select(vertex => vertex.Position).Aggregate(Vector3.Max));
    }

    [Fact]
    public void ClothCanBeSeenFromBothSides()
    {
        MeshData mesh = MarkerMesh.Create(
            new Vector3(1f, 0f, 0f), new Vector3(0f, -1f, 0f), columns: 1, rows: 1, First, Second, bothSides: true);

        Assert.Equal(12, mesh.Indices.Length);
        Assert.Equal(
            [Vector3.UnitZ, Vector3.UnitZ, -Vector3.UnitZ, -Vector3.UnitZ],
            Enumerable.Range(0, 4).Select(triangle => GetNormal(mesh, triangle)));
    }

    /// <summary>The direction in which the front of a triangle faces.</summary>
    private static Vector3 GetNormal(MeshData mesh, int triangle)
    {
        Vector3 first = mesh.Vertices[mesh.Indices[triangle * 3]].Position;
        Vector3 second = mesh.Vertices[mesh.Indices[(triangle * 3) + 1]].Position;
        Vector3 third = mesh.Vertices[mesh.Indices[(triangle * 3) + 2]].Position;
        return Vector3.Normalize(Vector3.Cross(second - first, third - first));
    }
}
