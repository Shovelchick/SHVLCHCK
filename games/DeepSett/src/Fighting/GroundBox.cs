using System.Numerics;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The part of the ground that somebody covers. Only this decides who hits whom, and not the pictures above it.</summary>
/// <param name="LowerLeft">Its lower left corner, in tiles.</param>
/// <param name="UpperRight">Its upper right corner, in tiles.</param>
internal readonly record struct GroundBox(Vector2 LowerLeft, Vector2 UpperRight)
{
    public Vector2 Middle => (LowerLeft + UpperRight) / 2f;

    public Vector2 Size => UpperRight - LowerLeft;

    /// <summary>Gives the box of somebody whose feet are at a place.</summary>
    public static GroundBox At(Vector2 feet, BoxSize size)
    {
        float halfWidth = size.TilesWide / 2f;
        return new GroundBox(feet - new Vector2(halfWidth, 0f), feet + new Vector2(halfWidth, size.TilesHigh));
    }

    /// <summary>Gives a square box around a place.</summary>
    public static GroundBox Around(Vector2 middle, float size)
    {
        Vector2 half = new(size / 2f);
        return new GroundBox(middle - half, middle + half);
    }

    /// <summary>Gives a box that is larger on every side.</summary>
    public GroundBox Grow(float tiles)
    {
        return new GroundBox(LowerLeft - new Vector2(tiles), UpperRight + new Vector2(tiles));
    }

    /// <summary>Says whether two boxes share a part of the ground. Boxes that only touch each other do not.</summary>
    public bool Overlaps(in GroundBox other)
    {
        return LowerLeft.X < other.UpperRight.X && other.LowerLeft.X < UpperRight.X
            && LowerLeft.Y < other.UpperRight.Y && other.LowerLeft.Y < UpperRight.Y;
    }

    /// <summary>Gives the point of the box that is nearest to a place.</summary>
    public Vector2 FindNearest(Vector2 place)
    {
        return new Vector2(
            MathF.Min(MathF.Max(place.X, LowerLeft.X), UpperRight.X),
            MathF.Min(MathF.Max(place.Y, LowerLeft.Y), UpperRight.Y));
    }
}
