using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Playback;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Spadework.Tests;

/// <summary>Which sounds the game starts. Nothing is heard.</summary>
public sealed class SoundTests : IDisposable
{
    private readonly TemporaryDataFolder files = new();

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void EverythingThatHappensInALevelHasItsOwnSound()
    {
        SoundsFile sounds = files.Data.Read(SoundsFile.FileName, SoundsFile.Format);

        string[] names = [.. Enum.GetValues<RoomEventKind>().Select(kind => SoundPlayer.Find(sounds, kind).File)];

        Assert.Equal(names.Length, names.Distinct().Count());
    }

    [Fact]
    public void RunningSoundsInStepsThatDifferALittle()
    {
        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();

        game.Play("wait 10 steps\nhold move-left for 5 steps\nhold move-right for 50 steps");

        PlayedSound[] steps = [.. Heard(game, "step")];
        Assert.InRange(steps.Length, 2, 8);
        Assert.True(steps.Select(step => step.Pitch).Distinct().Count() > 1);
        Assert.All(steps, step => Assert.InRange(step.Pitch, 0.88f, 1.12f));
    }

    [Fact]
    public void StandingStillIsSilent()
    {
        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();
        int before = game.PlayedSounds.Count;

        game.Play("wait 120 steps");

        Assert.Equal(before, game.PlayedSounds.Count);
    }

    [Fact]
    public void JumpingAndLandingAreHeardOnce()
    {
        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();

        game.Play("wait 10 steps\nhold jump for 20 steps\nwait 90 steps");

        Assert.Single(Heard(game, "jump"));
        Assert.Single(Heard(game, "land"));
        Assert.Empty(Heard(game, "step"));
    }

    [Fact]
    public void DiggingIsHeardWithItsSwingAndItsEarth()
    {
        files.Change("levels/test-room.json", "\"=\": {", "\"%\": { \"shape\": \"solid\", \"mark\": \"loose-earth\" }, \"=\": {");
        files.Change("levels/test-room.json", ".S.rR#Ll.d#b..d##...", ".S%rR#Ll.d#b..d##...");
        files.Change("sounds/sounds.json", "\"sounds/dig.wav\", \"volume\": 0.9", "\"sounds/dig.wav\", \"volume\": 0.25");
        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();

        game.Play("hold dig for 20 steps");

        Assert.Single(Heard(game, "swing"));
        Assert.Equal(0.25f, Assert.Single(Heard(game, "dig")).Volume);
    }

    [Fact]
    public void TheExitIsHeard()
    {
        ShortLevels.Use(files);
        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();

        game.Play("hold move-right for 12 steps");

        Assert.Single(Heard(game, "exit"));
    }

    [Fact]
    public void TheMenusAreHeard()
    {
        using HeadlessGame<SpadeworkGame> game = Start();

        game.Play("press menu-down\npress menu-up\npress menu-select\npress menu-back");

        Assert.Equal(2, Heard(game, "menu-move").Count());
        Assert.Equal(2, Heard(game, "menu-select").Count());
    }

    [Fact]
    public void APausedLevelIsSilent()
    {
        using HeadlessGame<SpadeworkGame> game = StartInTheRoom();
        game.Play("press pause");
        int before = game.PlayedSounds.Count;

        game.Play("hold move-right and jump and dig for 60 steps");

        Assert.Equal(before, game.PlayedSounds.Count);
    }

    private static IEnumerable<PlayedSound> Heard(HeadlessGame<SpadeworkGame> game, string name)
    {
        return game.PlayedSounds.Where(sound => sound.File == $"sounds/{name}.wav");
    }

    private HeadlessGame<SpadeworkGame> Start()
    {
        return HeadlessGame.Start(start => new SpadeworkGame(start), data: files.Data);
    }

    private HeadlessGame<SpadeworkGame> StartInTheRoom()
    {
        HeadlessGame<SpadeworkGame> game = Start();
        game.EnterFirstLevel();
        return game;
    }
}
