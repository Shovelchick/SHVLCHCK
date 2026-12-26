using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Art.Figures;

/// <summary>All pictures of the animals and the villagers.</summary>
internal static class FigureSheets
{
    private const string FileExtension = ".json";

    /// <summary>With this many pictures beside each other, every sheet stays small enough for every graphics card.</summary>
    private const int SheetColumns = 48;

    /// <summary>Draws every figure in a folder. The name of a figure is the name of its file.</summary>
    /// <param name="data">The folder with the text files.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static IReadOnlyDictionary<string, MotionSheet> Draw(GameData data)
    {
        ColorsFile colors = data.Read(ColorsFile.FileName, ColorsFile.Format);

        // Drawing takes a while, so all files are checked before it begins.
        (string Name, FigureFile File)[] figures =
        [
            .. data.FileNames
                .Where(name => name.EndsWith(FileExtension, StringComparison.Ordinal) && name != ColorsFile.FileName)
                .Order(StringComparer.Ordinal)
                .Select(name => (name[..^FileExtension.Length], ReadChecked(data, name, colors))),
        ];
        return figures.ToDictionary(figure => figure.Name, figure => Draw(figure.File, colors));
    }

    private static FigureFile ReadChecked(GameData data, string fileName, ColorsFile colors)
    {
        FigureFile file = data.Read(fileName, FigureFile.Format);

        if (new FigureCheck(file, colors).FindMistakes().ToList() is { Count: > 0 } mistakes)
        {
            throw new ShvlchckException(
                MotionLibrary.ErrorCode, string.Join(Environment.NewLine, mistakes.Select(mistake => $"{fileName}: {mistake}")));
        }

        return file;
    }

    private static MotionSheet Draw(FigureFile file, ColorsFile colors)
    {
        FigurePainter painter = new(new Figure(file), colors);
        CellCollector cells = new(file.Frame, SheetColumns, isDense: true);
        IReadOnlyList<View> views = file.Sides == Sides.Four ? View.Four : View.All;
        var seen = file.Motions
            .OrderBy(motion => motion.Key, StringComparer.Ordinal)
            .SelectMany(motion => views.Select(view => (Name: motion.Key, Motion: motion.Value, View: view)));

        // Each movement from each side is work for one processor core, and the pictures are then collected in order.
        List<SheetMotion> drawn =
        [
            .. seen.AsParallel().AsOrdered()
                .Select(entry => (entry.Name, entry.Motion, entry.View, Pictures: DrawPictures(entry.Name, entry.Motion.Frames, entry.View)))
                .AsSequential()
                .Select(entry => new SheetMotion(
                    PersonSheets.GetName(entry.Name, entry.View), new FigureTiming(entry.Motion, entry.View), cells.Add(entry.Pictures))),
        ];
        return new MotionSheet(cells.Join(), file.Frame, drawn);

        Image[] DrawPictures(string motion, int frames, View view)
        {
            return [.. Enumerable.Range(0, frames).Select(frame => painter.Draw(motion, frame, view))];
        }
    }
}

/// <summary>When the pictures of a movement show. What follows is seen from the same side.</summary>
/// <param name="motion">The movement.</param>
/// <param name="view">The side.</param>
internal sealed class FigureTiming(FigureMotion motion, View view) : IMotionTiming
{
    public int Frames => motion.Frames;

    public int? FramesPerSecond => motion.FramesPerSecond;

    public float? PixelsPerFrame => motion.PixelsPerFrame;

    public float? PixelsPerSecond => motion.PixelsPerSecond;

    public bool Repeats => motion.Repeats;

    public NextMotion? Next => motion.Next is NextMotion next ? next with { Motion = PersonSheets.GetName(next.Motion, view) } : null;

    public IReadOnlyList<Moment> Moments => motion.Moments;
}
