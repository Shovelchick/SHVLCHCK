using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Art.Drawing;

/// <summary>One picture of the whole person. At every pixel the nearest part shows, and lines separate the parts.</summary>
/// <param name="grid">The pixels.</param>
/// <param name="lineDepth">How much nearer a part has to be than what is behind it, to have a line at its edge.</param>
internal sealed class PersonPicture(PixelGrid grid, float lineDepth)
{
    private static readonly (int X, int Y)[] Neighbors = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    private readonly SeenPart?[,] nearestParts = new SeenPart?[grid.Width, grid.Height];

    public void Add(SeenPart part)
    {
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (part.GetNearness(x, y) > GetNearness(x, y))
                {
                    nearestParts[x, y] = part;
                }
            }
        }
    }

    /// <summary>Makes an image with the colors, and with a line around the whole person.</summary>
    public Image Paint(ColorsFile colors)
    {
        Image image = new(grid.Width, grid.Height);

        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (FindColor(x, y, colors) is Color color)
                {
                    image.SetPixel(x, y, color);
                }
            }
        }

        return image;
    }

    private Color? FindColor(int x, int y, ColorsFile colors)
    {
        SeenPart? part = nearestParts[x, y];

        if (FindLine(x, y) is Ink line)
        {
            bool isAtEdge = part is null || Neighbors.Any(step => GetPart(x + step.X, y + step.Y) is null);
            return isAtEdge ? colors.Outline : colors.Materials[line.Material].Line;
        }

        return part?.Picture[x, y] is Ink ink ? colors.Materials[ink.Material].Get(ink.Tone) : null;
    }

    /// <summary>Finds the nearer part beside a pixel whose edge is here, and gives the ink of its line.</summary>
    private Ink? FindLine(int x, int y)
    {
        SeenPart? part = nearestParts[x, y];
        float nearness = GetNearness(x, y);
        float best = nearness + lineDepth;
        Ink? line = null;

        foreach ((int stepX, int stepY) in Neighbors)
        {
            SeenPart? neighbor = GetPart(x + stepX, y + stepY);
            float neighborNearness = GetNearness(x + stepX, y + stepY);

            if (neighbor is not null
                && neighbor != part
                && neighborNearness > best
                && (part is null || (neighbor.HasLine && !IsOpen(neighbor, x, y))))
            {
                best = neighborNearness;
                line = neighbor.Picture[x + stepX, y + stepY];
            }
        }

        return line;
    }

    private bool IsOpen(SeenPart part, int x, int y)
    {
        return part.OpenPlace is OpenPlace open && Vector2.Distance(grid.GetPlace(x, y), open.Center) < open.Radius;
    }

    private SeenPart? GetPart(int x, int y)
    {
        return grid.Contains(x, y) ? nearestParts[x, y] : null;
    }

    private float GetNearness(int x, int y)
    {
        return GetPart(x, y)?.GetNearness(x, y) ?? SeenPart.Nowhere;
    }
}
