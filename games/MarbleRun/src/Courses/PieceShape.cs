using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>Makes the triangles of the pieces that stand or move on a course.</summary>
internal static class PieceShape
{
    /// <summary>How often a square is made rounder to get a circle. Each time it has twice as many sides, so this makes 64.</summary>
    private const int CircleDoublings = 4;

    /// <summary>Makes a round post without a bottom, because that is on the ground.</summary>
    public static CourseFace[] CreatePost(Vector3 bottom, float radius, float height)
    {
        Vector3[] circle = CreateCircle();
        Vector3 top = bottom with { Y = bottom.Y + height };
        List<CourseFace> faces = [];

        for (int index = 0; index < circle.Length; index++)
        {
            Vector3 toLeft = circle[index] * radius;
            Vector3 toRight = circle[(index + 1) % circle.Length] * radius;
            faces.Add(new CourseFace(bottom + toLeft, bottom + toRight, top + toRight, CoursePart.Bumper));
            faces.Add(new CourseFace(bottom + toLeft, top + toRight, top + toLeft, CoursePart.Bumper));
            faces.Add(new CourseFace(top, top + toLeft, top + toRight, CoursePart.Bumper));
        }

        return [.. faces];
    }

    /// <summary>Makes a box. The middle of its top is at the middle of the world.</summary>
    public static CourseFace[] CreatePlatform(float width, float thickness, float depth)
    {
        float right = width / 2f;
        float near = depth / 2f;
        Vector3 topFarLeft = new(-right, 0f, -near);
        Vector3 topFarRight = new(right, 0f, -near);
        Vector3 topNearLeft = new(-right, 0f, near);
        Vector3 topNearRight = new(right, 0f, near);
        Vector3 down = new(0f, -thickness, 0f);
        return
        [
            .. CreateSide(topNearLeft, topNearRight, topFarRight, topFarLeft),
            .. CreateSide(topFarLeft + down, topFarRight + down, topNearRight + down, topNearLeft + down),
            .. CreateSide(topNearLeft + down, topNearRight + down, topNearRight, topNearLeft),
            .. CreateSide(topFarRight + down, topFarLeft + down, topFarLeft, topFarRight),
            .. CreateSide(topFarLeft + down, topNearLeft + down, topNearLeft, topFarLeft),
            .. CreateSide(topNearRight + down, topFarRight + down, topFarRight, topNearRight),
        ];
    }

    /// <summary>Makes two triangles from four corners. Seen from the front, they run counterclockwise.</summary>
    private static CourseFace[] CreateSide(Vector3 first, Vector3 second, Vector3 third, Vector3 fourth)
    {
        return
        [
            new CourseFace(first, second, third, CoursePart.Platform),
            new CourseFace(first, third, fourth, CoursePart.Platform),
        ];
    }

    /// <summary>
    /// Finds points on a level circle with a radius of 1, counterclockwise when seen from above. It does without sine and cosine,
    /// because those can differ in the last digit between computers, and then a run would not end the same way everywhere.
    /// </summary>
    private static Vector3[] CreateCircle()
    {
        Vector3[] points = [Vector3.UnitZ, Vector3.UnitX, -Vector3.UnitZ, -Vector3.UnitX];

        for (int doubling = 0; doubling < CircleDoublings; doubling++)
        {
            points = [.. points.SelectMany((point, index) => new[] { point, FindMiddle(point, points[(index + 1) % points.Length]) })];
        }

        return points;
    }

    private static Vector3 FindMiddle(Vector3 first, Vector3 second)
    {
        float x = first.X + second.X;
        float z = first.Z + second.Z;
        float length = MathF.Sqrt((x * x) + (z * z));
        return new Vector3(x / length, 0f, z / length);
    }
}
