using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Puppets;

namespace Shvlchck.Games.DeepSett.Art.Solids;

/// <summary>A place in a round shape.</summary>
/// <param name="Along">The place along the joints.</param>
/// <param name="FromMiddle">The way there from the middle of the shape.</param>
internal readonly record struct RoundPlace(float Along, Vector3 FromMiddle);

/// <summary>A round shape along a line with joints, such as an arm.</summary>
/// <param name="joints">The places of the joints. The place along the shape is 0 at the first, 1 at the second and so on.</param>
/// <param name="fronts">The way to the front at each joint.</param>
/// <param name="profile">How thick it is.</param>
/// <param name="getMaterial">Gives the name of the material at a place along it.</param>
/// <param name="hasFlatStart">Whether it is cut off straight at its first joint, because another part goes on there.</param>
internal sealed class RoundSolid(
    Vector3[] joints,
    Vector3[] fronts,
    ThicknessProfile profile,
    Func<float, string> getMaterial,
    bool hasFlatStart = false) : ISolid
{
    /// <summary>The thickness changes along the shape, so the edge can be a little nearer than it seems from the nearest joint.</summary>
    private const float SafeShare = 0.7f;
    private const float SmallestLength = 0.001f;

    public IReadOnlyList<Vector3> Points => joints;

    public float Margin => profile.Most;

    public float GetDistance(Vector3 place)
    {
        float distance = FindNearest(place).Distance * SafeShare;
        return hasFlatStart ? MathF.Max(distance, GetDistanceBeforeStart(place)) : distance;
    }

    public SurfaceMaterial GetMaterial(Vector3 place)
    {
        return new SurfaceMaterial(getMaterial(FindNearest(place).Place.Along));
    }

    /// <summary>Gives a point of the surface.</summary>
    /// <param name="along">The place along the joints.</param>
    /// <param name="degrees">The angle around the line: 0 is in front, 90 to the right and 180 behind.</param>
    public RoundPlace GetSurface(float along, float degrees)
    {
        int index = Math.Clamp((int)along, 0, joints.Length - 2);
        float share = along - index;
        (Vector3 front, Vector3 side) = GetCrossAxes(index, share);
        Vector3 direction = (front * Angle.Cos(degrees)) + (side * Angle.Sin(degrees));
        return new RoundPlace(along, direction * GetRadius(along, Angle.Cos(degrees), Angle.Sin(degrees)));
    }

    /// <summary>Gives the middle at a place along the joints.</summary>
    public Vector3 GetMiddle(float along)
    {
        int index = Math.Clamp((int)along, 0, joints.Length - 2);
        return Vector3.Lerp(joints[index], joints[index + 1], along - index);
    }

    private float GetDistanceBeforeStart(Vector3 place)
    {
        return Vector3.Dot(joints[0] - place, Vector3.Normalize(joints[1] - joints[0]));
    }

    private (float Distance, RoundPlace Place) FindNearest(Vector3 place)
    {
        float bestDistance = float.PositiveInfinity;
        RoundPlace best = default;

        for (int index = 0; index + 1 < joints.Length; index++)
        {
            Vector3 way = joints[index + 1] - joints[index];
            float share = Math.Clamp(Vector3.Dot(place - joints[index], way) / MathF.Max(way.LengthSquared(), SmallestLength), 0f, 1f);
            Vector3 fromMiddle = place - joints[index] - (way * share);
            (Vector3 front, Vector3 side) = GetCrossAxes(index, share);
            float radius = GetRadius(index + share, Vector3.Dot(fromMiddle, front), Vector3.Dot(fromMiddle, side));
            float distance = fromMiddle.Length() - radius;

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = new RoundPlace(index + share, fromMiddle);
            }
        }

        return (bestDistance, best);
    }

    /// <summary>Finds the ways to the front and to the right that are square to the line.</summary>
    private (Vector3 Front, Vector3 Side) GetCrossAxes(int index, float share)
    {
        Vector3 way = joints[index + 1] - joints[index];
        Vector3 direction = way.Length() > SmallestLength ? Vector3.Normalize(way) : -Vector3.UnitY;
        Vector3 front = Vector3.Lerp(fronts[index], fronts[index + 1], share);
        front -= direction * Vector3.Dot(front, direction);
        front = front.Length() > SmallestLength ? Vector3.Normalize(front) : GetAnySide(direction);

        // The line of a standing person goes down, and forward and up together give the right.
        return (front, Vector3.Cross(front, -direction));
    }

    private static Vector3 GetAnySide(Vector3 direction)
    {
        Vector3 other = MathF.Abs(direction.Y) > 0.9f ? Vector3.UnitX : Vector3.UnitY;
        return Vector3.Normalize(Vector3.Cross(direction, other));
    }

    /// <summary>The shape is an oval across its line, and its front can be thicker than its back.</summary>
    private float GetRadius(float along, float towardFront, float towardSide)
    {
        Thickness thickness = profile.Get(along);
        float depth = towardFront >= 0f ? thickness.Front : thickness.Behind;
        float length = MathF.Sqrt((towardFront * towardFront) + (towardSide * towardSide));

        if (length < SmallestLength)
        {
            return MathF.Min(depth, thickness.Side);
        }

        (float cos, float sin) = (towardFront / length, towardSide / length);
        return 1f / MathF.Sqrt((cos * cos / (depth * depth)) + (sin * sin / (thickness.Side * thickness.Side)));
    }
}
