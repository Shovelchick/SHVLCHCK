using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;

namespace Shvlchck.Games.DeepSett.Art.Solids;

/// <summary>A shape in the axes of its part: X is forward, Y up, and Z to the right.</summary>
internal interface ISimpleShape
{
    /// <summary>Gets points around which the shape is.</summary>
    IReadOnlyList<Vector3> Points { get; }

    /// <summary>Gets how far the shape reaches beyond the points.</summary>
    float Margin { get; }

    /// <summary>Says how far a place is outside the shape. The real distance can be larger, but not smaller. Inside it is below 0.</summary>
    float GetDistance(Vector3 place);
}

/// <summary>A ball that can be longer in one direction.</summary>
internal sealed class BallShape(Ball ball) : ISimpleShape
{
    private readonly Axes axes = Axes.Person.TiltUp(ball.Tilt ?? 0f) with { Place = PartShape.ReadPlace(ball.At) };
    private readonly Vector3 size = PartShape.ReadPlace(ball.Size);
    private readonly float smallestSize = ball.Size.Min();

    public IReadOnlyList<Vector3> Points => [axes.Place];

    public float Margin { get; } = ball.Size.Max();

    public float GetDistance(Vector3 place)
    {
        // In units of its own size, every ball is round. The smallest size then gives a distance that is never too large.
        return ((axes.Find(place) / size).Length() - 1f) * smallestSize;
    }
}

/// <summary>A round stick with corners.</summary>
internal sealed class StickShape(Stick stick) : ISimpleShape
{
    private readonly Vector3[] points = [.. stick.Points.Select(PartShape.ReadPlace)];

    public IReadOnlyList<Vector3> Points => points;

    public float Margin => stick.Thickness;

    public float GetDistance(Vector3 place)
    {
        float distance = float.PositiveInfinity;

        for (int index = 0; index + 1 < points.Length; index++)
        {
            Vector3 way = points[index + 1] - points[index];
            float share = Math.Clamp(Vector3.Dot(place - points[index], way) / way.LengthSquared(), 0f, 1f);
            distance = MathF.Min(distance, Vector3.Distance(place, points[index] + (way * share)));
        }

        return distance - stick.Thickness;
    }
}

/// <summary>A flat shape whose long edges can be bent up.</summary>
internal sealed class PlateShape : ISimpleShape
{
    /// <summary>A bent plate is steeper than a flat one, so the distance up or down counts for less.</summary>
    private const float SafeShare = 0.7f;

    private readonly Vector2[] corners;
    private readonly float middleHeight;
    private readonly float halfThickness;
    private readonly float bentUp;
    private readonly float farthestSide;

    public PlateShape(FlatShape shape)
    {
        corners = [.. shape.Corners.Select(corner => new Vector2(corner[0], corner[1]))];
        middleHeight = (shape.Height[0] + shape.Height[1]) / 2f;
        halfThickness = (shape.Height[1] - shape.Height[0]) / 2f;
        bentUp = shape.BentUp ?? 0f;
        farthestSide = corners.Max(corner => MathF.Abs(corner.Y));
        Points = [.. corners.SelectMany(corner => new[] { ToSpace(corner, -halfThickness), ToSpace(corner, halfThickness) })];
    }

    public IReadOnlyList<Vector3> Points { get; }

    public float Margin => 0f;

    public float GetDistance(Vector3 place)
    {
        Vector2 onPlate = new(place.X, place.Z);
        float toEdge = GetDistanceToEdge(onPlate);
        float upward = (MathF.Abs(place.Y - GetHeight(onPlate)) - halfThickness) * SafeShare;
        return MathF.Max(Plate.IsInside(corners, onPlate) ? -toEdge : toEdge, upward);
    }

    private Vector3 ToSpace(Vector2 corner, float upward)
    {
        return new Vector3(corner.X, GetHeight(corner) + upward, corner.Y);
    }

    private float GetHeight(Vector2 onPlate)
    {
        float share = Math.Clamp(onPlate.Y / farthestSide, -1f, 1f);
        return middleHeight + (bentUp * share * share);
    }

    private float GetDistanceToEdge(Vector2 onPlate)
    {
        float distance = float.PositiveInfinity;

        for (int index = 0; index < corners.Length; index++)
        {
            Vector2 way = corners[(index + 1) % corners.Length] - corners[index];
            float share = Math.Clamp(Vector2.Dot(onPlate - corners[index], way) / way.LengthSquared(), 0f, 1f);
            distance = MathF.Min(distance, Vector2.Distance(onPlate, corners[index] + (way * share)));
        }

        return distance;
    }
}
