using System.Text.Json.Nodes;
using Shvlchck.Cli.Tests;
using Shvlchck.Engine;
using Shvlchck.Games.Jukebox;
using Shvlchck.Music;

namespace Shvlchck.Jukebox.Tests;

/// <summary>Drags files onto the real jukebox, without a window.</summary>
public sealed class DroppedFileTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly HeadlessGame<JukeboxGame> game = HeadlessGame.Start(start => new JukeboxGame(start));

    public void Dispose()
    {
        game.Dispose();
        folder.Dispose();
    }

    [Fact]
    public void ADraggedProjectPlaysAtOnce()
    {
        string path = folder.PathTo("Castle at night" + DroppedProject.Ending);
        DroppedProject.WriteWithStates(path);
        game.Play("wait 200 steps");

        Drop(path);

        Assert.Equal("Castle at night", game.Game.Deck.Title);
        Assert.Null(game.Game.Deck.Message);
        Assert.Equal("exploration", game.Game.Deck.Player.State);
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 1), game.Game.Position);
        Assert.Equal(["songs/test1.song", Path.GetFileName(path)], game.PlayedSounds.Select(sound => sound.File));
        Assert.Equal(201, game.PlayedSounds[0].StoppedStep);
        Assert.Equal(201, game.PlayedSounds[1].Step);
    }

    [Fact]
    public void ItsButtonsChangeTheNewSong()
    {
        string path = folder.PathTo("castle.txt");
        DroppedProject.WriteWithStates(path);
        SongPlayer playerBefore = game.Game.Deck.Player;
        Drop(path);

        game.Play($"press choose-right\npress press-button\nwait {DroppedProject.StepsPerBar} steps");

        Assert.Equal("combat", game.Game.Deck.Player.State);
        Assert.Equal("exploration", playerBefore.State);
        Assert.Null(playerBefore.NextState);
    }

    [Fact]
    public void TheSameFileIsReadAnew()
    {
        string path = folder.PathTo("castle" + DroppedProject.Ending);
        DroppedProject.WriteWithStates(path);
        Drop(path);
        Assert.Equal(8, game.Game.Deck.Player.Song.StateNames.Count);

        DroppedProject.WriteWithStates(path, "rooftop");
        Drop(path);

        Assert.Contains("rooftop", game.Game.Deck.Player.Song.StateNames);
        Assert.Equal(3, game.PlayedSounds.Count);
    }

    [Fact]
    public void AFileThatCannotBePlayedShowsAMessageAndTheMusicGoesOn()
    {
        string song = DroppedProject.ReadShippedSong().ToJsonString();
        JsonObject newer = DroppedProject.ReadShippedSong();
        newer["schemaVersion"] = 6;
        JsonObject older = DroppedProject.ReadShippedSong();
        older["schemaVersion"] = 4;
        SongPlayer player = game.Game.Deck.Player;

        AssertMessage("holiday.jpg is not a project of the Soundtrack Editor", Write("holiday.jpg", "JFIF"));
        AssertMessage("newer.txt is from a newer Soundtrack Editor.", Write("newer.txt", newer.ToJsonString()));
        AssertMessage("older.txt is from an older Soundtrack Editor.", Write("older.txt", older.ToJsonString()));
        AssertMessage("half.txt is damaged", Write("half.txt", song[..(song.Length / 2)]));
        AssertMessage("cannot be opened", folder.FullPath);

        Assert.Same(player, game.Game.Deck.Player);
        Assert.Single(game.PlayedSounds);
        Assert.Null(game.PlayedSounds[0].StoppedStep);
        Assert.Equal("Test1", game.Game.Deck.Title);
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 1), game.Game.Position);
    }

    [Fact]
    public void TheMessageGoesAwayAfterAWhileOrWithTheNextSong()
    {
        string wrong = Write("diary.txt", "Dear diary");
        Drop(wrong);
        game.Play("wait 590 steps");
        Assert.NotNull(game.Game.Deck.Message);
        game.Play("wait 20 steps");
        Assert.Null(game.Game.Deck.Message);

        Drop(wrong);
        string song = folder.PathTo("castle.txt");
        DroppedProject.WriteWithStates(song);
        Drop(song);
        Assert.Null(game.Game.Deck.Message);
    }

    [Fact]
    public void TheFirstOfSeveralFilesPlays()
    {
        DroppedProject.WriteWithStates(folder.PathTo("first.txt"));
        DroppedProject.WriteWithStates(folder.PathTo("second.txt"));

        game.Play($"drop file {folder.PathTo("first.txt")}\ndrop file {folder.PathTo("second.txt")}\nwait 1 step");

        Assert.Equal("first", game.Game.Deck.Title);
    }

    [Fact]
    public void AFileClosesTheMenuThatWouldCoverIt()
    {
        game.Play("press pause");
        Assert.NotNull(game.Game.Menu.Current);

        Drop(Write("diary.txt", "Dear diary"));

        Assert.Null(game.Game.Menu.Current);
    }

    [Fact]
    public void ASongOfTheJukeboxCanBeChosenAgain()
    {
        string path = folder.PathTo("castle.txt");
        DroppedProject.WriteWithStates(path);
        Drop(path);

        game.Play("press pause\npress menu-down\npress menu-select\npress menu-select");

        Assert.Equal("Test1", game.Game.Deck.Title);
        Assert.Null(game.Game.Menu.Current);
        Assert.Equal("songs/test1.song", game.PlayedSounds[^1].File);
    }

    [Fact]
    public void NamesThatTheFontDoesNotHaveCanBeDrawn()
    {
        string path = folder.PathTo("Käfer 危険 " + new string('x', 100) + ".txt");
        DroppedProject.WriteWithStates(path);
        Drop(path);
        Assert.Equal("Kafer ?? xxxxxxxxxxxxxxxxxxxxxxxxxxxx...", game.Game.Deck.Title);

        string picture = Write("危険.jpg", "JFIF");
        Drop(picture);
        Assert.StartsWith("??.jpg is not", game.Game.Deck.Message);
    }

    private void AssertMessage(string expected, string path)
    {
        Drop(path);
        Assert.Contains(expected, game.Game.Deck.Message);
        Assert.Contains("\"message\": \"", game.GetState().ToJson());
    }

    private string Write(string name, string contents)
    {
        string path = folder.PathTo(name);
        File.WriteAllText(path, contents);
        return path;
    }

    private void Drop(string path)
    {
        game.Play($"drop file {path}\nwait 1 step");
    }
}
