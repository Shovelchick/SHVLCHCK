using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The ground that the shovel hits: a circle around the hero that is cut off in a straight line behind her.</summary>
/// <param name="Middle">The middle of the circle.</param>
/// <param name="Ahead">Where she looks. It goes along one of the axes and is one tile long.</param>
/// <param name="Reach">How far the circle goes, in tiles.</param>
/// <param name="Behind">How far behind the middle it is cut off, in tiles.</param>
internal readonly record struct SwingArea(Vector2 Middle, Vector2 Ahead, float Reach, float Behind)
{
    /// <summary>Finds the place of a box that the blade hits first.</summary>
    /// <returns>The nearest place inside the area, or null when no part of the box is inside.</returns>
    public Vector2? FindHit(in GroundBox box)
    {
        GroundBox ahead = CutOffBehind(box);

        if (ahead.Size.X <= 0f || ahead.Size.Y <= 0f)
        {
            return null;
        }

        Vector2 nearest = ahead.FindNearest(Middle);
        return Ground.GetLength(nearest - Middle) < Reach ? nearest : null;
    }

    private GroundBox CutOffBehind(in GroundBox box)
    {
        Vector2 edge = Middle - (Ahead * Behind);
        Vector2 lowerLeft = new(
            Ahead.X > 0f ? MathF.Max(box.LowerLeft.X, edge.X) : box.LowerLeft.X,
            Ahead.Y > 0f ? MathF.Max(box.LowerLeft.Y, edge.Y) : box.LowerLeft.Y);
        Vector2 upperRight = new(
            Ahead.X < 0f ? MathF.Min(box.UpperRight.X, edge.X) : box.UpperRight.X,
            Ahead.Y < 0f ? MathF.Min(box.UpperRight.Y, edge.Y) : box.UpperRight.Y);
        return new GroundBox(lowerLeft, upperRight);
    }
}
