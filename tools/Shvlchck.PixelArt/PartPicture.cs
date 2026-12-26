using System.Numerics;

namespace Shvlchck.PixelArt;

/// <summary>One part of the puppet, before it goes onto the picture. A pixel is either in it or not, so its edges are clean.</summary>
internal sealed class PartPicture(PixelGrid grid)
{
    private static readonly (int X, int Y)[] Neighbors = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    private readonly Ink?[] inks = new Ink?[grid.Width * grid.Height];

    public Ink? this[int x, int y] => grid.Contains(x, y) ? inks[(y * grid.Width) + x] : null;

    /// <summary>Gives an ink to every pixel for which there is one.</summary>
    /// <param name="points">Points around which the shape is. Pixels far away from all of them are not looked at.</param>
    /// <param name="margin">How far the shape reaches beyond the points.</param>
    /// <param name="findInk">Finds the ink at a place, or null when the shape does not cover it.</param>
    public void Fill(IReadOnlyList<Vector2> points, float margin, Func<Vector2, Ink?> findInk)
    {
        Vector2 reach = new(margin + 1f);
        (int left, int bottom) = grid.FindPixel(points.Aggregate(Vector2.Min) - reach);
        (int right, int top) = grid.FindPixel(points.Aggregate(Vector2.Max) + reach);

        for (int y = Math.Max(top, 0); y <= Math.Min(bottom, grid.Height - 1); y++)
        {
            for (int x = Math.Max(left, 0); x <= Math.Min(right, grid.Width - 1); x++)
            {
                if (findInk(grid.GetPlace(x, y)) is Ink ink)
                {
                    inks[(y * grid.Width) + x] = ink;
                }
            }
        }
    }

    /// <summary>Draws a line, one pixel wide, only where the part already is.</summary>
    public void DrawLineInside(Vector2 from, Vector2 to, Ink ink)
    {
        foreach ((int x, int y) in FindPixelsOfLine(grid.FindPixel(from), grid.FindPixel(to)))
        {
            if (this[x, y] is not null)
            {
                inks[(y * grid.Width) + x] = ink;
            }
        }
    }

    public void SetPixel(int x, int y, Ink ink)
    {
        if (grid.Contains(x, y))
        {
            inks[(y * grid.Width) + x] = ink;
        }
    }

    /// <summary>
    /// Takes away single pixels that stick out of a straight edge, and fills single gaps. They appear when a shape is turned, and
    /// they flicker while it moves.
    /// </summary>
    public void CleanEdges()
    {
        List<(int X, int Y, Ink? Ink)> changes = [];

        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                (int filledCount, (int X, int Y) first) = FindFilledNeighbors(x, y);

                if (this[x, y] is not null && filledCount == 1 && IsOnEdge(x, y, first))
                {
                    changes.Add((x, y, null));
                }
                else if (this[x, y] is null && filledCount == 3)
                {
                    changes.Add((x, y, this[x + first.X, y + first.Y]));
                }
            }
        }

        foreach ((int x, int y, Ink? ink) in changes)
        {
            if (grid.Contains(x, y))
            {
                inks[(y * grid.Width) + x] = ink;
            }
        }
    }

    /// <summary>Counts the pixels of the part beside a pixel, and gives the way to the first of them.</summary>
    private (int Count, (int X, int Y) First) FindFilledNeighbors(int x, int y)
    {
        int count = 0;
        (int X, int Y) first = default;

        foreach ((int X, int Y) step in Neighbors)
        {
            if (this[x + step.X, y + step.Y] is null)
            {
                continue;
            }

            first = count == 0 ? step : first;
            count++;
        }

        return (count, first);
    }

    /// <summary>Says whether the part goes on to both sides below a pixel, so that the pixel is a bump and not the end of a line.</summary>
    private bool IsOnEdge(int x, int y, (int X, int Y) below)
    {
        return this[x + below.X + below.Y, y + below.Y + below.X] is not null && this[x + below.X - below.Y, y + below.Y - below.X] is not null;
    }

    /// <summary>Walks along the longer direction one pixel at a time, so the line has no gaps and no thick places.</summary>
    private static IEnumerable<(int X, int Y)> FindPixelsOfLine((int X, int Y) from, (int X, int Y) to)
    {
        int steps = Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y));

        for (int step = 0; step <= steps; step++)
        {
            float share = steps == 0 ? 0f : (float)step / steps;
            yield return (
                (int)MathF.Round(float.Lerp(from.X, to.X, share)),
                (int)MathF.Round(float.Lerp(from.Y, to.Y, share)));
        }
    }
}
