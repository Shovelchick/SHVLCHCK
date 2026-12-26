using System.Text.Json.Nodes;
using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Jukebox;
using Shvlchck.Menus;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Jukebox.Tests;

/// <summary>Uses the menus of the real jukebox, without a window.</summary>
public sealed class JukeboxMenuTests
{
    private const string DataFolder = "games/Jukebox/src/data";

    [Fact]
    public void TheMenuOpensWithItsKeyAndWithItsButton()
    {
        using HeadlessGame<JukeboxGame> game = Start();

        game.Play("press pause");
        Assert.Equal("Jukebox", game.Game.Menu.Current!.Screen.Heading);
        game.Play("press pause");
        Assert.Null(game.Game.Menu.Current);

        // To the bottom right corner, where the button is.
        game.Play(string.Concat(Enumerable.Repeat("press choose-right\npress choose-down\n", 10)));
        Assert.Equal("Menu", game.Game.Buttons.Chosen.Text);
        game.Play("press press-button");
        Assert.NotNull(game.Game.Menu.Current);
    }

    [Fact]
    public void TheMusicGoesOnBehindTheMenuButItsButtonsDoNotMove()
    {
        using HeadlessGame<JukeboxGame> game = Start();
        game.Play("press pause\npress choose-down\nwait 200 steps");

        Assert.Equal("Exploration", game.Game.Buttons.Chosen.Text);
        Assert.Equal(2, game.Game.Position.Bar);
        Assert.Null(game.PlayedSounds[0].StoppedStep);
    }

    [Fact]
    public void BackLeadsFromTheSongsToTheMenuAndToTheMusic()
    {
        using HeadlessGame<JukeboxGame> game = Start();
        game.Play("press pause\npress menu-down\npress menu-select");
        Assert.Equal("Songs", game.Game.Menu.Current!.Screen.Heading);
        Assert.Equal(["Test1", "Back"], game.Game.Menu.Current.Screen.Items.Select(item => item.Text));

        game.Play("press menu-back");
        Assert.Equal("Jukebox", game.Game.Menu.Current!.Screen.Heading);

        game.Play("press menu-back");
        Assert.Null(game.Game.Menu.Current);
    }

    [Fact]
    public void TheSettingsAreKept()
    {
        PlayerFiles playerFiles = PlayerFiles.InMemory();

        using (HeadlessGame<JukeboxGame> game = Start(playerFiles))
        {
            game.Play("press pause");
            ChooseLine(game, MenuSetting.MusicVolume);
            game.Play("press menu-left\npress menu-left");
            ChooseLine(game, MenuSetting.FullScreen);
            game.Play("press menu-select");
        }

        using HeadlessGame<JukeboxGame> restarted = Start(playerFiles);
        JsonNode settings = JsonNode.Parse(restarted.GetState().ToJson())!["settings"]!;
        Assert.Equal((80, true), ((int)settings["musicVolume"]!, (bool)settings["isFullScreen"]!));
    }

    [Fact]
    public void ANewPlayerHearsTheSongAsInTheEditor()
    {
        using HeadlessGame<JukeboxGame> game = Start();

        JsonNode settings = JsonNode.Parse(game.GetState().ToJson())!["settings"]!;
        Assert.Equal((100, false), ((int)settings["musicVolume"]!, (bool)settings["isFullScreen"]!));
        Assert.Equal(1f, game.PlayedSounds[0].Volume);
    }

    [Fact]
    public void TheLicensesAndQuitAreInTheMenu()
    {
        using HeadlessGame<JukeboxGame> game = Start();
        game.Play("press pause");

        // Without a window nothing opens, but the game must go on.
        ChooseLine(game, MenuAction.Licenses);
        game.Play("press menu-select\nwait 1 step");
        Assert.False(game.IsClosed);

        ChooseLine(game, MenuAction.Quit);
        game.Play("press menu-select");
        Assert.True(game.IsClosed);
    }

    [Fact]
    public void EverySongOfTheDataFileCanBeChosen()
    {
        using TemporaryFolder folder = CopyData();
        Change(folder, "music.json", "\"title\": \"Test1\" }]", "\"title\": \"Test1\" }, { \"file\": \"songs/second.song\", \"title\": \"Second\" }]");
        File.Copy(folder.PathTo("songs", "test1.song"), folder.PathTo("songs", "second.song"));
        using GameData data = GameData.OpenFolder(folder.FullPath);
        using HeadlessGame<JukeboxGame> game = HeadlessGame.Start(start => new JukeboxGame(start), data: data);

        game.Play("press pause\npress menu-down\npress menu-select\npress menu-down\npress menu-select");

        Assert.Equal("Second", game.Game.Deck.Title);
        Assert.Equal("songs/second.song", game.PlayedSounds[^1].File);
    }

    [Theory]
    [InlineData("music.json", "{ \"file\": \"songs/test1.song\", \"title\": \"Test1\" }", "", "'songs' is empty")]
    [InlineData("menus.json", "\"action\": \"quit\"", "\"action\": \"playSong\"", "uses 'playSong', but the game adds those lines")]
    public void AMistakeInTheDataIsExplained(string file, string good, string bad, string expected)
    {
        using TemporaryFolder folder = CopyData();
        Change(folder, file, good, bad);
        using GameData data = GameData.OpenFolder(folder.FullPath);

        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => HeadlessGame.Start(start => new JukeboxGame(start), data: data));

        Assert.StartsWith($"JUKEBOX1: {file}: ", error.Message);
        Assert.Contains(expected, error.Message);
    }

    private static HeadlessGame<JukeboxGame> Start(PlayerFiles? playerFiles = null)
    {
        return HeadlessGame.Start(start => new JukeboxGame(start), playerFiles: playerFiles);
    }

    private static void ChooseLine(HeadlessGame<JukeboxGame> game, MenuSetting setting)
    {
        ChooseLine(game, item => item.Setting == setting);
    }

    private static void ChooseLine(HeadlessGame<JukeboxGame> game, MenuAction action)
    {
        ChooseLine(game, item => item.Action == action);
    }

    private static void ChooseLine(HeadlessGame<JukeboxGame> game, Predicate<MenuItem<MenuAction>> isWanted)
    {
        Menu<MenuAction> menu = game.Game.Menu.Current!;
        Assert.Contains(menu.Screen.Items, isWanted);

        while (!isWanted(menu.SelectedItem))
        {
            game.Play("press menu-down");
        }
    }

    private static TemporaryFolder CopyData()
    {
        TemporaryFolder folder = new();
        string source = Path.Combine(SavedSchema.FindRepository(), DataFolder);

        foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string target = folder.PathTo(Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }

        return folder;
    }

    private static void Change(TemporaryFolder folder, string file, string good, string bad)
    {
        string text = File.ReadAllText(folder.PathTo(file));
        Assert.Contains(good, text);
        File.WriteAllText(folder.PathTo(file), text.Replace(good, bad));
    }
}
