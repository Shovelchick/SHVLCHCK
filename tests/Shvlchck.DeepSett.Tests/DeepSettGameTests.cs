using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests;

/// <summary>Plays the whole game without a window.</summary>
public sealed class DeepSettGameTests
{
    [Fact]
    public void TheTitleScreenLeadsIntoTheAreaWhereSheWalks()
    {
        using HeadlessGame<DeepSettGame> game = Start();
        game.Play("hold move-right for 30 steps");
        Assert.Equal((GameScreen.Title, game.Game.Area.Start), (game.Game.Flow.Screen, game.Game.Hero.Feet));

        game.Play("press menu-select\nhold move-right for 30 steps");

        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        Assert.True(game.Game.Hero.Feet.X > game.Game.Area.Start.X);
        Assert.Equal((game.Game.Area.Start.Y, Facing.Right), (game.Game.Hero.Feet.Y, game.Game.Hero.Facing));
    }

    [Theory]
    [InlineData("press pause")]
    [InlineData("lose focus\nwait 1 step")]
    public void APauseHoldsHerUntilThePlayerGoesOn(string pausingScript)
    {
        using HeadlessGame<DeepSettGame> game = StartWalking();
        game.Play($"hold move-right for 20 steps\n{pausingScript}");
        Vector2 place = game.Game.Hero.Feet;

        game.Play("hold move-right for 30 steps");
        Assert.Equal((GameScreen.Paused, place), (game.Game.Flow.Screen, game.Game.Hero.Feet));

        game.Play("press menu-select\nhold move-right for 30 steps");
        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        Assert.True(game.Game.Hero.Feet.X > place.X);
    }

    [Fact]
    public void FromTheTitleScreenSheStartsAgain()
    {
        using HeadlessGame<DeepSettGame> game = StartWalking();

        // The last line of the pause menu.
        game.Play("hold move-right for 20 steps\npress pause\npress menu-up\npress menu-select");

        Assert.Equal((GameScreen.Title, game.Game.Area.Start), (game.Game.Flow.Screen, game.Game.Hero.Feet));
    }

    [Fact]
    public void TheTitleScreenShowsTheLicensesAndCanQuit()
    {
        using HeadlessGame<DeepSettGame> game = Start();

        game.Play("press menu-up\npress menu-up\nhold menu-select for 1 step");
        Assert.True(game.Game.Flow.AreLicensesRequested);

        game.Play("wait 1 step\npress menu-down\npress menu-select");
        Assert.True(game.IsClosed);
    }

    /// <summary>Someone who walks around at random in the real area, small or as large as the boss, never gets into a wall.</summary>
    [Theory]
    [InlineData("0.625", "0.375")]
    [InlineData("2.5", "1.5")]
    public void NobodyGetsIntoAWallOfTheTestArea(string width, string height)
    {
        using TemporaryDataFolder folder = new();
        folder.Change("walk.json", "\"tilesWide\": 0.625, \"tilesHigh\": 0.375", $"\"tilesWide\": {width}, \"tilesHigh\": {height}");
        using HeadlessGame<DeepSettGame> game = StartWalking(folder.Data);
        BoxSize box = GameFiles.Read(folder.Data, stepsPerSecond: 60).Walk.Box;
        Random random = new(Seed: 35);
        string[] directions = ["move-left", "move-right", "move-up", "move-down"];
        HashSet<(int Column, int Row)> visited = [];

        for (int way = 0; way < 200; way++)
        {
            random.Shuffle(directions);
            string keys = random.Next(3) == 0 ? directions[0] : $"{directions[0]} and {directions[1]}";
            game.Play($"hold {keys} for {random.Next(5, 90)} steps", afterStep: () =>
            {
                Vector2 feet = game.Game.Hero.Feet;
                Assert.False(GroundCheck.IsInsideGround(game.Game.Area.Map, box.TilesWide, box.TilesHigh, feet), $"She is in a wall at {feet}.");
                visited.Add(((int)feet.X, (int)feet.Y));
            });
        }

        Assert.True(visited.Count > 100, $"She came to only {visited.Count} tiles.");
    }

    [Fact]
    public void ADevelopmentKeyReadsTheValuesAgainAndSheStaysWhereSheIs()
    {
        using TemporaryDataFolder folder = new();
        using HeadlessGame<DeepSettGame> game = StartWalking(folder.Data);
        game.Play("hold move-right for 60 steps\nwait 30 steps");
        Vector2 place = game.Game.Hero.Feet;
        folder.Change("walk.json", "\"tilesPerSecond\": 5", "\"tilesPerSecond\": 2.5");

        game.Play("press read-data-again");
        Assert.Equal(place, game.Game.Hero.Feet);
        Assert.False(game.Game.Notice!.IsMistake);

        game.Play("hold move-right for 60 steps");
        Assert.Equal(2.5f, game.Game.Hero.Velocity.X);

        game.Play("wait 120 steps");
        Assert.Null(game.Game.Notice);
    }

    [Fact]
    public void WithoutRoomAfterReadingAgainSheGoesToTheStart()
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea(".....", ".....", "S....", "#####");
        using HeadlessGame<DeepSettGame> game = StartWalking(folder.Data);
        game.Play("hold move-right for 60 steps");
        folder.DrawArea("....#", "....#", "S...#", "#####");

        game.Play("press read-data-again");

        Assert.Equal(game.Game.Area.Start, game.Game.Hero.Feet);
    }

    [Theory]
    [InlineData("walk.json", "\"tilesPerSecond\": 5", "\"tilesPerSecond\": -5")]
    [InlineData("menus.json", "\"text\": \"Quit\", \"action\": \"quit\"", "\"text\": \"Quit\", \"action\": \"stop\"")]
    [InlineData("areas/test-area.json", "\"mark\": \"start\"", "\"mark\": \"begin\"")]
    [InlineData("look.json", "\"font\": \"fonts/plain.json\"", "\"font\": \"fonts/other.json\"")]
    public void AMistakeInTheDataIsShownAndTheGameGoesOn(string file, string right, string wrong)
    {
        using TemporaryDataFolder folder = new();
        using HeadlessGame<DeepSettGame> game = StartWalking(folder.Data);
        folder.Change(file, right, wrong);

        game.Play("press read-data-again\nhold move-right for 120 steps");

        Assert.True(game.Game.Notice!.IsMistake);
        Assert.Contains(Path.GetFileName(file), game.Game.Notice.Text, StringComparison.Ordinal);
        Assert.Equal(5f, game.Game.Hero.Velocity.X);

        folder.Change(file, wrong, right);
        game.Play("press read-data-again");
        Assert.False(game.Game.Notice!.IsMistake);
    }

    [Fact]
    public void PlayersHaveNoDevelopmentKeys()
    {
        using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start), isExported: true);

        game.Play("press menu-select\npress read-data-again\npress show-boxes");

        Assert.Null(game.Game.Notice);
        Assert.Contains("\"areBoxesShown\": false", game.GetState().ToJson(), StringComparison.Ordinal);
    }

    [Fact]
    public void TheReportSaysOnWhichGroundSheStands()
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea("S,,,,,,,");
        using HeadlessGame<DeepSettGame> game = StartWalking(folder.Data);
        Assert.Contains("\"ground\": \"start\"", game.GetState().ToJson(), StringComparison.Ordinal);

        game.Play("hold move-right for 60 steps");

        Assert.Contains("\"ground\": \"soft-ground\"", game.GetState().ToJson(), StringComparison.Ordinal);
    }

    /// <summary>The top of a tree hides somebody who stands behind it, and never somebody who stands in front of it.</summary>
    [Fact]
    public void ATreeHidesOnlyWhoIsBehindIt()
    {
        SkipOnMac();
        const int FarthestVisible = 0;
        Assert.Equal(FarthestVisible, CountHeroPixels(".....", ".....", ".....", "..S..", "..T..", "....."));
        int inFrontOfTree = CountHeroPixels(".....", ".....", ".....", "..T..", "..S..", ".....");
        int alone = CountHeroPixels(".....", ".....", ".....", ".....", "..S..", ".....");
        Assert.True(alone > 0);
        Assert.Equal(alone, inFrontOfTree);
    }

    /// <summary>A wall is one tile high, and she is two. So a wall in front of her hides her legs, and not her head.</summary>
    [Fact]
    public void AWallHidesOnlyTheLegsOfWhoIsBehindIt()
    {
        SkipOnMac();
        int behindWall = CountHeroPixels(".....", ".....", ".....", "..S..", "#####", ".....");
        int inFrontOfWall = CountHeroPixels(".....", ".....", ".....", "#####", "..S..", ".....");

        Assert.InRange(behindWall, 1, inFrontOfWall - 1);
    }

    [Fact]
    public void EveryScreenCanBeDrawn()
    {
        SkipOnMac();

        try
        {
            using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start), canTakeScreenshots: true);
            Image title = game.TakeScreenshot();
            game.Play("press menu-select\nhold move-up for 60 steps");
            Image walking = game.TakeScreenshot();
            game.Play("press show-boxes\npress read-data-again");
            Image withBoxes = game.TakeScreenshot();
            game.Play("press pause");
            Image paused = game.TakeScreenshot();

            Assert.Equal(4, new[] { title, walking, withBoxes, paused }.Select(picture => Convert.ToHexString(picture.ToPng())).Distinct().Count());
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
        }
    }

    /// <summary>Counts the pixels with the colors of her hair and her clothes, which nothing else has.</summary>
    private static int CountHeroPixels(params string[] rows)
    {
        try
        {
            using TemporaryDataFolder folder = new();
            folder.DrawArea(rows);
            LookFile look = GameFiles.Read(folder.Data, stepsPerSecond: 60).Look;
            HashSet<Color> otherColors = [.. look.Things.Values.SelectMany(thing => thing.Shapes).Select(shape => shape.Color)];
            HashSet<string> heroColors = [.. look.Hero.Down.Shapes
                .Select(shape => shape.Color)
                .Where(color => color.Alpha == 1f && !otherColors.Contains(color))
                .Select(Describe)];
            using HeadlessGame<DeepSettGame> game = HeadlessGame.Start(
                start => new DeepSettGame(start), data: folder.Data, canTakeScreenshots: true);
            game.Play("press menu-select\nwait 10 steps");
            Image picture = game.TakeScreenshot();

            return Enumerable.Range(0, picture.Width * picture.Height)
                .Count(index => heroColors.Contains(Describe(picture.GetPixel(index % picture.Width, index / picture.Width))));
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
            return 0;
        }
    }

    private static string Describe(Color color)
    {
        return $"{MathF.Round(color.Red * 255f)} {MathF.Round(color.Green * 255f)} {MathF.Round(color.Blue * 255f)}";
    }

    private static void SkipOnMac()
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");
    }

    private static HeadlessGame<DeepSettGame> Start(GameData? data = null)
    {
        return HeadlessGame.Start(start => new DeepSettGame(start), data: data);
    }

    private static HeadlessGame<DeepSettGame> StartWalking(GameData? data = null)
    {
        HeadlessGame<DeepSettGame> game = Start(data);
        game.Play("press menu-select");
        return game;
    }
}
