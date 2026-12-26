using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>Lengths and directions on the ground, with plain arithmetic that gives the same result on every computer.</summary>
internal static class Ground
{
    public static float GetLength(Vector2 way)
    {
        return MathF.Sqrt((way.X * way.X) + (way.Y * way.Y));
    }

    /// <summary>Gives a way of one tile in the same direction.</summary>
    /// <param name="way">The way.</param>
    /// <param name="otherwise">What to give when the way has no length, and so no direction.</param>
    public static Vector2 GetDirection(Vector2 way, Vector2 otherwise)
    {
        float length = GetLength(way);
        return length > 0f ? way / length : otherwise;
    }

    /// <summary>Finds how much of a way goes into a direction.</summary>
    public static float GetPart(Vector2 way, Vector2 direction)
    {
        return (way.X * direction.X) + (way.Y * direction.Y);
    }
}
