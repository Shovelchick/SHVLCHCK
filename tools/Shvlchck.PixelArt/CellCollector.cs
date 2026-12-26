using Shvlchck.Graphics;

namespace Shvlchck.PixelArt;

/// <summary>Puts pictures of the same size into one image, row by row.</summary>
/// <param name="size">The size of each picture.</param>
/// <param name="columns">How many pictures are beside each other.</param>
/// <param name="isDense">
/// Whether no place stays empty, and pictures that two movements share are there once. Many short movements then fit in one image.
/// Otherwise every movement begins in a new row, so a person finds it in the image.
/// </param>
internal sealed class CellCollector(FrameSize size, int columns = 16, bool isDense = false)
{
    private readonly List<Image> cells = [];
    private readonly Dictionary<string, int> known = [];

    /// <summary>Adds the pictures of a movement, but each different one only once.</summary>
    /// <returns>The place of each picture in the image, counted row by row.</returns>
    public IReadOnlyList<int> Add(IEnumerable<Image> pictures)
    {
        List<int> places = [.. pictures.AsParallel().AsOrdered().Select(DescribeContents).AsSequential().Select(FindOrAdd)];

        if (!isDense)
        {
            known.Clear();
            FillRow();
        }

        return places;
    }

    /// <summary>Makes the image.</summary>
    public Image Join()
    {
        FillRow();
        Image sheet = new(columns * size.Width, cells.Count / columns * size.Height);

        for (int index = 0; index < cells.Count; index++)
        {
            for (int y = 0; y < size.Height; y++)
            {
                for (int x = 0; x < size.Width; x++)
                {
                    sheet.SetPixel((index % columns * size.Width) + x, (index / columns * size.Height) + y, cells[index].GetPixel(x, y));
                }
            }
        }

        return sheet;
    }

    private static (Image Picture, string Contents) DescribeContents(Image picture)
    {
        return (picture, Convert.ToBase64String(picture.ToPng()));
    }

    private int FindOrAdd((Image Picture, string Contents) described)
    {
        if (!known.TryGetValue(described.Contents, out int place))
        {
            place = cells.Count;
            known.Add(described.Contents, place);
            cells.Add(described.Picture);
        }

        return place;
    }

    private void FillRow()
    {
        while (cells.Count % columns != 0)
        {
            cells.Add(new Image(size.Width, size.Height));
        }
    }
}
