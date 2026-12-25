using System.Numerics;

namespace Shvlchck.Physics.Tests;

public sealed class SurfaceBuilderTests
{
    private static readonly SurfaceMaterial Material = Ground.CreateMaterial();

    [Fact]
    public void TrianglesWithTheSameCornersAreConnected()
    {
        Surface surface = Ground.CreateFlat(1f, 2, Material);

        Assert.Equal(8, surface.Triangles.Length);
        Assert.Equal(9, surface.Corners.Length);
        Assert.Equal(16, surface.Edges.Length);
    }

    /// <summary>Only the outline of a flat ground sticks out. All the lines inside it are seams.</summary>
    [Fact]
    public void LinesInsideAFlatGroundAreSeams()
    {
        Surface surface = Ground.CreateFlat(1f, 4, Material);

        foreach (SurfaceEdge edge in surface.Edges)
        {
            Vector3 middle = (edge.Start + (edge.Direction * edge.Length * 0.5)).ToVector3();
            Assert.Equal(Math.Max(Math.Abs(middle.X), Math.Abs(middle.Z)) > 0.99f, edge.IsReal);
        }

        foreach (SurfaceCorner corner in surface.Corners)
        {
            Assert.Equal(Math.Max(Math.Abs(corner.Place.X), Math.Abs(corner.Place.Z)) > 0.99, corner.IsReal);
        }
    }

    /// <summary>Only an edge that points outward can touch a ball. In a valley, the ball touches both sides before the edge.</summary>
    [Theory]
    [InlineData(-1f, true)]
    [InlineData(-0.001f, true)]
    [InlineData(-0.00001f, false)]
    [InlineData(0f, false)]
    [InlineData(0.00001f, false)]
    [InlineData(1f, false)]
    public void AnEdgeIsRealWhenTheGroundBendsDown(float heightBehindTheEdge, bool isReal)
    {
        SurfaceBuilder builder = new();
        AddTwoTriangles(builder, heightBehindTheEdge);

        Surface surface = builder.Build();

        Assert.Equal(isReal, FindMiddleEdge(surface).IsReal);
    }

    [Fact]
    public void AllEdgesOfABoxAreRealExceptTheSeamsOnItsSides()
    {
        Surface surface = Ground.CreateBox(Vector3.One, 1, Material);

        Assert.Equal(12, surface.Edges.ToArray().Count(edge => edge.IsReal));
        Assert.Equal(6, surface.Edges.ToArray().Count(edge => !edge.IsReal));
        Assert.All(surface.Corners.ToArray(), corner => Assert.True(corner.IsReal));
    }

    /// <summary>Two boxes that touch in one line share an edge with four sides. A ball can still touch it from both openings.</summary>
    [Fact]
    public void AnEdgeWithFourTrianglesWorks()
    {
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(-1f, 1f, 0f), new Vector3(2f), 1, Material);
        Ground.AddBox(builder, new Vector3(1f, -1f, 0f), new Vector3(2f), 1, Material);
        Lab lab = new(builder.Build(), new Vector3(Lab.Radius, Lab.Radius, 0f));

        lab.Run(60);

        Assert.Equal(new Vector3(Lab.Radius, Lab.Radius, 0f), lab.Ball.Position);
    }

    [Fact]
    public void ATriangleWithoutAreaIsAMistake()
    {
        SurfaceBuilder builder = new();

        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => builder.AddTriangle(Vector3.Zero, Vector3.UnitX, Vector3.UnitX * 3f, Material));

        Assert.Contains("has no area", exception.Message);
        Assert.Throws<ArgumentException>(() => builder.AddTriangle(Vector3.Zero, Vector3.Zero, Vector3.UnitX, Material));
        Assert.Throws<ArgumentException>(() => builder.AddTriangle(Vector3.Zero, Vector3.UnitX, new Vector3(0f, float.NaN, 1f), Material));
        Assert.Throws<ArgumentException>(
            () => builder.AddTriangle(Vector3.Zero, Vector3.UnitX, new Vector3(0f, float.PositiveInfinity, 1f), Material));
        Assert.Throws<ArgumentNullException>(() => builder.AddTriangle(Vector3.Zero, Vector3.UnitX, Vector3.UnitY, null!));
    }

    [Theory]
    [InlineData(-0.1f, 0f, 0f, "Friction")]
    [InlineData(float.NaN, 0f, 0f, "Friction")]
    [InlineData(1f, -0.1f, 0f, "RollingResistance")]
    [InlineData(1f, 0f, -0.1f, "Bounciness")]
    [InlineData(1f, 0f, 1.1f, "Bounciness")]
    [InlineData(1f, 0f, float.NaN, "Bounciness")]
    public void AMaterialThatMakesNoSenseIsAMistake(float friction, float rollingResistance, float bounciness, string wrongValue)
    {
        SurfaceMaterial material = Ground.CreateMaterial(friction, rollingResistance, bounciness);

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new SurfaceBuilder().AddTriangle(Vector3.Zero, Vector3.UnitX, Vector3.UnitY, material));

        Assert.Equal(wrongValue, exception.ParamName);
    }

    [Fact]
    public void AnEmptySurfaceTouchesNothing()
    {
        Lab lab = new(new SurfaceBuilder().Build(), Vector3.Zero);

        lab.Run(60);

        Assert.True(lab.Ball.Position.Y < -9f);
        Assert.Empty(lab.Ball.Contacts);
    }

    /// <summary>The first triangle is flat and in front of the X axis, the second one behind it.</summary>
    private static void AddTwoTriangles(SurfaceBuilder builder, float heightBehindTheEdge)
    {
        builder.AddTriangle(Vector3.Zero, new Vector3(0.5f, 0f, 1f), Vector3.UnitX, Material);
        builder.AddTriangle(Vector3.Zero, Vector3.UnitX, new Vector3(0.5f, heightBehindTheEdge, -1f), Material);
    }

    private static SurfaceEdge FindMiddleEdge(Surface surface)
    {
        return Assert.Single(surface.Edges.ToArray(), edge => edge.Flanks.Length == 2 && edge.Start.Z == 0.0 && edge.Direction.Z == 0.0);
    }
}
