using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art.Drawing;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Art;

/// <summary>All pictures of the person, and the movements that they were made from.</summary>
/// <param name="Sheets">The pictures, by the name of their sheet.</param>
/// <param name="Puppet">The sizes and shapes of her parts.</param>
/// <param name="Colors">The colors.</param>
/// <param name="Motions">The movements, by name.</param>
internal sealed record PersonSheets(
    IReadOnlyDictionary<string, MotionSheet> Sheets,
    PuppetFile Puppet,
    ColorsFile Colors,
    IReadOnlyDictionary<string, Motion> Motions)
{
    /// <summary>With this many pictures beside each other, both sides of every sheet stay below 8192 pixels, which every graphics card can load.</summary>
    private const int SheetColumns = 40;

    /// <summary>Draws everything that the text files describe.</summary>
    /// <param name="data">The folder with the text files.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static PersonSheets Draw(GameData data)
    {
        PuppetFile puppet = data.Read(PuppetFile.FileName, PuppetFile.Format);
        ColorsFile colors = data.Read(ColorsFile.FileName, ColorsFile.Format);
        IReadOnlyDictionary<string, Motion> motions = MotionLibrary.Read(data, [.. puppet.Sheets.Keys]);
        Dictionary<string, MotionSheet> sheets = puppet.Sheets.Keys.ToDictionary(name => name, name => DrawSheet(name, puppet, colors, motions));
        return new PersonSheets(sheets, puppet, colors, motions);
    }

    /// <summary>Gives the name of a movement seen from one side, as the game knows it.</summary>
    public static string GetName(string motion, View view)
    {
        return $"{motion}-{view.Name}";
    }

    private static MotionSheet DrawSheet(
        string sheetName, PuppetFile puppet, ColorsFile colors, IReadOnlyDictionary<string, Motion> motions)
    {
        FrameSize frame = puppet.Sheets[sheetName];
        PersonPainter painter = new(puppet, colors, frame);
        CellCollector cells = new(frame, SheetColumns, isDense: true);
        (Motion Motion, View View)[] seen =
        [
            .. motions.Values
                .Where(motion => motion.File.Sheet == sheetName)
                .OrderBy(motion => motion.Name, StringComparer.Ordinal)
                .SelectMany(motion => motion.Views.Select(view => (motion, view))),
        ];

        // Each movement from each side is work for one processor core, and the cells are then collected in order.
        List<SheetMotion> drawn =
        [
            .. seen.AsParallel().AsOrdered()
                .Select(entry => (entry.Motion, entry.View, Pictures: DrawPictures(entry.Motion, entry.View)))
                .AsSequential()
                .Select(entry => new SheetMotion(
                    GetName(entry.Motion.Name, entry.View), new SeenTiming(entry.Motion, entry.View, motions), cells.Add(entry.Pictures))),
        ];

        return new MotionSheet(cells.Join(), frame, drawn);

        Image[] DrawPictures(Motion motion, View view)
        {
            return [.. new PuppetPlayer(puppet, motions, view).Play(motion.Name).Take(motion.CountFrames(view)).Select(painter.Draw)];
        }
    }
}
