using Shvlchck.Core;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Art;
using Shvlchck.Games.DeepSett.Art.Figures;
using Shvlchck.Games.DeepSett.Art.Scenery;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests.Art;

/// <summary>What the art program draws from the text files, once for all tests, and how to compare it with the saved files.</summary>
internal static class ArtPictures
{
    private const string Command = "dotnet run -c Release --project games/DeepSett/art -- games/DeepSett";

    /// <summary>Another processor can round a place a tiny bit differently, and a pixel at an edge then changes.</summary>
    private const double SmallShareOfPixels = 0.0005;

    private static readonly Lazy<WorldArt> DrawnWorld = new(() => Draw("world", WorldArt.Draw));
    private static readonly Lazy<IReadOnlyDictionary<string, MotionSheet>> DrawnFigures = new(() => Draw("figures", FigureSheets.Draw));

    public static WorldArt World => DrawnWorld.Value;

    public static IReadOnlyDictionary<string, MotionSheet> Figures => DrawnFigures.Value;

    public static string GameFolder { get; } = Path.Combine(SavedSchema.FindRepository(), "games", "DeepSett");

    /// <summary>A picture that somebody changed by hand would be lost the next time.</summary>
    public static void AssertIsSaved(Image drawn, string fileName)
    {
        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        Image saved = Image.Load(data, fileName);
        Assert.True((drawn.Width, drawn.Height) == (saved.Width, saved.Height), $"The size of {fileName} is old. Run:\n{Command}");

        int differentPixels = ListPixels(drawn).Zip(ListPixels(saved)).Count(pair => pair.First != pair.Second);

        Assert.True(
            differentPixels <= SmallShareOfPixels * drawn.Width * drawn.Height,
            $"{fileName} does not match the text files in {differentPixels} pixels. Run:\n{Command}");
    }

    public static void AssertIsSaved(string text, string fileName)
    {
        string saved = File.ReadAllText(Path.Combine(GameFolder, "src", "data", fileName)).ReplaceLineEndings("\n");
        Assert.True(text == saved, $"{fileName} does not match the text files. Run:\n{Command}");
    }

    /// <summary>Copies the text files of a folder, for a test that puts a mistake in one of them.</summary>
    public static void CopyTextFiles(string folder, string copy)
    {
        foreach (string file in Directory.EnumerateFiles(Path.Combine(GameFolder, "art", folder)))
        {
            File.Copy(file, Path.Combine(copy, Path.GetFileName(file)));
        }
    }

    public static IEnumerable<Color> ListPixels(Image picture)
    {
        return ListPixels(picture, 0, 0, picture.Width, picture.Height);
    }

    public static IEnumerable<Color> ListPixels(Image picture, int x, int y, int width, int height)
    {
        return Enumerable.Range(0, width * height).Select(index => picture.GetPixel(x + (index % width), y + (index / width)));
    }

    private static T Draw<T>(string folder, Func<GameData, T> draw)
    {
        using GameData data = GameData.OpenFolder(Path.Combine(GameFolder, "art", folder));
        return draw(data);
    }
}
