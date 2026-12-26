using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art;
using Shvlchck.Games.DeepSett.Art.Figures;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;

namespace Shvlchck.DeepSett.Tests.Art;

/// <summary>The pictures of the animals and the villagers come from text files.</summary>
public sealed class FigureArtTests
{
    public static TheoryData<string> Names { get; } =
        ["baker", "beekeeper", "boar", "child", "grandmother", "honeyguide", "rat", "smith", "toad"];

    [Fact]
    public void EveryFigureIsTested()
    {
        Assert.Equal(Names.Select(row => row.Data), ArtPictures.Figures.Keys);
    }

    [Theory]
    [MemberData(nameof(Names))]
    public void ThePicturesAndAnimationsMatchTheTextFiles(string name)
    {
        MotionSheet sheet = ArtPictures.Figures[name];
        ArtPictures.AssertIsSaved(sheet.Picture, $"art/{name}.png");
        ArtPictures.AssertIsSaved(AnimationText.Write(sheet, name), $"animations/{name}.json");
    }

    /// <summary>
    /// A tusk that is cut off at the edge of a frame looks broken, half see-through pixels look blurred, and not every graphics card can
    /// load a larger picture.
    /// </summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void EveryPictureIsWholeAndSharpAndNotTooLarge(string name)
    {
        const int MostPixels = 8192;
        MotionSheet sheet = ArtPictures.Figures[name];
        Image picture = sheet.Picture;
        (int width, int height) = (sheet.Frame.Width, sheet.Frame.Height);
        Assert.True(picture.Width <= MostPixels && picture.Height <= MostPixels, $"{name}: {picture.Width} x {picture.Height}");

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                float alpha = picture.GetPixel(x, y).Alpha;
                bool isAtEdge = x % width == 0 || x % width == width - 1 || y % height == 0 || y % height == height - 1;

                if (alpha != 0f && (isAtEdge || alpha != 1f))
                {
                    Assert.Fail($"The pixel {x}, {y} of art/{name}.png is {(isAtEdge ? "cut off" : "half see-through")}.");
                }
            }
        }
    }

    /// <summary>A jump between two pictures is what makes a movement look stiff.</summary>
    [Theory]
    [InlineData("rat", "walk")]
    [InlineData("boar", "walk")]
    [InlineData("toad", "walk")]
    [InlineData("honeyguide", "fly")]
    [InlineData("rat", "warn")]
    [InlineData("boar", "warn")]
    [InlineData("toad", "warn")]
    public void EveryPictureIsAnotherOne(string name, string motion)
    {
        foreach (SheetMotion shown in ArtPictures.Figures[name].Motions.Where(entry => entry.Name.StartsWith($"{motion}-", StringComparison.Ordinal)))
        {
            int different = shown.Cells.Distinct().Count();
            Assert.True(different >= shown.Cells.Count * 0.7, $"{name} {shown.Name} has only {different} different pictures of {shown.Cells.Count}.");
        }
    }

    [Theory]
    [InlineData("\"to\": \"front-foot\"", "\"to\": \"paw\"", "'paw'")]
    [InlineData("\"material\": \"", "\"material\": \"no-", "There is no material 'no-")]
    public void AMistakeNamesTheFileAndThePart(string right, string wrong, string expected)
    {
        using TemporaryFolder folder = new();
        ArtPictures.CopyTextFiles("figures", folder.FullPath);
        string path = folder.PathTo("rat.json");
        string content = File.ReadAllText(path);
        int place = content.IndexOf(right, StringComparison.Ordinal);
        Assert.True(place >= 0, $"There is no {right}.");
        File.WriteAllText(path, string.Concat(content.AsSpan(0, place), wrong, content.AsSpan(place + right.Length)));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => FigureSheets.Draw(data));

        Assert.Equal(MotionLibrary.ErrorCode, mistake.Code);
        Assert.Contains("rat.json: ", mistake.Message, StringComparison.Ordinal);
        Assert.Contains(expected, mistake.Message, StringComparison.Ordinal);
    }
}
