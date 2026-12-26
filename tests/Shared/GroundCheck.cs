using System.Numerics;
using Shvlchck.TileMaps;

namespace Shvlchck.Tests.Shared;

/// <summary>Says whether a box is inside the ground. It calculates with real numbers and shares nothing with the movement.</summary>
/// <remarks>
/// The middle of the box stands on slopes, so its lower corners may reach into the ground there, by as much as they are away from
/// the middle. But they may do so only in ground on which the middle can walk without a step. No other part of the box may be in
/// the ground, and no part at all of a box that is wider than one tile.
/// </remarks>
internal static class GroundCheck
{
    private const int SubpixelsPerTile = 512;

    /// <summary>The movement rounds the height of a slope up to whole subpixels.</summary>
    private const double Tolerance = 1.01 / SubpixelsPerTile;

    /// <summary>The ground of each shape, as its heights at the left and the right. Empty tiles are not here.</summary>
    private static readonly Dictionary<TileShape, (double Left, double Right)> Heights = new()
    {
        [TileShape.Solid] = (1, 1),
        [TileShape.Ledge] = (1, 1),
        [TileShape.SteepUpRight] = (0, 1),
        [TileShape.SteepUpLeft] = (1, 0),
        [TileShape.GentleUpRightLow] = (0, 0.5),
        [TileShape.GentleUpRightHigh] = (0.5, 1),
        [TileShape.GentleUpLeftHigh] = (1, 0.5),
        [TileShape.GentleUpLeftLow] = (0.5, 0),
    };

    public static bool IsInsideGround(TileMap map, float width, float height, Vector2 feet)
    {
        double left = feet.X - (width / 2.0);
        double right = feet.X + (width / 2.0);

        for (int column = (int)Math.Floor(left); column < right; column++)
        {
            for (int row = (int)Math.Floor(feet.Y); row < feet.Y + height - Tolerance; row++)
            {
                TileShape shape = map.GetShape(column, row);

                if (shape != TileShape.Ledge && Heights.TryGetValue(shape, out (double Left, double Right) heights))
                {
                    bool mayReachIn = width <= 1f && CanMiddleWalkThere(map, feet, column, row, heights);

                    if (GetPlacesToCheck(column, left, right, feet.X).Any(x => IsCovered(x, column, row, heights, feet, mayReachIn)))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private static bool IsCovered(double x, int column, int row, (double Left, double Right) heights, Vector2 feet, bool mayReachIn)
    {
        double ground = row + double.Lerp(heights.Left, heights.Right, x - column);
        double bottomOfBox = feet.Y + (mayReachIn ? Math.Abs(x - feet.X) : 0.0);
        return ground > row && ground > bottomOfBox + Tolerance;
    }

    /// <summary>Every line here is straight, so the deepest place is at an end of a line.</summary>
    private static IEnumerable<double> GetPlacesToCheck(int column, double left, double right, double middle)
    {
        // The sides of a wall and a box may touch, so the ends are a little inside.
        double from = Math.Max(left, column) + Tolerance;
        double to = Math.Min(right, column + 1) - Tolerance;

        if (from <= to)
        {
            yield return from;
            yield return to;
        }

        if (middle > from && middle < to)
        {
            yield return middle;
        }
    }

    /// <summary>
    /// Says whether there is no step up between the middle of the box and the ground of a tile. That is so when the tile is below
    /// the middle, when its ground begins no higher than the feet, and when the ground below the middle leads up to it.
    /// </summary>
    private static bool CanMiddleWalkThere(TileMap map, Vector2 feet, int column, int row, (double Left, double Right) heights)
    {
        int middleColumn = (int)Math.Floor(feet.X);

        if (column == middleColumn)
        {
            return true;
        }

        bool isAtRight = column > middleColumn;
        double meetingHeight = row + (isAtRight ? heights.Left : heights.Right);

        return meetingHeight <= feet.Y + Tolerance || Enumerable.Range(row - 1, 3).Any(middleRow =>
            Heights.TryGetValue(map.GetShape(middleColumn, middleRow), out (double Left, double Right) middle)
            && middleRow + (isAtRight ? middle.Right : middle.Left) == meetingHeight);
    }
}
