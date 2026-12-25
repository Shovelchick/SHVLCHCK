using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Art;

/// <summary>
/// Says how far a point is from the edge of a shape: below 0 inside, and above 0 outside. X goes right and Y goes down.
/// </summary>
internal delegate float Shape(Vector2 point);

/// <summary>Simple shapes, which together make every picture.</summary>
internal static class Shapes
{
    public static Shape Circle(float x, float y, float radius)
    {
        return point => Vector2.Distance(point, new Vector2(x, y)) - radius;
    }

    /// <summary>A circle that is pressed flat or narrow. Its distance is not exact, but close enough for an outline.</summary>
    public static Shape Ellipse(float x, float y, float radiusX, float radiusY)
    {
        Vector2 radius = new(radiusX, radiusY);
        return point => (((point - new Vector2(x, y)) / radius).Length() - 1f) * MathF.Min(radiusX, radiusY);
    }

    /// <summary>A square with round corners.</summary>
    public static Shape RoundedSquare(float left, float top, float size, float cornerRadius)
    {
        float straightPart = (size / 2f) - cornerRadius;
        Vector2 center = new(left + (size / 2f), top + (size / 2f));
        return point =>
        {
            Vector2 beyond = Vector2.Abs(point - center) - new Vector2(straightPart);
            return Vector2.Max(beyond, Vector2.Zero).Length() + MathF.Min(MathF.Max(beyond.X, beyond.Y), 0f) - cornerRadius;
        };
    }

    /// <summary>A thick line with round ends.</summary>
    public static Shape Line(float fromX, float fromY, float toX, float toY, float thickness)
    {
        Vector2 from = new(fromX, fromY);
        Vector2 to = new(toX, toY);
        return point => GetDistanceToLine(point, from, to) - (thickness / 2f);
    }

    /// <summary>A shape with straight sides between corners.</summary>
    public static Shape Polygon(params Vector2[] corners)
    {
        return point =>
        {
            float distance = float.MaxValue;
            bool isInside = false;

            for (int index = 0; index < corners.Length; index++)
            {
                Vector2 from = corners[index];
                Vector2 to = corners[(index + 1) % corners.Length];
                distance = MathF.Min(distance, GetDistanceToLine(point, from, to));

                // A line to the left of a point inside crosses the sides an odd number of times.
                bool isBetween = (from.Y > point.Y) != (to.Y > point.Y);

                if (isBetween && point.X < from.X + ((to.X - from.X) * (point.Y - from.Y) / (to.Y - from.Y)))
                {
                    isInside = !isInside;
                }
            }

            return isInside ? -distance : distance;
        };
    }

    /// <summary>Several shapes as one, without edges between them.</summary>
    public static Shape Together(params Shape[] shapes)
    {
        return point => shapes.Min(shape => shape(point));
    }

    /// <summary>Only the part of a shape that is also in another one.</summary>
    public static Shape Inside(Shape shape, Shape other)
    {
        return point => MathF.Max(shape(point), other(point));
    }

    private static float GetDistanceToLine(Vector2 point, Vector2 from, Vector2 to)
    {
        Vector2 way = to - from;
        float share = Math.Clamp(Vector2.Dot(point - from, way) / way.LengthSquared(), 0f, 1f);
        return Vector2.Distance(point, from + (way * share));
    }
}
