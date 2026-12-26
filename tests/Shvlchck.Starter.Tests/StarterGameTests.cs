using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Starter;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Starter.Tests;

/// <summary>Plays the real game with its real data, without a window.</summary>
public sealed class StarterGameTests
{
    [Fact]
    public void TheTitleScreenWaitsUntilThePlayerChoosesPlay()
    {
        using HeadlessGame<StarterGame> game = Start();
        game.Play("wait 60 steps");
        Assert.Equal(GameScreen.Title, game.Game.Flow.Screen);

        game.Play("press menu-select");

        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        Assert.Null(game.Game.Flow.Menu);
    }

    [Fact]
    public void TheThingGoesWhereThePlayerSteers()
    {
        using HeadlessGame<StarterGame> game = StartRound();

        game.Play("hold move-right for 10 steps");
        Vector2 afterRight = game.Game.Flow.Match.Position;
        game.Play("hold move-up for 10 steps");
        Vector2 afterUp = game.Game.Flow.Match.Position;

        Assert.True(afterRight is { X: > 0f, Y: 0f });
        Assert.Equal(afterRight.X, afterUp.X);
        Assert.True(afterUp.Y > 0f);
    }

    [Fact]
    public void TwoKeysAtOnceAreNotFaster()
    {
        using HeadlessGame<StarterGame> straight = StartRound();
        using HeadlessGame<StarterGame> diagonal = StartRound();

        straight.Play("hold move-right for 10 steps");
        diagonal.Play("hold move-right and move-up for 10 steps");

        Assert.Equal(
            straight.Game.Flow.Match.Position.Length(), diagonal.Game.Flow.Match.Position.Length(), tolerance: 0.001f);
    }

    [Fact]
    public void RunningIntoAnEdgeStopsTheThingAndSoundsOnce()
    {
        using HeadlessGame<StarterGame> game = StartRound();
        Match match = game.Game.Flow.Match;

        while (match is { Bumps: 0, IsOver: false })
        {
            game.Play("hold move-right for 1 step");
        }

        Vector2 atTheEdge = match.Position;
        game.Play("hold move-right for 30 steps");

        Assert.Equal((atTheEdge, 1), (match.Position, match.Bumps));
        Assert.Equal("sounds/bump.wav", Assert.Single(game.PlayedSounds).File);
    }

    [Fact]
    public void SlidingAlongAnEdgeIntoACornerIsOneMoreBump()
    {
        using HeadlessGame<StarterGame> game = StartRound();
        Match match = game.Game.Flow.Match;

        while (match is { Bumps: 0, IsOver: false })
        {
            game.Play("hold move-up for 1 step");
        }

        while (match is { Bumps: 1, IsOver: false })
        {
            game.Play("hold move-up and move-right for 1 step");
        }

        game.Play("hold move-up and move-right for 30 steps");

        Assert.Equal(2, match.Bumps);
    }

    [Theory]
    [InlineData("press pause")]
    [InlineData("lose focus\nwait 1 step")]
    public void APausedRoundStandsStillUntilThePlayerGoesOn(string pausingScript)
    {
        using HeadlessGame<StarterGame> game = StartRound();
        game.Play(pausingScript);
        Match match = game.Game.Flow.Match;
        (Vector2 Position, float SecondsLeft) paused = (match.Position, match.SecondsLeft);

        game.Play("hold move-right for 30 steps");

        Assert.Equal(GameScreen.Paused, game.Game.Flow.Screen);
        Assert.Equal(paused, (match.Position, match.SecondsLeft));

        game.Play("press menu-select\nwait 1 step");

        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        Assert.Same(match, game.Game.Flow.Match);
        Assert.True(match.SecondsLeft < paused.SecondsLeft);
    }

    [Theory]
    [InlineData("pause")]
    [InlineData("menu-back")]
    public void TheButtonThatLeavesThePauseMenuGoesOnWithTheRound(string action)
    {
        using HeadlessGame<StarterGame> game = StartRound();
        game.Play("press pause");

        game.Play($"press {action}");

        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
    }

    [Fact]
    public void ThePauseMenuLeadsBackToTheTitleScreen()
    {
        using HeadlessGame<StarterGame> game = StartRound();
        game.Play("hold move-right for 10 steps\npress pause");

        // The last line of the pause menu.
        game.Play("press menu-up\npress menu-select");

        Assert.Equal(GameScreen.Title, game.Game.Flow.Screen);
        Assert.Equal(Vector2.Zero, game.Game.Flow.Match.Position);
    }

    [Fact]
    public void ARoundEndsOnTheResultScreenAndCanBePlayedAgain()
    {
        using HeadlessGame<StarterGame> game = StartRound();
        float wholeRound = game.Game.Flow.Match.SecondsLeft;

        PlayToTheEnd(game);

        Assert.Equal(GameScreen.Result, game.Game.Flow.Screen);
        Assert.Contains($": {game.Game.Flow.Match.Bumps}", game.Game.Flow.GetNote());

        game.Play("press menu-select");

        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        Assert.Equal(0, game.Game.Flow.Match.Bumps);
        Assert.True(game.Game.Flow.Match.SecondsLeft > wholeRound - 1f);
    }

    [Fact]
    public void TheResultScreenLeadsBackToTheTitleScreen()
    {
        using HeadlessGame<StarterGame> game = StartRound();
        PlayToTheEnd(game);

        game.Play("press menu-down\npress menu-select");

        Assert.Equal(GameScreen.Title, game.Game.Flow.Screen);
    }

    [Fact]
    public void TheTitleScreenCanQuit()
    {
        using HeadlessGame<StarterGame> game = Start();

        game.Play("press menu-up\npress menu-select");

        Assert.True(game.IsClosed);
    }

    [Fact]
    public void TheLicensesCanBeOpenedFromTheTitleScreen()
    {
        using HeadlessGame<StarterGame> game = Start();

        // The line above Quit. Without a window nothing opens, but the game must ask for it.
        game.Play("press menu-up\npress menu-up");
        game.Play("hold menu-select for 1 step");

        Assert.True(game.Game.Flow.AreLicensesRequested);
        Assert.Equal(GameScreen.Title, game.Game.Flow.Screen);
    }

    [Fact]
    public void AChangedSettingIsStillThereAfterARestart()
    {
        PlayerFiles playerFiles = PlayerFiles.InMemory();
        int volumeBefore;

        using (HeadlessGame<StarterGame> game = Start(playerFiles))
        {
            volumeBefore = game.Game.Flow.Settings.Current.EffectsVolume;
            game.Play("press menu-down\npress menu-left");
        }

        using HeadlessGame<StarterGame> restarted = Start(playerFiles);

        Assert.True(restarted.Game.Flow.Settings.Current.EffectsVolume < volumeBefore);
    }

    [Fact]
    public void ADamagedSettingsFileNeverStopsTheGame()
    {
        DirectoryInfo folder = Directory.CreateTempSubdirectory("shvlchck-settings-");

        try
        {
            File.WriteAllText(Path.Combine(folder.FullName, "settings.json"), "this is not JSON");
            using HeadlessGame<StarterGame> game = Start(PlayerFiles.InFolder(folder.FullName));

            game.Play("press menu-select\nwait 1 step");

            Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
            Assert.Contains("\"playerFileProblem\": \"unreadable\"", game.GetState().ToJson());
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void EveryScreenCanBeDrawn()
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");

        try
        {
            using HeadlessGame<StarterGame> game = HeadlessGame.Start(
                start => new StarterGame(start), canTakeScreenshots: true);
            Image title = game.TakeScreenshot();
            game.Play("press menu-select\nhold move-right for 30 steps");
            Image playing = game.TakeScreenshot();
            game.Play("press pause");
            Image paused = game.TakeScreenshot();
            game.Play("press menu-select");
            PlayToTheEnd(game);
            Image result = game.TakeScreenshot();

            Assert.All([title, playing, paused, result], picture => AssertShowsSomething(picture));
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
        }
    }

    /// <summary>When a record in DataFiles.cs changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (RulesFile.Format.CreateSchema(), "games/Starter/src/schemas/rules.schema.json"),
            (LookFile.Format.CreateSchema(), "games/Starter/src/schemas/look.schema.json"),
            (MenusFile.Format.CreateSchema(), "games/Starter/src/schemas/menus.schema.json"));
    }

    private static HeadlessGame<StarterGame> Start(PlayerFiles? playerFiles = null)
    {
        return HeadlessGame.Start(start => new StarterGame(start), playerFiles: playerFiles);
    }

    private static HeadlessGame<StarterGame> StartRound()
    {
        HeadlessGame<StarterGame> game = Start();
        game.Play("press menu-select");
        return game;
    }

    private static void PlayToTheEnd(HeadlessGame<StarterGame> game)
    {
        while (game.Game.Flow.Screen == GameScreen.Playing)
        {
            game.Play("wait 60 steps");
        }
    }

    private static void AssertShowsSomething(Image picture)
    {
        Color corner = picture.GetPixel(0, 0);

        IEnumerable<Color> everyFourthPixel =
            from y in Enumerable.Range(0, picture.Height / 4)
            from x in Enumerable.Range(0, picture.Width / 4)
            select picture.GetPixel(x * 4, y * 4);
        Assert.Contains(everyFourthPixel, color => color != corner);
    }
}
