using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art;

/// <summary>Puts pictures of the same size into one image, row by row.</summary>
/// <param name="size">The size of each picture.</param>
internal sealed class CellCollector(FrameSize size)
{
    private const int Columns = 16;

    private readonly List<Image> cells = [];

    /// <summary>Adds the pictures of a movement, but each different one only once.</summary>
    /// <returns>The place of each picture in the image, counted row by row.</returns>
    public IReadOnlyList<int> Add(IEnumerable<Image> pictures)
    {
        List<int> places = [];
        Dictionary<string, int> known = [];

        foreach (Image picture in pictures)
        {
            string contents = Convert.ToBase64String(picture.ToPng());

            if (!known.TryGetValue(contents, out int place))
            {
                place = cells.Count;
                known.Add(contents, place);
                cells.Add(picture);
            }

            places.Add(place);
        }

        FillRow();
        return places;
    }

    /// <summary>Makes the image.</summary>
    public Image Join()
    {
        Image sheet = new(Columns * size.Width, cells.Count / Columns * size.Height);

        for (int index = 0; index < cells.Count; index++)
        {
            for (int y = 0; y < size.Height; y++)
            {
                for (int x = 0; x < size.Width; x++)
                {
                    sheet.SetPixel((index % Columns * size.Width) + x, (index / Columns * size.Height) + y, cells[index].GetPixel(x, y));
                }
            }
        }

        return sheet;
    }

    /// <summary>Every movement begins in a new row, so a person finds it in the image.</summary>
    private void FillRow()
    {
        while (cells.Count % Columns != 0)
        {
            cells.Add(new Image(size.Width, size.Height));
        }
    }
}
