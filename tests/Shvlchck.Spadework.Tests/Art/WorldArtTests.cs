using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;
using Shvlchck.Games.Spadework.Art.Scenery;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Spadework.Tests.Art;

/// <summary>The pictures of the world come from text files, so a change by hand would be lost the next time.</summary>
public sealed class WorldArtTests
{
    private const string Command = "dotnet run --project games/Spadework/art -- games/Spadework";
    private const int PatternSize = TilesArtFile.PatternSize;

    /// <summary>Another processor can round a place a tiny bit differently, and a pixel at an edge then changes.</summary>
    private const double SmallShareOfPixels = 0.0005;

    private static readonly Lazy<WorldArt> World = new(DrawWorld);

    [Theory]
    [InlineData("tiles")]
    [InlineData("far")]
    [InlineData("near")]
    public void ThePicturesMatchTheTextFiles(string name)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        Image saved = Image.Load(data, $"art/{name}.png");
        Image drawn = GetPicture(name);
        Assert.True((drawn.Width, drawn.Height) == (saved.Width, saved.Height), $"The size of art/{name}.png is old. Run:\n{Command}");

        int differentPixels = GetPixels(drawn).Zip(GetPixels(saved)).Count(pair => pair.First != pair.Second);

        double share = (double)differentPixels / (drawn.Width * drawn.Height);
        Assert.True(share <= SmallShareOfPixels, $"art/{name}.png does not match the text files in {differentPixels} pixels. Run:\n{Command}");
    }

    [Fact]
    public void ThePlacesOfThePiecesMatchTheTextFiles()
    {
        string saved = File.ReadAllText(Path.Combine(FindGameFolder(), "src", "data", "tiles", "world.json")).ReplaceLineEndings("\n");

        Assert.True(TileText.Write(World.Value.Tiles) == saved, $"tiles/world.json does not match the text files. Run:\n{Command}");
    }

    /// <summary>A step in the picture that is larger than any other one would be a line on the screen.</summary>
    [Theory]
    [InlineData("far")]
    [InlineData("near")]
    public void ABackgroundFitsBesideItself(string name)
    {
        Image picture = GetPicture(name);
        int[] differences = [.. Enumerable.Range(0, picture.Width).Select(x => CountDifferences(
            picture.Height, y => picture.GetPixel(x, y), y => picture.GetPixel((x + 1) % picture.Width, y)))];

        Assert.InRange(differences[^1], 0, differences[..^1].Max());
    }

    /// <summary>The same for the inside of the ground, which repeats to the side and upward.</summary>
    [Theory]
    [InlineData("ground")]
    [InlineData("looseEarth")]
    public void ThePatternOfTheGroundFitsBesideItself(string material)
    {
        TilePiece body = World.Value.Tiles.Materials[material].Bodies["solid"];
        int[] toTheSide = [.. Enumerable.Range(0, PatternSize).Select(x => CountDifferences(
            PatternSize, y => GetPixel(x, y), y => GetPixel(x + 1, y)))];
        int[] upward = [.. Enumerable.Range(0, PatternSize).Select(y => CountDifferences(
            PatternSize, x => GetPixel(x, y), x => GetPixel(x, y + 1)))];

        Assert.InRange(toTheSide[^1], 0, toTheSide[..^1].Max());
        Assert.InRange(upward[^1], 0, upward[..^1].Max());

        Color GetPixel(int x, int y)
        {
            return World.Value.Tiles.Picture.GetPixel(body.X + (x % PatternSize), body.Y + (y % PatternSize));
        }
    }

    /// <summary>The program that draws does not know the game, so this shows that both have the same ground.</summary>
    [Fact]
    public void TheDrawnGroundIsWhereTheHeroStands()
    {
        Assert.Equal(
            Enum.GetValues<TileShape>().Except([TileShape.Empty, TileShape.Ledge]).Select(TilePicturesFile.GetName).Order(),
            GroundShape.All.Select(shape => shape.Name).Order());

        foreach (GroundShape shape in GroundShape.All)
        {
            TileSurface surface = TileSurface.Of(Enum.Parse<TileShape>(shape.Name, ignoreCase: true));
            const int SubpixelsPerPixel = Subpixels.PerTile / GroundShape.TileSize;

            for (int column = 0; column < GroundShape.TileSize; column++)
            {
                float height = surface.GetHeight((column * SubpixelsPerPixel) + (SubpixelsPerPixel / 2)) / (float)SubpixelsPerPixel;
                Assert.InRange(shape.GetHeight(column) - height, -0.51f, 0.51f);
            }
        }
    }

    /// <summary>Half see-through pixels at an edge look blurred in pixel art.</summary>
    [Fact]
    public void EveryPixelIsEitherThereOrNot()
    {
        Assert.All(GetPixels(GetPicture("tiles")), color => Assert.True(color.Alpha is 0f or 1f));
        Assert.All(GetPixels(GetPicture("near")), color => Assert.True(color.Alpha is 0f or 1f));
        Assert.All(GetPixels(GetPicture("far")), color => Assert.Equal(1f, color.Alpha));
    }

    /// <summary>
    /// The hero has a dark line around her. Everything behind the level must be much brighter than that line. 4.5 is the contrast
    /// that web pages need so that everyone can read their text.
    /// </summary>
    [Fact]
    public void TheHeroStandsOutAgainstTheBackground()
    {
        using GameData hero = GameData.OpenFolder(Path.Combine(FindGameFolder(), "art", "hero"));
        Color outline = hero.Read(ColorsFile.FileName, ColorsFile.Format).Outline;
        IEnumerable<Color> colors = GetPixels(GetPicture("far")).Concat(GetPixels(GetPicture("near")));

        Assert.All(colors.Where(color => color.Alpha > 0f).Distinct(), color => Assert.True(
            GetContrast(color, outline) > 4.5f, $"{color} is too dark behind the hero, whose line is {outline}."));
    }

    [Fact]
    public void LooseEarthIsMuchBrighterThanHardGround()
    {
        Color ground = GetAverage("ground");
        Color looseEarth = GetAverage("looseEarth");

        Assert.True(GetContrast(looseEarth, ground) > 2f, $"Loose earth is {looseEarth} and hard ground is {ground}.");
        Assert.True(GetBrightness(looseEarth) > GetBrightness(ground));
    }

    [Theory]
    [InlineData("tiles.json", "\"stoneWidth\": 16", "\"stoneWidth\": 12", "'stoneWidth' is 12, and the pattern would have a seam")]
    [InlineData("colors.json", "\"grass\": {", "\"lawn\": {", "There is no material 'grass'")]
    [InlineData("colors.json", "\"nearTrees\": {", "\"trees\": {", "There is no material 'nearTrees'")]
    [InlineData("colors.json", "\"mushroom\": {", "\"toadstool\": {", "There is no material 'mushroom'")]
    public void AMistakeInTheTextFilesIsExplained(string fileName, string oldText, string newText, string expected)
    {
        string folder = Directory.CreateTempSubdirectory("shvlchck-world-").FullName;

        try
        {
            foreach (string file in Directory.EnumerateFiles(FindWorldFolder()))
            {
                File.Copy(file, Path.Combine(folder, Path.GetFileName(file)));
            }

            string path = Path.Combine(folder, fileName);
            string content = File.ReadAllText(path);
            Assert.Contains(oldText, content);
            File.WriteAllText(path, content.Replace(oldText, newText));
            using GameData data = GameData.OpenFolder(folder);

            ShvlchckException exception = Assert.Throws<ShvlchckException>(() => WorldArt.Draw(data));

            Assert.Equal(MotionLibrary.ErrorCode, exception.Code);
            Assert.Contains($"{fileName}: ", exception.Message);
            Assert.Contains(expected, exception.Message);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void AWholePatternMixesTwoTonesByTheirShare()
    {
        foreach (float share in new[] { 0f, 0.25f, 0.5f, 1f })
        {
            int second = Enumerable.Range(0, 64).Count(place => Dithering.IsSecond(place % 8, place / 8, share));

            Assert.Equal((int)(64 * share), second);
        }
    }

    /// <summary>When a record of a text file changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (WorldColorsFile.Format.CreateSchema(), "games/Spadework/art/schemas/world-colors.schema.json"),
            (TilesArtFile.Format.CreateSchema(), "games/Spadework/art/schemas/tiles.schema.json"),
            (DecorationsFile.Format.CreateSchema(), "games/Spadework/art/schemas/decorations.schema.json"),
            (BackgroundFile.Format.CreateSchema(), "games/Spadework/art/schemas/background.schema.json"));
    }

    private static int CountDifferences(int count, Func<int, Color> getFirst, Func<int, Color> getSecond)
    {
        return Enumerable.Range(0, count).Count(place => getFirst(place) != getSecond(place));
    }

    private static Color GetAverage(string material)
    {
        TilePiece body = World.Value.Tiles.Materials[material].Bodies["solid"];
        Color[] pixels =
        [
            .. from y in Enumerable.Range(body.Y, PatternSize)
               from x in Enumerable.Range(body.X, PatternSize)
               select World.Value.Tiles.Picture.GetPixel(x, y),
        ];
        return new Color(pixels.Average(color => color.Red), pixels.Average(color => color.Green), pixels.Average(color => color.Blue));
    }

    /// <summary>The contrast as the rules for web pages (WCAG) define it, from 1 for the same brightness to 21.</summary>
    private static float GetContrast(Color first, Color second)
    {
        (float brighter, float darker) = (GetBrightness(first), GetBrightness(second));
        return (MathF.Max(brighter, darker) + 0.05f) / (MathF.Min(brighter, darker) + 0.05f);
    }

    private static float GetBrightness(Color color)
    {
        return (0.2126f * ToLight(color.Red)) + (0.7152f * ToLight(color.Green)) + (0.0722f * ToLight(color.Blue));

        static float ToLight(float part)
        {
            return part <= 0.04045f ? part / 12.92f : MathF.Pow((part + 0.055f) / 1.055f, 2.4f);
        }
    }

    private static IEnumerable<Color> GetPixels(Image picture)
    {
        return from y in Enumerable.Range(0, picture.Height)
               from x in Enumerable.Range(0, picture.Width)
               select picture.GetPixel(x, y);
    }

    private static Image GetPicture(string name)
    {
        return name == "tiles" ? World.Value.Tiles.Picture : World.Value.Backgrounds[name];
    }

    private static WorldArt DrawWorld()
    {
        using GameData data = GameData.OpenFolder(FindWorldFolder());
        return WorldArt.Draw(data);
    }

    private static string FindWorldFolder()
    {
        return Path.Combine(FindGameFolder(), "art", "world");
    }

    private static string FindGameFolder()
    {
        return Path.Combine(SavedSchema.FindRepository(), "games", "Spadework");
    }
}
