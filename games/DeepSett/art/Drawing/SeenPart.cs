using System.Numerics;

namespace Shvlchck.Games.DeepSett.Art.Drawing;

/// <summary>A place around which a part has no line, because it grows out of what is below.</summary>
internal readonly record struct OpenPlace(Vector2 Center, float Radius);

/// <summary>One part of the person as it is seen: its pixels, and how near each of them is.</summary>
/// <param name="grid">The pixels of the whole picture.</param>
internal sealed class SeenPart(PixelGrid grid)
{
    /// <summary>What is nowhere is farther away than everything.</summary>
    public const float Nowhere = float.NegativeInfinity;

    private readonly float[] nearness = CreateNowhere(grid.Width * grid.Height);

    /// <summary>Gets the pixels.</summary>
    public PartPicture Picture { get; } = new(grid);

    /// <summary>Gets whether a thin line separates it from what is behind it.</summary>
    public bool HasLine { get; init; } = true;

    /// <summary>Gets where it has no line.</summary>
    public OpenPlace? OpenPlace { get; init; }

    /// <summary>Says how near a pixel is. More is nearer to the viewer.</summary>
    public float GetNearness(int x, int y)
    {
        return Picture[x, y] is null ? Nowhere : nearness[(y * grid.Width) + x];
    }

    /// <summary>Sets a pixel, unless something nearer is there already.</summary>
    public void Add(int x, int y, Ink ink, float newNearness)
    {
        if (grid.Contains(x, y) && newNearness > GetNearness(x, y))
        {
            Picture.SetPixel(x, y, ink);
            nearness[(y * grid.Width) + x] = newNearness;
        }
    }

    /// <summary>Takes away single pixels that stick out and fills single gaps. They flicker while a shape moves.</summary>
    public void CleanEdges()
    {
        Picture.CleanEdges();

        // A filled gap is as near as the nearest pixel beside it.
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (Picture[x, y] is not null && float.IsNegativeInfinity(nearness[(y * grid.Width) + x]))
                {
                    nearness[(y * grid.Width) + x] = FindNearestNeighbor(x, y);
                }
            }
        }
    }

    private static float[] CreateNowhere(int count)
    {
        float[] nearness = new float[count];
        Array.Fill(nearness, Nowhere);
        return nearness;
    }

    private float FindNearestNeighbor(int x, int y)
    {
        return MathF.Max(
            MathF.Max(GetNearness(x - 1, y), GetNearness(x + 1, y)), MathF.Max(GetNearness(x, y - 1), GetNearness(x, y + 1)));
    }
}
