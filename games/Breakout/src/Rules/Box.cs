using System.Numerics;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>An upright rectangle.</summary>
internal readonly record struct Box(float Left, float Bottom, float Right, float Top)
{
    public Vector2 Center => new((Left + Right) / 2f, (Bottom + Top) / 2f);

    public Vector2 Size => new(Right - Left, Top - Bottom);

    /// <summary>Moves every side outward.</summary>
    public Box Grow(float distance)
    {
        return new Box(Left - distance, Bottom - distance, Right + distance, Top + distance);
    }

    /// <summary>Says whether a point is inside. A point exactly on a side is not.</summary>
    public bool Contains(Vector2 point)
    {
        return point.X > Left && point.X < Right && point.Y > Bottom && point.Y < Top;
    }
}
