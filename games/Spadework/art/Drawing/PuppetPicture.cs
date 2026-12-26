using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art.Drawing;

/// <summary>A place around which a part has no line, because it grows out of what is below.</summary>
internal readonly record struct OpenPlace(Vector2 Center, float Radius);

/// <summary>One picture of the whole puppet. The parts are put on it from the back to the front.</summary>
internal sealed class PuppetPicture(PixelGrid grid)
{
    private static readonly (int X, int Y)[] Neighbors = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    private readonly Ink?[,] inks = new Ink?[grid.Width, grid.Height];

    /// <summary>Puts a part in front of the others.</summary>
    /// <param name="part">The part.</param>
    /// <param name="hasLine">Whether a thin line separates it from what is behind it.</param>
    /// <param name="openPlace">Where it has no line.</param>
    public void Add(PartPicture part, bool hasLine = true, OpenPlace? openPlace = null)
    {
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (part[x, y] is Ink ink)
                {
                    inks[x, y] = ink;
                }
                else if (hasLine && FindNeighbor(part, x, y) is Ink neighbor && !IsOpen(openPlace, x, y))
                {
                    inks[x, y] = neighbor with { Tone = Tone.Line };
                }
            }
        }
    }

    /// <summary>Copies the picture into a part of an image, with the line around the whole puppet.</summary>
    public void Paint(Image image, int left, int top, ColorsFile colors, bool isMirrored)
    {
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (inks[x, y] is Ink ink)
                {
                    int imageX = isMirrored ? grid.Width - 1 - x : x;
                    Color color = ink.Tone == Tone.Line && IsAtEdge(x, y) ? colors.Outline : colors.Materials[ink.Material].Get(ink.Tone);
                    image.SetPixel(left + imageX, top + y, color);
                }
            }
        }
    }

    private static Ink? FindNeighbor(PartPicture part, int x, int y)
    {
        foreach ((int stepX, int stepY) in Neighbors)
        {
            if (part[x + stepX, y + stepY] is Ink ink)
            {
                return ink;
            }
        }

        return null;
    }

    private bool IsOpen(OpenPlace? openPlace, int x, int y)
    {
        return openPlace is OpenPlace place
            && inks[x, y] is not null
            && Vector2.Distance(grid.GetPlace(x, y), place.Center) < place.Radius;
    }

    private bool IsAtEdge(int x, int y)
    {
        return Neighbors.Any(step => !grid.Contains(x + step.X, y + step.Y) || inks[x + step.X, y + step.Y] is null);
    }
}
