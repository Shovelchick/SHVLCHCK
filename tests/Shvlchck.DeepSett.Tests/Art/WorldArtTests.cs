using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.DeepSett.Tests.Fighting;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Scenery;
using Shvlchck.Games.DeepSett.Drawing;
using Shvlchck.Graphics;
using ArtQuarterCase = Shvlchck.Games.DeepSett.Art.Scenery.QuarterCase;
using QuarterCase = Shvlchck.Games.DeepSett.Drawing.QuarterCase;

namespace Shvlchck.DeepSett.Tests.Art;

/// <summary>The pictures of the ground, the walls and the things come from text files.</summary>
public sealed class WorldArtTests
{
    private const int PatternSize = GroundsFile.PatternSize;
    private const int TileSize = 32;
    private const int QuarterSize = TileSize / 2;

    public static TheoryData<string> Places { get; } = ["village", "forest", "burrow"];

    [Fact]
    public void ThePicturesAndTheirPlacesMatchTheTextFiles()
    {
        ArtPictures.AssertIsSaved(ArtPictures.World.Grounds.Picture, "art/grounds.png");
        ArtPictures.AssertIsSaved(ArtPictures.World.Things.Picture, "art/things.png");
        ArtPictures.AssertIsSaved(WorldText.Write(ArtPictures.World.Grounds), "world/grounds.json");
        ArtPictures.AssertIsSaved(WorldText.Write(ArtPictures.World.Things), "world/things.json");
    }

    /// <summary>The game finds a pattern by its number, so both must count the same way.</summary>
    [Fact]
    public void TheGameKnowsTheSameEdges()
    {
        Assert.Equal(Enum.GetNames<ArtQuarterCase>(), Enum.GetNames<QuarterCase>());
    }

    [Fact]
    public void TheListedPlacesAreAllPlaces()
    {
        Assert.Equal(Places.Select(row => row.Data), ArtPictures.World.Grounds.Places.Keys);
    }

    /// <summary>
    /// Lays every ground in a random shape, as the game does, and looks at every line between two quarters. A pixel more or less is an
    /// uneven edge, but a longer step is a tear.
    /// </summary>
    [Theory]
    [MemberData(nameof(Places))]
    public void TheEdgesFitEachOtherInEveryShape(string place)
    {
        const int Tiles = 24;
        const int LongestStep = 4;
        Random random = new(Seed: 38);
        string[] rows = [.. Enumerable.Range(0, Tiles).Select(row => string.Concat(
            Enumerable.Range(0, Tiles).Select(column => (row, column) == (0, 0) ? 'S' : random.Next(100) < 60 ? '~' : '.')))];
        Area area = Arena.Draw(rows);
        GroundLayout layout = new(area, ["water"]);

        foreach ((string mark, LaidGroundPieces pieces) in ArtPictures.World.Grounds.Places[place].Marks)
        {
            bool[,] isThere = LayGround(layout, pieces.Place, Tiles);

            for (int line = QuarterSize; line < Tiles * TileSize; line += QuarterSize)
            {
                for (int start = 0; start < Tiles * TileSize; start += QuarterSize)
                {
                    int upright = CountSteps(isThere, layout, index => (line - 1, start + index), index => (line, start + index));
                    int level = CountSteps(isThere, layout, index => (start + index, line - 1), index => (start + index, line));
                    Assert.True(Math.Max(upright, level) <= LongestStep, $"{mark} in the {place} has a tear of {Math.Max(upright, level)} pixels.");
                }
            }
        }
    }

    /// <summary>Whoever plays must see at once where the shovel can dig.</summary>
    [Theory]
    [MemberData(nameof(Places))]
    public void SoftGroundLooksUnlikeEveryOtherGround(string place)
    {
        const double SmallestDistance = 0.1;
        Dictionary<string, OklabColor> grounds = GetGroundColors(place);
        OklabColor soft = grounds["soft-ground"];

        Assert.All(grounds.Where(ground => ground.Key != "soft-ground"), ground =>
        {
            double distance = soft.GetDistance(ground.Value);
            Assert.True(distance >= SmallestDistance, $"In the {place}, soft ground is only {distance:0.000} away from {ground.Key}.");
        });
    }

    /// <summary>The line around somebody separates them from bright ground, and their own colors from dark ground.</summary>
    [Theory]
    [MemberData(nameof(Places))]
    public void EverybodyWhoFightsStandsOutOnEveryGround(string place)
    {
        const double SmallestDistance = 0.15;
        const double DarkShare = 0.12;

        foreach (string name in new[] { "hero", "rat", "boar", "toad" })
        {
            using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
            Color[] pixels = [.. ArtPictures.ListPixels(Image.Load(data, $"art/{name}.png"))
                .Where(pixel => pixel.Alpha == 1f)
                .Where((_, index) => index % 50 == 0)
                .OrderBy(pixel => OklabColor.From(pixel).Lightness)];
            int dark = (int)(pixels.Length * DarkShare);
            OklabColor line = OklabColor.Average(pixels.Take(dark));
            OklabColor body = OklabColor.Average(pixels.Skip(dark));

            Assert.All(GetGroundColors(place), ground =>
            {
                double distance = Math.Max(line.GetDistance(ground.Value), body.GetDistance(ground.Value));
                Assert.True(distance >= SmallestDistance, $"In the {place}, the {name} is only {distance:0.000} away from {ground.Key}.");
            });
        }
    }

    /// <summary>A roof that is cut off at the edge of its picture looks broken.</summary>
    [Fact]
    public void NoThingTouchesTheEdgeOfItsPicture()
    {
        ThingSheet things = ArtPictures.World.Things;

        Assert.All(things.Art.Where(thing => !thing.Value.IsFlat), thing =>
        {
            (int x, int y) = (things.Places[thing.Key].X, things.Places[thing.Key].Y);
            (int width, int height) = (thing.Value.Width, thing.Value.Height);
            IEnumerable<Color> edge = ArtPictures.ListPixels(things.Picture, x, y, width, 1)
                .Concat(ArtPictures.ListPixels(things.Picture, x, y + height - 1, width, 1))
                .Concat(ArtPictures.ListPixels(things.Picture, x, y, 1, height))
                .Concat(ArtPictures.ListPixels(things.Picture, x + width - 1, y, 1, height));
            Assert.True(edge.All(pixel => pixel.Alpha == 0f), $"The {thing.Key} is cut off. Make its picture larger.");
        });
    }

    [Theory]
    [InlineData("grounds.json", "\"ground\": \"meadow\"", "\"ground\": \"meadows\"", "'meadows'")]
    [InlineData("grounds.json", "\"spotSize\": 32", "\"spotSize\": 30", "seam")]
    [InlineData("things.json", "\"width\": 196", "\"width\": 195", "even number")]
    [InlineData("things.json", "\"material\": \"plaster\"", "\"material\": \"gold\"", "'gold'")]
    public void AMistakeNamesTheFileAndSaysWhatIsWrong(string file, string right, string wrong, string expected)
    {
        using TemporaryFolder folder = new();
        ArtPictures.CopyTextFiles("world", folder.FullPath);
        string path = folder.PathTo(file);
        string content = File.ReadAllText(path);
        int place = content.IndexOf(right, StringComparison.Ordinal);
        Assert.True(place >= 0, $"There is no {right}.");
        File.WriteAllText(path, string.Concat(content.AsSpan(0, place), wrong, content.AsSpan(place + right.Length)));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => WorldArt.Draw(data));

        Assert.Contains(expected, mistake.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Counts the pixels along the side of a quarter where the ground is on only one side of the line. Between a tile with this ground and one
    /// without it, the line is the edge itself, so nothing is wrong there.
    /// </summary>
    private static int CountSteps(bool[,] isThere, GroundLayout layout, Func<int, (int X, int Y)> before, Func<int, (int X, int Y)> after)
    {
        return HasGround(before(0)) && HasGround(after(0))
            ? Enumerable.Range(0, QuarterSize).Count(index => IsThere(before(index)) != IsThere(after(index)))
            : 0;

        bool HasGround((int X, int Y) pixel)
        {
            return layout.GetGround(pixel.X / TileSize, pixel.Y / TileSize) is not null;
        }

        bool IsThere((int X, int Y) pixel)
        {
            return isThere[pixel.X, pixel.Y];
        }
    }

    /// <summary>Puts the quarters together. The first number is the column and the second one the row, counted from the bottom.</summary>
    private static bool[,] LayGround(GroundLayout layout, SheetPlace pieces, int tiles)
    {
        Image picture = ArtPictures.World.Grounds.Picture;
        bool[,] isThere = new bool[tiles * TileSize, tiles * TileSize];

        for (int x = 0; x < tiles * TileSize; x++)
        {
            for (int y = 0; y < tiles * TileSize; y++)
            {
                (int column, int row) = (x / TileSize, y / TileSize);

                if (layout.GetGround(column, row) is string ground)
                {
                    TileQuarter quarter = new(x % TileSize >= QuarterSize, y % TileSize >= QuarterSize);
                    int pattern = (int)layout.FindCaseOfGround(ground, column, row, quarter);
                    int inPictureX = pieces.X + (pattern * PatternSize) + (x % PatternSize);
                    int inPictureY = pieces.Y + PatternSize - 1 - (y % PatternSize);
                    isThere[x, y] = picture.GetPixel(inPictureX, inPictureY).Alpha > 0f;
                }
            }
        }

        return isThere;
    }

    /// <summary>Gives the average color of everything flat in a place.</summary>
    private static Dictionary<string, OklabColor> GetGroundColors(string place)
    {
        GroundSheet sheet = ArtPictures.World.Grounds;
        PlacePieces pieces = sheet.Places[place];
        Dictionary<string, OklabColor> colors = pieces.Marks.ToDictionary(mark => mark.Key, mark => GetColor(mark.Value.Place));
        colors.Add("ground", GetColor(pieces.Ground));
        colors.Add("wall top", GetColor(pieces.WallTop));
        return colors;

        OklabColor GetColor(SheetPlace from)
        {
            return OklabColor.Average(ArtPictures.ListPixels(sheet.Picture, from.X, from.Y, PatternSize, PatternSize));
        }
    }
}
