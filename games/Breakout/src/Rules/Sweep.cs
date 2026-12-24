using System.Numerics;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>Which way a surface turns the ball around.</summary>
internal enum Bounce
{
    /// <summary>A wall or the side of a brick, which turns left into right.</summary>
    Sideways,

    /// <summary>The top or bottom of something, which turns up into down.</summary>
    Upright,
}

/// <summary>Where a moving point meets a surface.</summary>
/// <param name="Distance">How far the point moves before it gets there.</param>
/// <param name="Bounce">Which way the surface turns it around.</param>
/// <param name="Place">The X of a sideways surface, or the Y of an upright one.</param>
internal readonly record struct Contact(float Distance, Bounce Bounce, float Place);

/// <summary>Finds where a moving point meets a box.</summary>
/// <remarks>
/// It looks at the whole way and not only at the end of it, so nothing is too thin or too fast to be noticed. The ball is
/// treated as a point, and every box is made larger by the ball's radius instead.
/// </remarks>
internal static class Sweep
{
    /// <summary>Returns the first contact, or null when the point misses the box or is leaving it.</summary>
    /// <param name="start">Where the point is.</param>
    /// <param name="direction">Where it goes, with a length of 1.</param>
    /// <param name="box">The box.</param>
    public static Contact? Find(Vector2 start, Vector2 direction, Box box)
    {
        if (box.Contains(start))
        {
            return FindNearestSide(start, direction, box);
        }

        (float enterX, float leaveX) = FindSpan(start.X, direction.X, box.Left, box.Right);
        (float enterY, float leaveY) = FindSpan(start.Y, direction.Y, box.Bottom, box.Top);
        float enter = MathF.Max(enterX, enterY);
        float leave = MathF.Min(leaveX, leaveY);

        if (enter < 0f || enter >= leave)
        {
            return null;
        }

        return enterX > enterY
            ? new Contact(enter, Bounce.Sideways, direction.X > 0f ? box.Left : box.Right)
            : new Contact(enter, Bounce.Upright, direction.Y > 0f ? box.Bottom : box.Top);
    }

    /// <summary>
    /// Handles a point that is already inside. That happens only by a rounding error, so it is just behind one side. Without
    /// this, the ball could slip through a brick.
    /// </summary>
    private static Contact? FindNearestSide(Vector2 start, Vector2 direction, Box box)
    {
        float placeX = direction.X > 0f ? box.Left : box.Right;
        float placeY = direction.Y > 0f ? box.Bottom : box.Top;
        float depthX = MathF.Abs(start.X - placeX);
        float depthY = MathF.Abs(start.Y - placeY);
        float wayOutX = MathF.Abs(start.X - (direction.X > 0f ? box.Right : box.Left));
        float wayOutY = MathF.Abs(start.Y - (direction.Y > 0f ? box.Top : box.Bottom));

        if (MathF.Min(wayOutX, wayOutY) < MathF.Min(depthX, depthY))
        {
            return null;
        }

        return depthX < depthY ? new Contact(0f, Bounce.Sideways, placeX) : new Contact(0f, Bounce.Upright, placeY);
    }

    /// <summary>Gives the distances at which the point is between two parallel sides.</summary>
    private static (float Enter, float Leave) FindSpan(float start, float direction, float low, float high)
    {
        if (direction == 0f)
        {
            bool isBetween = start > low && start < high;
            return isBetween
                ? (float.NegativeInfinity, float.PositiveInfinity)
                : (float.PositiveInfinity, float.NegativeInfinity);
        }

        float toLow = (low - start) / direction;
        float toHigh = (high - start) / direction;
        return direction > 0f ? (toLow, toHigh) : (toHigh, toLow);
    }
}
