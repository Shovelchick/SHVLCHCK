using Shvlchck.Graphics;

namespace Shvlchck.PixelArt;

/// <summary>Puts many small pictures into one large one, row by row.</summary>
/// <param name="width">The width of the large one.</param>
internal sealed class PictureAtlas(int width = PictureAtlas.UsualWidth)
{
    private const int UsualWidth = 512;

    /// <summary>The empty space between two pictures, so that a person can tell them apart.</summary>
    private const int Gap = 4;

    private readonly List<(InkPicture Picture, int X, int Y)> pictures = [];
    private int nextX;
    private int rowTop;
    private int rowBottom;

    /// <summary>Adds a picture and gives the place of its upper left corner.</summary>
    public (int X, int Y) Add(InkPicture picture)
    {
        if (nextX > 0 && nextX + picture.Width > width)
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

    public Image Paint(IReadOnlyDictionary<string, MaterialColors> materials)
    {
        Image image = new(width, rowBottom);

        foreach ((InkPicture picture, int x, int y) in pictures)
        {
            picture.Paint(image, x, y, materials);
        }

        return image;
    }
}
