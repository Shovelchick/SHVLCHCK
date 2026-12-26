using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;

namespace Shvlchck.DeepSett.Tests.Art;

/// <summary>How the pictures of many movements are packed into one image.</summary>
public sealed class CellCollectorTests
{
    private const int Columns = 4;

    [Fact]
    public void ADenseImageHasNoEmptyPlacesAndEachPictureOnlyOnce()
    {
        CellCollector cells = new(new FrameSize { Width = 2, Height = 3, FeetX = 1, FeetY = 2 }, Columns, isDense: true);

        Assert.Equal([0, 1, 0], cells.Add(CreatePictures(10, 20, 10)));
        Assert.Equal([2, 1, 3, 4], cells.Add(CreatePictures(30, 20, 40, 50)));

        Image sheet = cells.Join();
        Assert.Equal((8, 6), (sheet.Width, sheet.Height));
        Assert.Equal([10, 20, 30, 40, 50, 0, 0, 0], ReadShades(sheet));
    }

    /// <summary>Spadework's image is like this, so that a person finds a movement at the start of a row.</summary>
    [Fact]
    public void OtherwiseEachMovementBeginsInANewRow()
    {
        CellCollector cells = new(new FrameSize { Width = 2, Height = 3, FeetX = 1, FeetY = 2 }, Columns);

        Assert.Equal([0, 1, 0], cells.Add(CreatePictures(10, 20, 10)));
        Assert.Equal([4, 5], cells.Add(CreatePictures(30, 20)));

        Assert.Equal([10, 20, 0, 0, 30, 20, 0, 0], ReadShades(cells.Join()));
    }

    /// <summary>Makes pictures of 2 by 3 pixels, each in one shade of red.</summary>
    private static Image[] CreatePictures(params int[] shades)
    {
        return [.. shades.Select(shade =>
        {
            Image picture = new(2, 3);

            for (int index = 0; index < 6; index++)
            {
                picture.SetPixel(index % 2, index / 2, new Color(shade / 255f, 0f, 0f));
            }

            return picture;
        })];
    }

    /// <summary>Reads the shade at the last pixel of every place, row by row.</summary>
    private static IEnumerable<int> ReadShades(Image sheet)
    {
        return Enumerable.Range(0, sheet.Height / 3 * Columns)
            .Select(place => (int)MathF.Round(sheet.GetPixel((place % Columns * 2) + 1, (place / Columns * 3) + 2).Red * 255f));
    }
}
