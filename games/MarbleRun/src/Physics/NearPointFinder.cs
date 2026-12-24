namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>Finds the places where a surface can push a ball.</summary>
/// <remarks>
/// A ball touches a place only where nothing next to it is nearer to the ball. A triangle's inside is always such a place. An
/// edge is one only when no triangle beside it leads closer to the ball, and then the push points between the directions that
/// these triangles face. That is why a ball never bumps into the seams of a flat floor, and still rolls around a real edge
/// exactly.
/// </remarks>
internal sealed class NearPointFinder
{
    private readonly List<int> triangleNumbers = [];

    /// <summary>Adds the places of a moving surface that are near a ball. Their order is always the same.</summary>
    /// <param name="moving">The surface.</param>
    /// <param name="center">The center of the ball.</param>
    /// <param name="radius">The radius of the ball.</param>
    /// <param name="reach">How far from the ball to look.</param>
    /// <param name="found">The list to add to.</param>
    public void Find(MovingSurface moving, PreciseVector center, double radius, double reach, List<NearPoint> found)
    {
        int first = found.Count;
        Find(moving.Shape, center - moving.ExactPosition, radius, reach, found);

        for (int index = first; index < found.Count; index++)
        {
            NearPoint point = found[index];
            found[index] = point with { Place = point.Place + moving.ExactPosition, MovingSurface = moving };
        }
    }

    /// <summary>Adds the places of a surface that are near a ball. Their order is always the same.</summary>
    /// <param name="surface">The surface.</param>
    /// <param name="center">The center of the ball.</param>
    /// <param name="radius">The radius of the ball.</param>
    /// <param name="reach">How far from the ball to look.</param>
    /// <param name="found">The list to add to.</param>
    public void Find(Surface surface, PreciseVector center, double radius, double reach, List<NearPoint> found)
    {
        double farthest = radius + reach;
        triangleNumbers.Clear();
        surface.FindTriangles(Bounds.Around(center, farthest), triangleNumbers);

        foreach (int number in triangleNumbers)
        {
            ref readonly SurfaceTriangle triangle = ref surface.Triangles[number];
            AddInside(surface, triangle, center, radius, farthest, found);
            AddSide(surface, triangle.First, number, center, radius, farthest, found);
            AddSide(surface, triangle.Second, number, center, radius, farthest, found);
            AddSide(surface, triangle.Third, number, center, radius, farthest, found);
        }
    }

    private static void AddInside(
        Surface surface, in SurfaceTriangle triangle, PreciseVector center, double radius, double farthest, List<NearPoint> found)
    {
        double height = PreciseVector.Dot(center - triangle.First.Start, triangle.Normal);

        if (height > 0.0 && height <= farthest && triangle.IsAcrossFrom(center, GetTolerance(farthest)))
        {
            found.Add(new NearPoint(
                center - (triangle.Normal * height),
                triangle.Normal,
                height - radius,
                triangle.Material,
                IsOnEdge: false,
                surface,
                MovingSurface: null));
        }
    }

    /// <summary>Looks at a side of a triangle and the corner where it starts, unless another triangle does that.</summary>
    private static void AddSide(
        Surface surface,
        in TriangleSide side,
        int triangleNumber,
        PreciseVector center,
        double radius,
        double farthest,
        List<NearPoint> found)
    {
        ref readonly SurfaceEdge edge = ref surface.Edges[side.Edge];
        ref readonly SurfaceCorner corner = ref surface.Corners[side.Corner];

        if (edge.IsReal && edge.Owner == triangleNumber && FindOnEdge(edge, center, farthest) is PreciseVector placeOnEdge)
        {
            AddOnEdge(surface, placeOnEdge, center, radius, surface.Triangles[triangleNumber].Material, found);
        }

        if (corner.IsReal && corner.Owner == triangleNumber && IsNearest(corner, center, farthest))
        {
            AddOnEdge(surface, corner.Place, center, radius, surface.Triangles[triangleNumber].Material, found);
        }
    }

    /// <returns>The nearest place on the edge, or null when something beside the edge or beyond its ends is nearer.</returns>
    private static PreciseVector? FindOnEdge(in SurfaceEdge edge, PreciseVector center, double farthest)
    {
        double tolerance = GetTolerance(farthest);
        double along = PreciseVector.Dot(center - edge.Start, edge.Direction);

        if (along < -tolerance || along > edge.Length + tolerance)
        {
            return null;
        }

        PreciseVector place = edge.Start + (edge.Direction * along);
        PreciseVector toCenter = center - place;
        return IsWithin(toCenter, farthest) && LeadsNowhereCloser(edge.Flanks, toCenter) ? place : null;
    }

    private static bool IsNearest(in SurfaceCorner corner, PreciseVector center, double farthest)
    {
        PreciseVector toCenter = center - corner.Place;
        return IsWithin(toCenter, farthest)
            && LeadsNowhereCloser(corner.Spokes, toCenter)
            && IsInFrontOfAny(corner.Normals, toCenter);
    }

    private static void AddOnEdge(
        Surface surface,
        PreciseVector place,
        PreciseVector center,
        double radius,
        SurfaceMaterial material,
        List<NearPoint> found)
    {
        PreciseVector toCenter = center - place;
        double distance = toCenter.Length;
        found.Add(new NearPoint(
            place, toCenter / distance, distance - radius, material, IsOnEdge: true, surface, MovingSurface: null));
    }

    /// <summary>A center exactly on the edge or corner has no direction to be pushed in, so it does not count.</summary>
    private static bool IsWithin(PreciseVector toCenter, double farthest)
    {
        double distanceSquared = toCenter.LengthSquared;
        return distanceSquared > 0.0 && distanceSquared <= farthest * farthest;
    }

    private static bool LeadsNowhereCloser(PreciseVector[] directions, PreciseVector toCenter)
    {
        foreach (PreciseVector direction in directions)
        {
            if (PreciseVector.Dot(direction, toCenter) > 0.0)
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsInFrontOfAny(PreciseVector[] normals, PreciseVector toCenter)
    {
        foreach (PreciseVector normal in normals)
        {
            if (PreciseVector.Dot(normal, toCenter) > 0.0)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// How far beside a triangle still counts as inside it. It covers the narrow gap above a seam that bends a little less than
    /// <see cref="SurfaceBuilder.SeamTolerance"/>, so there is no place where neither of its triangles holds the ball.
    /// </summary>
    private static double GetTolerance(double farthest)
    {
        return 2.0 * SurfaceBuilder.SeamTolerance * farthest;
    }
}
