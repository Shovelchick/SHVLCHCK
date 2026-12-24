using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>
/// Looks at every triangle of a surface, one by one and without knowing which ones are neighbors. It is slow and simple on
/// purpose, and shares nothing with the physics that it checks.
/// </summary>
internal sealed class TriangleGeometry
{
    private const float SamePlace = 0.0005f;

    private readonly Triangle[] triangles;
    private readonly (Vector3 Start, Vector3 End, Vector3 Outward)[] openSides;

    public TriangleGeometry(Surface surface)
    {
        triangles =
        [
            .. surface.Triangles.ToArray().Select(triangle => new Triangle(
                triangle.First.Start.ToVector3(), triangle.Second.Start.ToVector3(), triangle.Third.Start.ToVector3())),
        ];

        HashSet<(Vector3 Start, Vector3 End)> sides = [.. triangles.SelectMany(triangle => triangle.Sides)];
        openSides =
        [
            .. triangles.SelectMany(triangle => triangle.Sides
                .Where(side => !sides.Contains((side.End, side.Start)))
                .Select(side => (side.Start, side.End, Vector3.Normalize(Vector3.Cross(side.End - side.Start, triangle.Normal))))),
        ];
    }

    /// <summary>The distance from a place to the nearest point of the whole surface.</summary>
    public float GetDistance(Vector3 place)
    {
        float shortest = float.PositiveInfinity;

        foreach (Triangle triangle in triangles)
        {
            if (triangle.IsWithin(shortest, place))
            {
                shortest = Math.Min(shortest, Vector3.Distance(place, FindNearest(place, triangle)));
            }
        }

        return shortest;
    }

    /// <summary>
    /// Tells whether a place is below a part of the surface that faces up. On a ground without anything that hangs over, nothing
    /// may ever get there.
    /// </summary>
    public bool IsBelowGround(Vector3 place)
    {
        return triangles.Any(triangle => triangle.Normal.Y > 0.001f
            && triangle.IsAboveOrBelow(place)
            && Vector3.Dot(place - triangle.First, triangle.Normal) < 0f);
    }

    /// <summary>
    /// Tells whether the surface can push in a direction at one of its places. It can push straight away from a triangle that is
    /// there, and in every direction between those of several triangles. Where the surface simply ends, a ball rolls around the
    /// end, so there it can push outward too, as if a wall hung down from it.
    /// </summary>
    public bool CanPush(Vector3 place, Vector3 direction)
    {
        Vector3[] normals =
        [
            .. triangles
                .Where(triangle => triangle.IsWithin(SamePlace, place) && Vector3.Distance(place, FindNearest(place, triangle)) < SamePlace)
                .Select(triangle => triangle.Normal)
                .Concat(openSides
                    .Where(side => Vector3.Distance(place, FindNearestOnLine(place, side.Start, side.End)) < SamePlace)
                    .Select(side => side.Outward))
                .Distinct(),
        ];

        return normals.Any(normal => IsSame(normal, direction))
            || FindPairs(normals).Any(pair => IsBetween(pair.First, pair.Second, direction))
            || FindPairs(normals).Any(pair => normals.Any(third => IsBetween(pair.First, pair.Second, third, direction)));
    }

    private static IEnumerable<(Vector3 First, Vector3 Second)> FindPairs(Vector3[] normals)
    {
        for (int first = 0; first < normals.Length; first++)
        {
            for (int second = first + 1; second < normals.Length; second++)
            {
                yield return (normals[first], normals[second]);
            }
        }
    }

    private static bool IsSame(Vector3 left, Vector3 right)
    {
        return Vector3.Distance(left, right) < 0.002f;
    }

    private static bool IsBetween(Vector3 first, Vector3 second, Vector3 direction)
    {
        Vector3 axis = Vector3.Cross(first, second);
        return axis.Length() > 0.0001f && IsBetween(first, second, Vector3.Normalize(axis), direction, thirdIsAllowed: false);
    }

    private static bool IsBetween(Vector3 first, Vector3 second, Vector3 third, Vector3 direction)
    {
        return IsBetween(first, second, third, direction, thirdIsAllowed: true);
    }

    /// <summary>Writes the direction as a sum of the three others. It is between them when none of the parts is negative.</summary>
    private static bool IsBetween(Vector3 first, Vector3 second, Vector3 third, Vector3 direction, bool thirdIsAllowed)
    {
        const float Tolerance = 0.002f;
        float volume = Vector3.Dot(first, Vector3.Cross(second, third));

        if (Math.Abs(volume) < 0.0001f)
        {
            return false;
        }

        float firstPart = Vector3.Dot(direction, Vector3.Cross(second, third)) / volume;
        float secondPart = Vector3.Dot(direction, Vector3.Cross(third, first)) / volume;
        float thirdPart = Vector3.Dot(direction, Vector3.Cross(first, second)) / volume;
        return firstPart > -Tolerance
            && secondPart > -Tolerance
            && thirdPart > -Tolerance
            && (thirdIsAllowed || thirdPart < Tolerance);
    }

    private static Vector3 FindNearest(Vector3 place, Triangle triangle)
    {
        (Vector3 first, Vector3 second, Vector3 third) = (triangle.First, triangle.Second, triangle.Third);
        Vector3 normal = triangle.Normal;
        Vector3 inPlane = place - (normal * Vector3.Dot(place - first, normal));
        bool isInside = Vector3.Dot(Vector3.Cross(second - first, inPlane - first), normal) >= 0f
            && Vector3.Dot(Vector3.Cross(third - second, inPlane - second), normal) >= 0f
            && Vector3.Dot(Vector3.Cross(first - third, inPlane - third), normal) >= 0f;

        return isInside
            ? inPlane
            : new[] { FindNearestOnLine(place, first, second), FindNearestOnLine(place, second, third), FindNearestOnLine(place, third, first) }
                .MinBy(point => Vector3.DistanceSquared(place, point));
    }

    private static Vector3 FindNearestOnLine(Vector3 place, Vector3 start, Vector3 end)
    {
        Vector3 line = end - start;
        return start + (line * Math.Clamp(Vector3.Dot(place - start, line) / line.LengthSquared(), 0f, 1f));
    }

    private sealed class Triangle(Vector3 first, Vector3 second, Vector3 third)
    {
        private readonly Vector3 lowest = Vector3.Min(first, Vector3.Min(second, third));
        private readonly Vector3 highest = Vector3.Max(first, Vector3.Max(second, third));

        public Vector3 First { get; } = first;

        public Vector3 Second { get; } = second;

        public Vector3 Third { get; } = third;

        public Vector3 Normal { get; } = Vector3.Normalize(Vector3.Cross(second - first, third - first));

        public (Vector3 Start, Vector3 End)[] Sides { get; } = [(first, second), (second, third), (third, first)];

        /// <summary>Tells whether a vertical line through the place goes through a triangle that faces up.</summary>
        public bool IsAboveOrBelow(Vector3 place)
        {
            return place.X >= lowest.X && place.X <= highest.X && place.Z >= lowest.Z && place.Z <= highest.Z
                && Sides.All(side => Vector3.Cross(side.End - side.Start, place - side.Start).Y > 0f);
        }

        /// <summary>A quick check that rules out most triangles. It never rules out one that is near enough.</summary>
        public bool IsWithin(float distance, Vector3 place)
        {
            return Vector3.Distance(place, Vector3.Clamp(place, lowest, highest)) <= distance;
        }
    }
}
