using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art.Figures;

/// <summary>All pictures of a figure, and what they were made from.</summary>
/// <param name="Name">The name of its file.</param>
/// <param name="Sheet">The pictures.</param>
/// <param name="Figure">The figure.</param>
internal sealed record FigureSheet(string Name, MotionSheet Sheet, Figure Figure)
{
    private const string FileExtension = ".json";

    /// <summary>Draws the figures of all files in a folder.</summary>
    /// <param name="data">The folder.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static IReadOnlyList<FigureSheet> DrawAll(GameData data)
    {
        ColorsFile colors = data.Read(ColorsFile.FileName, ColorsFile.Format);
        return
        [
            .. data.FileNames
                .Where(name => name.EndsWith(FileExtension, StringComparison.Ordinal) && name != ColorsFile.FileName)
                .Order(StringComparer.Ordinal)
                .Select(name => Draw(data, name, colors)),
        ];
    }

    private static FigureSheet Draw(GameData data, string fileName, ColorsFile colors)
    {
        FigureFile file = data.Read(fileName, FigureFile.Format);

        if (new FigureCheck(file, colors).FindMistake() is string mistake)
        {
            throw new ShvlchckException(MotionLibrary.ErrorCode, $"{fileName}: {mistake}");
        }

        Figure figure = new(file);
        FigurePainter painter = new(figure, colors);
        CellCollector cells = new(file.Frame);
        List<SheetMotion> motions = [];

        foreach ((string name, FigureMotion motion) in file.Motions.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            IEnumerable<Image> pictures = Enumerable.Range(0, motion.Frames).Select(frame => painter.Draw(name, frame));
            motions.Add(new SheetMotion(name, motion, cells.Add(pictures)));
        }

        return new FigureSheet(fileName[..^FileExtension.Length], new MotionSheet(cells.Join(), file.Frame, motions), figure);
    }
}
