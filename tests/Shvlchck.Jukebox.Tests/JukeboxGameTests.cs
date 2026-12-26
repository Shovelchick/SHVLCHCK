using Shvlchck.Engine;
using Shvlchck.Games.Jukebox;
using Shvlchck.Music;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Jukebox.Tests;

/// <summary>Plays the real jukebox with its real data, without a window.</summary>
public sealed class JukeboxGameTests
{
    /// <summary>The song has 80 beats in a minute, so a beat takes three quarters of a second.</summary>
    private const int StepsPerBeat = 45;

    private const int StepsPerBar = 4 * StepsPerBeat;

    [Fact]
    public void TheSongStartsByItself()
    {
        using HeadlessGame<JukeboxGame> game = Start();

        PlayedSound song = Assert.Single(game.PlayedSounds);
        Assert.Equal(new PlayedSound(Step: 0, "songs/test1.song", IsMusic: true, Volume: 1f, Pan: 0f, Pitch: 1f), song);
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 1), game.Game.Position);
    }

    [Fact]
    public void EveryBeatIsShownInItsStep()
    {
        using HeadlessGame<JukeboxGame> game = Start();

        game.Play($"wait {StepsPerBeat - 1} steps");
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 1), game.Game.Position);

        game.Play("wait 1 step");
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 2), game.Game.Position);

        game.Play($"wait {StepsPerBar} steps");
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 2, Beat: 2), game.Game.Position);
    }

    [Fact]
    public void TwoRunsReportExactlyTheSame()
    {
        using HeadlessGame<JukeboxGame> first = Start();
        using HeadlessGame<JukeboxGame> second = Start();

        // The intro has two bars, so this is behind it.
        first.Play("wait 500 steps");
        second.Play("wait 200 steps\nwait 300 steps");

        string report = first.GetState().ToJson();
        Assert.Equal(report, second.GetState().ToJson());
        Assert.Contains("\"section\": \"A\"", report);
        Assert.Contains("\"name\": \"CounterMelody\"", report);
    }

    [Fact]
    public void EveryLayerOfTheSongMovesItsBar()
    {
        using HeadlessGame<JukeboxGame> game = Start();
        HashSet<SongLayer> movedLayers = [];

        // Down the first column to the state "boss", which is the only one with every layer.
        game.Play("press choose-down\npress choose-down\npress choose-down\npress press-button");
        Assert.Equal("Boss", game.Game.Buttons.Chosen.Text);

        game.Play(
            $"wait {16 * StepsPerBar} steps",
            () => movedLayers.UnionWith(game.Game.Bars.Where(bar => bar.Level > 0.2f).Select(bar => bar.Layer)));

        Assert.Equal(Enum.GetValues<SongLayer>(), movedLayers.Order());
    }

    [Fact]
    public void TheLicensesCanBeOpenedWhileTheSongPlays()
    {
        using HeadlessGame<JukeboxGame> game = Start();

        // Without a window nothing opens, but the action must exist and the game must go on.
        game.Play("press show-licenses\nwait 1 step");

        Assert.Equal(3, game.StepCount);
    }

    /// <summary>When a record in DataFiles.cs changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (MusicFile.Format.CreateSchema(), "games/Jukebox/src/schemas/music.schema.json"),
            (LookFile.Format.CreateSchema(), "games/Jukebox/src/schemas/look.schema.json"),
            (ButtonsFile.Format.CreateSchema(), "games/Jukebox/src/schemas/buttons.schema.json"),
            (MenusFile.Format.CreateSchema(), "games/Jukebox/src/schemas/menus.schema.json"));
    }

    private static HeadlessGame<JukeboxGame> Start()
    {
        return HeadlessGame.Start(start => new JukeboxGame(start));
    }
}
