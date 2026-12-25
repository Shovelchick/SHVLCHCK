using System.Numerics;

namespace Shvlchck.Physics;

/// <summary>Collects triangles and makes a <see cref="Surface"/> from them.</summary>
/// <remarks>
/// Triangles are connected where they have the same corners. Two corners are the same only when all their numbers are equal, so
/// calculate a shared corner once, or in the same way for each triangle. An edge must not end in the middle of another edge,
/// because then the two are not connected, and a ball can feel the seam between them.
/// </remarks>
public sealed class SurfaceBuilder
{
    /// <summary>
    /// A bend smaller than this counts as flat. It is the sine of the angle, about 0.006 degrees, and only makes up for the
    /// rounding of the corners. A larger bend is part of the shape, and a ball follows it exactly.
    /// </summary>
    internal const double SeamTolerance = 0.0001;

    /// <summary>The area of a triangle, compared with its longest side squared, below which it has no clear direction.</summary>
    private const double ThinnestShape = 1e-6;

    private readonly Dictionary<PreciseVector, int> cornerNumbers = [];
    private readonly List<PreciseVector> cornerPlaces = [];
    private readonly List<TriangleParts> triangles = [];

    /// <summary>Adds a triangle. Balls touch only its front, from which the corners run counterclockwise.</summary>
    /// <param name="first">The first corner.</param>
    /// <param name="second">The second corner.</param>
    /// <param name="third">The third corner.</param>
    /// <param name="material">How the triangle feels to a ball.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the triangle has no area, a corner has a number that is not finite, or the material has a number that makes
    /// no sense.
    /// </exception>
    public void AddTriangle(Vector3 first, Vector3 second, Vector3 third, SurfaceMaterial material)
    {
        ArgumentNullException.ThrowIfNull(material);
        NumberCheck.ThrowIfBelowZero(material.Friction, nameof(material.Friction));
        NumberCheck.ThrowIfBelowZero(material.RollingResistance, nameof(material.RollingResistance));
        NumberCheck.ThrowIfNotShare(material.Bounciness, nameof(material.Bounciness));
        PreciseVector start = PreciseVector.From(first);
        PreciseVector toSecond = PreciseVector.From(second) - start;
        PreciseVector toThird = PreciseVector.From(third) - start;
        PreciseVector facing = PreciseVector.Cross(toSecond, toThird);
        double longestSideSquared = Math.Max(
            (toThird - toSecond).LengthSquared, Math.Max(toSecond.LengthSquared, toThird.LengthSquared));

        // Written this way, a number that is not finite is a mistake too.
        if (!(facing.Length > ThinnestShape * longestSideSquared && double.IsFinite(longestSideSquared)))
        {
            throw new ArgumentException(
                $"The triangle {first}, {second}, {third} has no area. Leave it out, or correct its corners.", nameof(third));
        }

        triangles.Add(new TriangleParts(
            GetCornerNumber(first), GetCornerNumber(second), GetCornerNumber(third), facing.Normalize(), material));
    }

    /// <summary>Connects all triangles, and works out which edges stick out and which are only seams.</summary>
    /// <param name="kickSpeed">
    /// For a bumper: the speed, in units per second, with which every ball that hits the surface is pushed straight away from it.
    /// A ball that only lies beside it is left alone. With 0, the ball just bounces as the material says.
    /// </param>
    public Surface Build(float kickSpeed = 0f)
    {
        NumberCheck.ThrowIfBelowZero(kickSpeed, nameof(kickSpeed));
        Dictionary<(int Lower, int Higher), int> edgeNumbers = [];
        List<EdgeParts> edgeParts = [];
        SurfaceTriangle[] finishedTriangles = new SurfaceTriangle[triangles.Count];

        for (int number = 0; number < triangles.Count; number++)
        {
            TriangleParts parts = triangles[number];
            finishedTriangles[number] = new SurfaceTriangle(
                CreateSide(number, parts.First, parts.Second, parts.Normal, edgeNumbers, edgeParts),
                CreateSide(number, parts.Second, parts.Third, parts.Normal, edgeNumbers, edgeParts),
                CreateSide(number, parts.Third, parts.First, parts.Normal, edgeNumbers, edgeParts),
                parts.Normal,
                parts.Material);
        }

        SurfaceEdge[] edges = [.. edgeParts.Select(CreateEdge)];
        return new Surface(finishedTriangles, edges, CreateCorners(edgeParts, edges), kickSpeed);
    }

    private int GetCornerNumber(Vector3 place)
    {
        PreciseVector precisePlace = PreciseVector.From(place);

        if (!cornerNumbers.TryGetValue(precisePlace, out int number))
        {
            number = cornerPlaces.Count;
            cornerNumbers.Add(precisePlace, number);
            cornerPlaces.Add(precisePlace);
        }

        return number;
    }

    private TriangleSide CreateSide(
        int triangle,
        int start,
        int end,
        PreciseVector normal,
        Dictionary<(int Lower, int Higher), int> edgeNumbers,
        List<EdgeParts> edgeParts)
    {
        (int Lower, int Higher) ends = (Math.Min(start, end), Math.Max(start, end));

        if (!edgeNumbers.TryGetValue(ends, out int edge))
        {
            edge = edgeParts.Count;
            edgeNumbers.Add(ends, edge);
            edgeParts.Add(new EdgeParts(ends.Lower, ends.Higher, Owner: triangle, Sides: []));
        }

        PreciseVector direction = (cornerPlaces[end] - cornerPlaces[start]).Normalize();
        PreciseVector inward = PreciseVector.Cross(normal, direction);
        edgeParts[edge].Sides.Add(new EdgeSide(inward, normal));
        return new TriangleSide(cornerPlaces[start], inward, edge, start);
    }

    private SurfaceEdge CreateEdge(EdgeParts parts)
    {
        PreciseVector start = cornerPlaces[parts.Start];
        PreciseVector toEnd = cornerPlaces[parts.End] - start;
        List<PreciseVector> flanks = [.. parts.Sides.Select(side => side.Inward)];

        if (parts.IsWhereSurfaceEnds)
        {
            flanks.Add(-parts.Sides[0].Normal);
        }

        return new SurfaceEdge(start, toEnd.Normalize(), toEnd.Length, [.. flanks], parts.Owner, SticksOut(parts));
    }

    /// <summary>An edge sticks out when, seen from one of its triangles, all the others bend away to the back.</summary>
    private static bool SticksOut(EdgeParts parts)
    {
        return parts.Sides.Any(side => parts.Sides.All(other => ReferenceEquals(other, side) || BendsBack(side, other)));
    }

    private static bool BendsBack(EdgeSide side, EdgeSide other)
    {
        double height = PreciseVector.Dot(other.Inward, side.Normal);
        bool isFoldedOver = PreciseVector.Dot(other.Inward, side.Inward) > 0.0;
        return height < -SeamTolerance || (isFoldedOver && height <= SeamTolerance);
    }

    private SurfaceCorner[] CreateCorners(List<EdgeParts> edgeParts, SurfaceEdge[] edges)
    {
        CornerParts[] corners = [.. cornerPlaces.Select(_ => new CornerParts())];

        for (int number = 0; number < edges.Length; number++)
        {
            EdgeParts parts = edgeParts[number];
            SurfaceEdge edge = edges[number];
            corners[parts.Start].AddEdge(edge.Direction, parts, edge.IsReal);
            corners[parts.End].AddEdge(-edge.Direction, parts, edge.IsReal);
        }

        return [.. corners.Select((parts, number) => parts.Create(cornerPlaces[number]))];
    }

    private readonly record struct TriangleParts(int First, int Second, int Third, PreciseVector Normal, SurfaceMaterial Material);

    /// <summary>One triangle's part of an edge: the direction into the triangle, and the direction it faces.</summary>
    private sealed record EdgeSide(PreciseVector Inward, PreciseVector Normal);

    private readonly record struct EdgeParts(int Start, int End, int Owner, List<EdgeSide> Sides)
    {
        public bool IsWhereSurfaceEnds => Sides.Count == 1;
    }

    /// <summary>Collects what is known about a corner from its edges.</summary>
    private sealed class CornerParts
    {
        private readonly List<PreciseVector> spokes = [];
        private readonly List<PreciseVector> normals = [];
        private int owner = int.MaxValue;
        private bool hasRealEdge;

        public void AddEdge(PreciseVector directionFromCorner, EdgeParts edge, bool isReal)
        {
            spokes.Add(directionFromCorner);
            normals.AddRange(edge.Sides.Select(side => side.Normal));
            owner = Math.Min(owner, edge.Owner);
            hasRealEdge |= isReal;

            if (edge.IsWhereSurfaceEnds)
            {
                spokes.Add(-edge.Sides[0].Normal);
            }
        }

        public SurfaceCorner Create(PreciseVector place)
        {
            return new SurfaceCorner(place, [.. spokes], [.. normals.Distinct()], owner, hasRealEdge);
        }
    }
}
