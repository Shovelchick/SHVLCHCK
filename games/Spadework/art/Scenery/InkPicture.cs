using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>A picture made of materials and tones. X goes to the right and Y goes down.</summary>
internal sealed class InkPicture(int width, int height)
{
    private static readonly (int X, int Y)[] Neighbors = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    private readonly Ink?[,] inks = new Ink?[width, height];

    public int Width { get; } = width;

    public int Height { get; } = height;

    /// <summary>Gets whether no pixel is drawn.</summary>
    public bool IsEmpty => inks.Cast<Ink?>().All(ink => ink is null);

    /// <summary>Gets or sets a pixel. Outside the picture there is nothing, and setting a pixel there does nothing.</summary>
    public Ink? this[int x, int y]
    {
        get => Contains(x, y) ? inks[x, y] : null;
        set
        {
            if (Contains(x, y))
            {
                inks[x, y] = value;
            }
        }
    }

    /// <summary>Gives every pixel what a function finds for it.</summary>
    public static InkPicture Draw(int width, int height, Func<int, int, Ink?> findInk)
    {
        InkPicture picture = new(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                picture[x, y] = findInk(x, y);
            }
        }

        return picture;
    }

    /// <summary>Puts a thin line around everything. It has the darkest tone of the material that it touches.</summary>
    public void AddLine()
    {
        List<(int X, int Y, Ink Ink)> line = [];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (this[x, y] is null && FindNeighbor(x, y) is Ink neighbor)
                {
                    line.Add((x, y, neighbor with { Tone = Tone.Line }));
                }
            }
        }

        foreach ((int x, int y, Ink ink) in line)
        {
            this[x, y] = ink;
        }
    }

    /// <summary>Copies the picture into an image.</summary>
    public void Paint(Image image, int left, int top, WorldColorsFile colors)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (inks[x, y] is Ink ink)
                {
                    image.SetPixel(left + x, top + y, colors.Materials[ink.Material].Get(ink.Tone));
                }
            }
        }
    }

    private Ink? FindNeighbor(int x, int y)
    {
        foreach ((int stepX, int stepY) in Neighbors)
        {
            if (this[x + stepX, y + stepY] is Ink ink)
            {
                return ink;
            }
        }

        return null;
    }

    private bool Contains(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }
}
