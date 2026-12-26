using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Art;
using Shvlchck.Games.Spadework.Art.Figures;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;
using Shvlchck.PixelArt;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Spadework.Tests.Art;

/// <summary>The pictures of the creatures and of everything else in a level come from text files too.</summary>
public sealed class FigureArtTests
{
    private const string Command = "dotnet run --project games/Spadework/art -- games/Spadework";

    /// <summary>Another processor can round a place a tiny bit differently, and a pixel at an edge then changes.</summary>
    private const double SmallShareOfPixels = 0.0005;

    private static readonly string GameFolder = Path.Combine(SavedSchema.FindRepository(), "games", "Spadework");
    private static readonly string FigureFolder = Path.Combine(GameFolder, "art", "pieces");
    private static readonly Lazy<IReadOnlyDictionary<string, FigureSheet>> Sheets = new(DrawSheets);

    [Theory]
    [InlineData("bee")]
    [InlineData("beetle")]
    [InlineData("frog")]
    [InlineData("pieces")]
    public void ThePictureAndTheAnimationsMatchTheTextFiles(string name)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        MotionSheet sheet = Sheets.Value[name].Sheet;
        Image saved = Image.Load(data, $"art/{name}.png");
        Assert.True(
            (sheet.Picture.Width, sheet.Picture.Height) == (saved.Width, saved.Height), $"The size of art/{name}.png is old. Run:\n{Command}");
        int differentPixels = EnumeratePixels(saved).Count(pixel => sheet.Picture.GetPixel(pixel.X, pixel.Y) != saved.GetPixel(pixel.X, pixel.Y));
        Assert.True(
            differentPixels <= SmallShareOfPixels * saved.Width * saved.Height,
            $"art/{name}.png does not match the text files in {differentPixels} pixels. Run:\n{Command}");

        string animations = File.ReadAllText(Path.Combine(GameFolder, "src", "data", "animations", $"{name}.json")).ReplaceLineEndings("\n");
        Assert.True(AnimationText.Write(sheet, name) == animations, $"animations/{name}.json does not match the text files. Run:\n{Command}");
    }

    /// <summary>Everything that is cut off at the edge of a frame looks broken, and so do half see-through pixels in pixel art.</summary>
    [Fact]
    public void NoFrameTouchesItsEdgeAndEveryPixelIsEitherThereOrNot()
    {
        foreach ((string name, FigureSheet figure) in Sheets.Value)
        {
            FrameSize frame = figure.Sheet.Frame;
            Image picture = figure.Sheet.Picture;

            foreach ((int x, int y) in EnumeratePixels(picture).Where(pixel => picture.GetPixel(pixel.X, pixel.Y).Alpha > 0f))
            {
                Assert.True(picture.GetPixel(x, y).Alpha == 1f, $"The pixel {x}, {y} of art/{name}.png is half see-through.");
                bool isAtEdge = x % frame.Width == 0 || x % frame.Width == frame.Width - 1 || y % frame.Height == 0;
                Assert.False(isAtEdge, $"Something is cut off at {x}, {y} of art/{name}.png.");
            }
        }
    }

    /// <summary>The ground moves back by the same way with each frame, so a foot on it must do exactly the same.</summary>
    [Theory]
    [InlineData("near-leg-front")]
    [InlineData("near-leg-middle")]
    [InlineData("near-leg-back")]
    [InlineData("far-leg-front")]
    [InlineData("far-leg-middle")]
    [InlineData("far-leg-back")]
    public void AFootOfTheBeetleOnTheGroundDoesNotSlide(string leg)
    {
        Figure beetle = Sheets.Value["beetle"].Figure;
        FigureMotion walk = beetle.File.Motions["walk"];
        int framesOnGround = 0;

        for (int frame = 0; frame < walk.Frames; frame++)
        {
            Vector2 place = beetle.GetPlace("walk", leg, frame).Translation;
            Vector2 next = beetle.GetPlace("walk", leg, frame + 1).Translation;

            if (place.Y <= 0.01f && next.Y <= 0.01f)
            {
                framesOnGround++;
                Assert.Equal(-walk.PixelsPerFrame!.Value, next.X - place.X, 0.01f);
            }
        }

        Assert.True(framesOnGround >= walk.Frames / 3, $"The foot is on the ground in only {framesOnGround} frames.");
    }

    /// <summary>A part that jumps between two frames looks stiff. Only a wing beats so fast that the eye cannot follow it.</summary>
    [Fact]
    public void EveryPartMovesALittleWithEachFrame()
    {
        const float MostPixels = 6f;
        List<string> jumps = [];

        foreach ((string figureName, FigureSheet sheet) in Sheets.Value)
        {
            foreach ((string name, FigureMotion motion) in sheet.Figure.File.Motions)
            {
                foreach (FigurePart part in sheet.Figure.GetVisibleParts(name).Where(part => part.Layers.Count > 0))
                {
                    for (int frame = 0; frame < motion.Frames - (motion.Repeats ? 0 : 1); frame++)
                    {
                        float way = Vector2.Distance(
                            sheet.Figure.GetPlace(name, part.Name, frame).Translation,
                            sheet.Figure.GetPlace(name, part.Name, frame + 1).Translation);

                        if (way > MostPixels)
                        {
                            jumps.Add($"{figureName}, {name}: the {part.Name} moves {way:0.0} pixels after frame {frame}.");
                        }
                    }
                }
            }
        }

        Assert.True(jumps.Count == 0, string.Join('\n', jumps));
    }

    /// <summary>A creature turns to the other side in the middle of the animation, where it is the narrowest.</summary>
    [Theory]
    [InlineData("beetle")]
    [InlineData("frog")]
    [InlineData("bee")]
    public void TurningAroundTakesAsLongAsItsAnimation(string name)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        CreatureRules rules = CreaturesFile.Read(data).Rules;
        CreatureKindRules kind = name switch { "beetle" => rules.Beetle, "frog" => rules.Frog, _ => rules.Bee };
        FigureMotion turn = Sheets.Value[name].Figure.File.Motions["turn"];

        Assert.Equal(kind.SecondsToTurn, (float)turn.Frames / turn.FramesPerSecond!.Value, 0.001f);
        Assert.Equal(turn.Frames / 2f, turn.Moves["all"].Keys!.MinBy(key => key.Wide ?? 1f)!.At);
    }

    [Theory]
    [InlineData("\"material\": \"shell\", \"shape\": \"round\"", "\"material\": \"snail\", \"shape\": \"round\"", "There is no material 'snail'.")]
    [InlineData("\"parent\": \"head\"", "\"parent\": \"tail\"", "The part 'feeler' belongs to 'tail', which is not there.")]
    [InlineData("\"name\": \"all\", \"x\"", "\"name\": \"all\", \"parent\": \"head\", \"x\"", "belongs to itself by way of its parents.")]
    [InlineData("\"tone\": \"line\", \"shape\": \"line\", \"thickness\": 1.1, \"points\": [[0, 0]", "\"shape\": \"line\", \"thickness\": 1.1, \"points\": [[0, 0]", "Add 'tone'.")]
    [InlineData("\"near-leg-middle\": { \"like\": \"near-leg-front\", \"framesLater\"", "\"near-leg-middle\": { \"like\": \"nothing\", \"framesLater\"", "It moves like 'nothing'")]
    [InlineData("\"motion\": \"walk\", \"frame\": 0", "\"motion\": \"swim\", \"frame\": 0", "'swim'")]
    public void AMistakeNamesTheFileAndWhatIsWrong(string oldText, string newText, string expected)
    {
        string folder = Directory.CreateTempSubdirectory("shvlchck-figures-").FullName;

        try
        {
            File.Copy(Path.Combine(FigureFolder, ColorsFile.FileName), Path.Combine(folder, ColorsFile.FileName));
            string beetle = File.ReadAllText(Path.Combine(FigureFolder, "beetle.json"));
            Assert.Equal(2, beetle.Split(oldText).Length);
            File.WriteAllText(Path.Combine(folder, "beetle.json"), beetle.Replace(oldText, newText));
            using GameData data = GameData.OpenFolder(folder);

            ShvlchckException exception = Assert.Throws<ShvlchckException>(() => FigureSheet.DrawAll(data));

            Assert.Equal(MotionLibrary.ErrorCode, exception.Code);
            Assert.StartsWith($"{MotionLibrary.ErrorCode}: beetle.json: ", exception.Message);
            Assert.Contains(expected, exception.Message);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    private static IReadOnlyDictionary<string, FigureSheet> DrawSheets()
    {
        using GameData data = GameData.OpenFolder(FigureFolder);
        return FigureSheet.DrawAll(data).ToDictionary(sheet => sheet.Name);
    }

    private static IEnumerable<(int X, int Y)> EnumeratePixels(Image picture)
    {
        return Enumerable.Range(0, picture.Height).SelectMany(y => Enumerable.Range(0, picture.Width).Select(x => (x, y)));
    }
}
