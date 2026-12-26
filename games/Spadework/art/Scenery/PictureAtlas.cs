using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Puts many small pictures into one large one, row by row.</summary>
internal sealed class PictureAtlas
{
    private const int Width = 512;

    /// <summary>The empty space between two pictures, so that a person can tell them apart.</summary>
    private const int Gap = 4;

    private readonly List<(InkPicture Picture, int X, int Y)> pictures = [];
    private int nextX;
    private int rowTop;
    private int rowBottom;

    /// <summary>Adds a picture and gives the place of its upper left corner.</summary>
    public (int X, int Y) Add(InkPicture picture)
    {
        if (nextX > 0 && nextX + picture.Width > Width)
        {
            StartRow();
        }

        (int x, int y) = (nextX, rowTop);
        pictures.Add((picture, x, y));
        nextX += picture.Width + Gap;
        rowBottom = Math.Max(rowBottom, rowTop + picture.Height + Gap);
        return (x, y);
    }

    /// <summary>Begins a new row, so that what belongs together stands together.</summary>
    public void StartRow()
    {
        nextX = 0;
        rowTop = rowBottom;
    }

    public Image Paint(WorldColorsFile colors)
    {
        Image image = new(Width, rowBottom);

        foreach ((InkPicture picture, int x, int y) in pictures)
        {
            picture.Paint(image, x, y, colors);
        }

        return image;
    }
}
