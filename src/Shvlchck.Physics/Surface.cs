namespace Shvlchck.Physics;

/// <summary>
/// A surface made of triangles, such as the whole ground of a level with its walls. Make it with a
/// <see cref="SurfaceBuilder"/>. It never changes, so several worlds and several <see cref="MovingSurface"/> can use it.
/// </summary>
/// <remarks>
/// It knows which edges and corners stick out and which are only seams between triangles that go on in the same direction. A
/// ball is never pushed by a seam. Between two surfaces that works only where they meet at exactly the same height without a
/// gap, so everything fixed that a ball rolls across belongs in the same one.
/// </remarks>
public sealed class Surface
{
    private readonly SurfaceTriangle[] triangles;
    private readonly SurfaceEdge[] edges;
    private readonly SurfaceCorner[] corners;
    private readonly BoundsTree tree;

    internal Surface(SurfaceTriangle[] triangles, SurfaceEdge[] edges, SurfaceCorner[] corners, float kickSpeed)
    {
        KickSpeed = kickSpeed;
        this.triangles = triangles;
        this.edges = edges;
        this.corners = corners;
        tree = new BoundsTree([.. triangles.Select(triangle => triangle.Bounds)]);
    }

    /// <summary>
    /// Gets the speed, in units per second, with which the surface pushes away every ball that hits it. 0 for an ordinary one.
    /// </summary>
    public float KickSpeed { get; }

    internal ReadOnlySpan<SurfaceTriangle> Triangles => triangles;

    internal ReadOnlySpan<SurfaceEdge> Edges => edges;

    internal ReadOnlySpan<SurfaceCorner> Corners => corners;

    /// <summary>Adds the numbers of the triangles that may be in the area. Their order is always the same.</summary>
    internal void FindTriangles(in Bounds area, List<int> found)
    {
        tree.FindOverlapping(area, found);
    }
}

/// <summary>A triangle that pushes only from its front, where its corners run counterclockwise.</summary>
/// <param name="First">The side from the first corner to the second one.</param>
/// <param name="Second">The side from the second corner to the third one.</param>
/// <param name="Third">The side from the third corner back to the first one.</param>
/// <param name="Normal">The direction that points straight away from its front. Its length is 1.</param>
/// <param name="Material">How it feels to a ball.</param>
internal readonly record struct SurfaceTriangle(
    TriangleSide First, TriangleSide Second, TriangleSide Third, PreciseVector Normal, SurfaceMaterial Material)
{
    public Bounds Bounds => new(
        PreciseVector.Minimum(First.Start, PreciseVector.Minimum(Second.Start, Third.Start)),
        PreciseVector.Maximum(First.Start, PreciseVector.Maximum(Second.Start, Third.Start)));

    /// <summary>Tells whether a place is straight in front of the triangle or behind it, and not beside it.</summary>
    /// <param name="place">The place.</param>
    /// <param name="tolerance">How far beside the triangle still counts.</param>
    public bool IsAcrossFrom(PreciseVector place, double tolerance)
    {
        return First.GetDistanceInside(place) >= -tolerance
            && Second.GetDistanceInside(place) >= -tolerance
            && Third.GetDistanceInside(place) >= -tolerance;
    }
}

/// <summary>One side of a triangle, together with the corner where it starts.</summary>
/// <param name="Start">The corner where the side starts.</param>
/// <param name="Inward">The direction from the side into the triangle. It lies in the triangle, and its length is 1.</param>
/// <param name="Edge">The number of the edge that this side is a part of.</param>
/// <param name="Corner">The number of the corner where the side starts.</param>
internal readonly record struct TriangleSide(PreciseVector Start, PreciseVector Inward, int Edge, int Corner)
{
    public double GetDistanceInside(PreciseVector place)
    {
        return PreciseVector.Dot(place - Start, Inward);
    }
}

/// <summary>A line where triangles meet, or where the surface ends.</summary>
/// <param name="Start">One end of it.</param>
/// <param name="Direction">The direction to the other end. Its length is 1.</param>
/// <param name="Length">How long the edge is.</param>
/// <param name="Flanks">
/// For each triangle at the edge, the direction from the edge into it. An edge where the surface ends also has the direction
/// straight behind it, as if a wall were hanging down there. The edge is the nearest place to a ball only if no flank leads
/// closer to it.
/// </param>
/// <param name="Owner">The first triangle that has this edge. Only one of them looks at the edge.</param>
/// <param name="IsReal">Whether the edge sticks out. If not, it is a seam, and never pushes.</param>
internal readonly record struct SurfaceEdge(
    PreciseVector Start, PreciseVector Direction, double Length, PreciseVector[] Flanks, int Owner, bool IsReal);

/// <summary>A point where edges meet.</summary>
/// <param name="Place">Where it is.</param>
/// <param name="Spokes">The directions from the corner along each of its edges, and behind it where the surface ends.</param>
/// <param name="Normals">The normals of the triangles that meet here.</param>
/// <param name="Owner">The first triangle that has this corner. Only one of them looks at the corner.</param>
/// <param name="IsReal">Whether one of its edges is real. If not, the triangles around it are enough.</param>
internal readonly record struct SurfaceCorner(
    PreciseVector Place, PreciseVector[] Spokes, PreciseVector[] Normals, int Owner, bool IsReal);
