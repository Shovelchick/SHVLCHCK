using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Drawing;

/// <summary>Makes the picture that is wrapped around the marble.</summary>
internal static class MarblePattern
{
    private const int PixelsPerField = 32;

    public static Image Create(MarbleLook look)
    {
        Image image = new(look.FieldsAround * PixelsPerField, look.FieldsDown * PixelsPerField);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                bool isFirst = ((x / PixelsPerField) + (y / PixelsPerField)) % 2 == 0;
                image.SetPixel(x, y, isFirst ? look.FirstColor : look.SecondColor);
            }
        }

        return image;
    }
}
