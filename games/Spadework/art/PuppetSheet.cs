using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art;

/// <summary>All pictures of a puppet in one image, and which of them belong to which movement.</summary>
/// <param name="Picture">The image. Each movement begins at the left of a new row.</param>
/// <param name="Puppet">The sizes of the puppet.</param>
/// <param name="Motions">The movements.</param>
/// <param name="Cells">For each movement, the place of every picture in the image, counted row by row.</param>
internal sealed record PuppetSheet(
    Image Picture,
    PuppetFile Puppet,
    IReadOnlyDictionary<string, Motion> Motions,
    IReadOnlyDictionary<string, IReadOnlyList<int>> Cells)
{
    private const int Columns = 16;

    /// <summary>Draws everything that the text files describe.</summary>
    /// <param name="data">The folder with the text files.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static PuppetSheet Draw(GameData data)
    {
        PuppetFile puppet = data.Read(PuppetFile.FileName, PuppetFile.Format);
        ColorsFile colors = data.Read(ColorsFile.FileName, ColorsFile.Format);
        IReadOnlyDictionary<string, Motion> motions = MotionLibrary.Read(data);
        PuppetPlayer player = new(puppet, motions);
        PuppetPainter painter = new(puppet, colors);

        List<Image> cells = [];
        Dictionary<string, IReadOnlyList<int>> cellsByMotion = [];

        foreach (string name in motions.Keys.Order(StringComparer.Ordinal))
        {
            IEnumerable<Image> pictures = player.Play(name).AsParallel().AsOrdered().Select(posed => DrawFrame(posed, painter, puppet, colors));
            cellsByMotion.Add(name, AddCells(cells, pictures));

            // Every movement begins in a new row, so a person finds it in the image.
            while (cells.Count % Columns != 0)
            {
                cells.Add(new Image(puppet.Frame.Width, puppet.Frame.Height));
            }
        }

        return new PuppetSheet(Join(cells, puppet.Frame), puppet, motions, cellsByMotion);
    }

    /// <summary>Adds the pictures of a movement, but each different one only once.</summary>
    private static List<int> AddCells(List<Image> cells, IEnumerable<Image> pictures)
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

        return places;
    }

    private static Image DrawFrame(PosedPicture posed, PuppetPainter painter, PuppetFile puppet, ColorsFile colors)
    {
        Image image = new(puppet.Frame.Width, puppet.Frame.Height);
        painter.Draw(posed).Paint(image, 0, 0, colors, posed.IsMirrored);
        return image;
    }

    private static Image Join(List<Image> cells, FrameSize size)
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
}
