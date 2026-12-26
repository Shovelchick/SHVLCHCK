using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;

namespace Shvlchck.Spadework.Tests;

/// <summary>The screens around the levels, and what is still there after a restart.</summary>
public sealed class MenuTests : IDisposable
{
    private readonly TemporaryDataFolder files = new();
    private readonly PlayerFiles playerFiles = PlayerFiles.InMemory();

    public MenuTests()
    {
        ShortLevels.Use(files);
    }

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void TheGameStartsAtTheTitleScreenAndTheLevelWaitsBehindIt()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        Vector2 feet = game.Game.Room.Character.Feet;

        game.Play("hold move-right for 30 steps\npress menu-back");

        Assert.Equal((GameScreen.Title, "Play"), (game.Game.Flow.Screen, game.Game.Flow.Menu!.SelectedItem.Text));
        Assert.Equal((feet, false), (game.Game.Room.Character.Feet, game.Game.IsLevelMoving));
    }

    [Fact]
    public void PlayLeadsToTheLevelsAndBackLeadsToTheTitle()
    {
        using HeadlessGame<SpadeworkGame> game = Start();

        game.Play("press menu-select");
        Assert.Equal(GameScreen.Levels, game.Game.Flow.Screen);
        Assert.Equal(
            [ShortLevels.FirstName, ShortLevels.SecondName, "Back"],
            game.Game.Flow.Menu!.Screen.Items.Select(item => item.Text));
        Assert.Equal(["Not finished yet", "Locked", null], game.Game.Flow.Menu.Screen.Items.Select(item => item.Value));

        game.Play("press menu-back");
        Assert.Equal(GameScreen.Title, game.Game.Flow.Screen);
    }

    [Fact]
    public void ALockedLevelStaysShutAndSaysWhy()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("press menu-select\npress menu-down");
        int soundsBefore = game.PlayedSounds.Count;

        game.Play("press menu-select");

        Assert.Equal((GameScreen.Levels, soundsBefore), (game.Game.Flow.Screen, game.PlayedSounds.Count));
        Assert.Equal("Finish the level before it to open this one", game.Game.Flow.GetNote());
        game.Play("press menu-up");
        Assert.Equal("Choose where to dig", game.Game.Flow.GetNote());
    }

    [Fact]
    public void AFinishedLevelOpensTheNextOneAndIsStillThereAfterARestart()
    {
        using (HeadlessGame<SpadeworkGame> game = Start())
        {
            game.EnterFirstLevel();
            game.Play("hold move-right for 12 steps");
            Assert.True(game.Game.Room.IsFinished);
        }

        using HeadlessGame<SpadeworkGame> again = Start();
        again.Play("press menu-select");

        Assert.Equal(
            ["Seeds 0 of 0, egg not found", "Not finished yet", null],
            again.Game.Flow.Menu!.Screen.Items.Select(item => item.Value));

        // Most players go on with the first level that they have not finished.
        Assert.Equal(ShortLevels.SecondName, again.Game.Flow.Menu.SelectedItem.Text);
        again.Play("press menu-select");
        Assert.Equal((GameScreen.Playing, ShortLevels.SecondName), (again.Game.Flow.Screen, again.Game.Room.Level.Name));
    }

    [Theory]
    [InlineData("press pause")]
    [InlineData("lose focus")]
    public void APausedLevelStandsStill(string howToPause)
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.EnterFirstLevel();
        game.Play("hold move-left for 5 steps");

        game.Play(howToPause + "\nwait 1 step");
        Vector2 feet = game.Game.Room.Character.Feet;
        game.Play("hold move-right for 30 steps");

        Assert.Equal((GameScreen.Paused, feet), (game.Game.Flow.Screen, game.Game.Room.Character.Feet));
        Assert.False(game.Game.IsLevelMoving);
    }

    [Theory]
    [InlineData("press pause")]
    [InlineData("press menu-back")]
    [InlineData("press menu-select")]
    public void APausedLevelGoesOnWhereItWas(string howToGoOn)
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.EnterFirstLevel();
        game.Play("hold move-left for 5 steps\npress pause");
        Vector2 feet = game.Game.Room.Character.Feet;

        game.Play(howToGoOn);
        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        game.Play("hold move-right for 30 steps");

        Assert.True(game.Game.Room.Character.Feet.X > feet.X);
    }

    [Fact]
    public void ThePauseMenuStartsTheLevelAgain()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.EnterFirstLevel();
        game.Play("hold move-left for 20 steps\npress pause\npress menu-down");
        Assert.Equal("Start again", game.Game.Flow.Menu!.SelectedItem.Text);

        game.Play("hold menu-select for 1 step");

        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        Assert.Equal(game.Game.Room.Level.Start, game.Game.Room.Character.Feet);
    }

    [Theory]
    [InlineData(3, "Levels")]
    [InlineData(4, "Title")]
    public void ThePauseMenuLeavesTheLevel(int linesDown, string expected)
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.EnterFirstLevel();
        game.Play("press pause");

        for (int line = 0; line < linesDown; line++)
        {
            game.Play("press menu-down");
        }

        game.Play("press menu-select");

        Assert.Equal(expected, game.Game.Flow.Screen.ToString());
    }

    [Fact]
    public void ChangedSettingsAreKeptForNextTime()
    {
        using (HeadlessGame<SpadeworkGame> game = Start())
        {
            game.Play("press menu-down\npress menu-select");
            Assert.Equal(GameScreen.Settings, game.Game.Flow.Screen);
            game.Play("press menu-left\npress menu-down\npress menu-left\npress menu-down\npress menu-right\npress menu-back");
            Assert.Equal((GameScreen.Title, "Settings"), (game.Game.Flow.Screen, game.Game.Flow.Menu!.SelectedItem.Text));
        }

        using HeadlessGame<SpadeworkGame> again = Start();

        Assert.Equal(
            (50, 70, true),
            (again.Game.Flow.Settings.Current.MusicVolume, again.Game.Flow.Settings.Current.EffectsVolume, again.Game.Flow.Settings.Current.IsFullScreen));
    }

    [Fact]
    public void TheSettingsOfThePauseMenuLeadBackToIt()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.EnterFirstLevel();
        game.Play("press pause\npress menu-down\npress menu-down\npress menu-select");
        Assert.Equal(GameScreen.Settings, game.Game.Flow.Screen);

        game.Play("press menu-back");

        Assert.Equal((GameScreen.Paused, "Settings"), (game.Game.Flow.Screen, game.Game.Flow.Menu!.SelectedItem.Text));
    }

    [Fact]
    public void TheSettingsShowTheLicenses()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("press menu-down\npress menu-select\npress menu-down\npress menu-down\npress menu-down");
        Assert.Equal("Licenses", game.Game.Flow.Menu!.SelectedItem.Text);

        game.Play("hold menu-select for 1 step");

        Assert.True(game.Game.Flow.AreLicensesRequested);
    }

    [Fact]
    public void TheTitleScreenCanCloseTheGame()
    {
        using HeadlessGame<SpadeworkGame> game = Start();

        game.Play("press menu-down\npress menu-down\nhold menu-select for 1 step");

        Assert.True(game.IsClosed);
    }

    [Fact]
    public void ReadingTheDataAgainStaysOnTheScreen()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        game.EnterFirstLevel();
        game.Play("press pause");

        files.Change("menus.json", "\"Continue\"", "\"Go on\"");
        game.Play("press read-data-again");

        Assert.Equal((GameScreen.Paused, "Go on"), (game.Game.Flow.Screen, game.Game.Flow.Menu!.SelectedItem.Text));
    }

    [Theory]
    [InlineData("menus.json", "{seeds} of {allSeeds}, egg", "{seeds} \u6f22", "menus.json")]
    [InlineData("levels/test-room.json", "Test room", "Test \u6f22", "levels/test-room.json")]
    public void ATextThatTheFontCannotDrawIsAMistake(string fileName, string oldText, string newText, string expected)
    {
        files.Change(fileName, oldText, newText);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Start());

        Assert.Contains(expected, error.Message);
    }

    [Fact]
    public void ALineThatDoesNothingIsAMistake()
    {
        files.Change("menus.json", "\"text\": \"Quit\", \"action\": \"quit\"", "\"text\": \"Quit\"");

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => MenusFile.Read(files.Data));

        Assert.Contains("The screen \"Spadework\" needs lines", error.Message);
    }

    [Fact]
    public void TheStateSaysWhatTheScreenShows()
    {
        using HeadlessGame<SpadeworkGame> game = Start();

        game.Play("press menu-select");

        string state = game.GetState().ToJson();
        Assert.Contains("\"screen\": \"levels\"", state, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"selectedMenuText\": \"Test room\"", state);
        Assert.Matches("\"name\": \"Second room\",\\s+\"isOpen\": false", state);
    }

    private HeadlessGame<SpadeworkGame> Start()
    {
        return HeadlessGame.Start(start => new SpadeworkGame(start), data: files.Data, playerFiles: playerFiles);
    }
}
