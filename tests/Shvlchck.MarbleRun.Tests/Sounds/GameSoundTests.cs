using Shvlchck.Core;
using System.Text.Json.Nodes;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.MarbleRun.Tests.Sounds;

/// <summary>Plays the game without a window, and looks at which sounds it starts and stops, and when.</summary>
public sealed class GameSoundTests : IDisposable
{
    private readonly GameData data = GameData.OpenFolder(TestData.Folder);
    private readonly SoundsFile file;
    private readonly HeadlessGame<MarbleRunGame> game;

    public GameSoundTests()
    {
        file = data.Read(SoundsFile.FileName, SoundsFile.Format);
        game = HeadlessGame.Start(start => new MarbleRunGame(start), data: data);
    }

    public void Dispose()
    {
        game.Dispose();
        data.Dispose();
    }

    [Fact]
    public void TheTunePlaysFromTheStartAndNeverStops()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-up for 30 steps\npress pause\nwait 30 steps");

        PlayedSound tune = Assert.Single(game.PlayedSounds, sound => sound.IsMusic);
        Assert.Equal((1L, file.Music.File, null), (tune.Step, tune.File, tune.StoppedStep));
    }

    [Fact]
    public void MenusSoundWhenALineIsSelectedOrChosen()
    {
        game.Play("press menu-back");
        Assert.Empty(GetEffects());

        game.Play("press menu-down");
        Assert.Equal([file.Events.MenuMove.File], GetEffects());

        game.Play("press menu-up\npress menu-select\npress menu-back");
        Assert.Equal(
            [file.Events.MenuMove.File, file.Events.MenuMove.File, file.Events.MenuSelect.File, file.Events.MenuSelect.File],
            GetEffects());
    }

    [Fact]
    public void TheRollingSoundStartsWithThePushAndStopsAtRest()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("wait 60 steps");
        Assert.Empty(GetRollingSounds());

        // To the right the ground is flat, so the marble does not roll back.
        game.Play("hold push-right for 10 steps");
        long firstStep = Assert.Single(GetRollingSounds()).Step;
        Assert.InRange(game.StepCount - firstStep, 5, 9);
        Assert.Null(GetRollingSounds()[0].StoppedStep);

        PlayUntil("wait 1 step", () => game.Game.Run.RollingSpeed < file.Rolling.SlowestSpeed);
        game.Play("wait 60 steps");
        Assert.NotNull(Assert.Single(GetRollingSounds()).StoppedStep);
    }

    [Fact]
    public void TheRollingSoundFollowsTheSpeed()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-up for 15 steps");
        (float slowVolume, float slowPitch) = GetRollingState();

        game.Play("hold push-up for 15 steps");
        (float fastVolume, float fastPitch) = GetRollingState();

        Assert.True(fastVolume > slowVolume * 1.3f, $"The volume went from {slowVolume} to {fastVolume}.");
        Assert.True(fastPitch > slowPitch * 1.1f, $"The pitch went from {slowPitch} to {fastPitch}.");
    }

    [Fact]
    public void TheRollingSoundStopsBehindAMenuAndInTheAir()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-up for 30 steps\npress pause\nwait 30 steps");
        Assert.NotNull(Assert.Single(GetRollingSounds()).StoppedStep);

        // On with the course, and over the near edge beside the wall.
        game.Play("press pause\npress restart\nhold push-right for 100 steps");
        PlayUntil("hold push-down for 1 step", () => !game.Game.Run.TouchesGround && game.Game.Run.Marble.Position.Y < -1f);
        Assert.All(GetRollingSounds(), sound => Assert.NotNull(sound.StoppedStep));
    }

    [Fact]
    public void AFallIsHeardOnceWhenTheMarbleReturns()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-right for 100 steps");

        PlayUntil("hold push-down for 1 step", () => game.Game.Run.FallCount == 1);
        PlayedSound fall = Assert.Single(game.PlayedSounds, sound => sound.File == file.Events.Fall.File);
        Assert.Equal(game.StepCount, fall.Step);

        game.Play("wait 60 steps");
        Assert.Single(game.PlayedSounds, sound => sound.File == file.Events.Fall.File);
    }

    /// <summary>The wall at the near end is one tile away from the start.</summary>
    [Fact]
    public void AHarderHitIsLouder()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-down at 0.3 for 180 steps");
        PlayedSound soft = GetFirstWallHit();

        game.Play("press restart\nhold push-up for 40 steps");
        long secondTry = game.StepCount;
        PlayUntil("hold push-down for 1 step", () => GetWallHits().Any(hit => hit.Step > secondTry));
        PlayedSound hard = GetWallHits().First(hit => hit.Step > secondTry);

        Assert.True(hard.Volume > soft.Volume + 0.1f, $"The soft hit has the volume {soft.Volume}, and the hard one {hard.Volume}.");
        Assert.InRange(hard.Volume, 0f, file.Hits.Wall.Volume);
        Assert.Equal(0f, soft.Pan, 0.01f);
    }

    [Fact]
    public void AWallOnTheLeftIsHeardOnTheLeft()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-left for 60 steps");

        Assert.Equal(-file.Hits.SideWidth, GetFirstWallHit().Pan, 0.01f);
    }

    /// <summary>The clock starts with the first push, and shows each of the last seconds once.</summary>
    [Fact]
    public void TheLastSecondsAreHeard()
    {
        using TemporaryDataFolder folder = new();
        string course = folder.Read("courses/test-course.json");
        folder.Write("courses/test-course.json", course.Replace("\"seconds\": 3600", "\"seconds\": 12", StringComparison.Ordinal));
        using GameData shortData = GameData.OpenFolder(folder.Path);
        using HeadlessGame<MarbleRunGame> shortGame = HeadlessGame.Start(start => new MarbleRunGame(start), data: shortData);

        shortGame.Play(TestData.StartFirstCourse);
        shortGame.Play("hold push-up for 1 step\nwait 780 steps");

        long[] steps = [.. shortGame.PlayedSounds.Where(sound => sound.File == file.Events.LastSecond.File).Select(sound => sound.Step)];
        Assert.Equal(10, steps.Length);
        Assert.All(steps.Zip(steps.Skip(1)), pair => Assert.InRange(pair.Second - pair.First, 59, 61));
        Assert.Single(shortGame.PlayedSounds, sound => sound.File == file.Events.Lose.File);
    }

    [Theory]
    [InlineData("\"slowestSpeed\": 0.4", "\"slowestSpeed\": 20", "'fastestSpeed' is 14, but it must be more than 'slowestSpeed', which is 20.")]
    [InlineData("\"weakestHit\": 1.5", "\"weakestHit\": 12", "'strongestHit' is 12, but it must be more than 'weakestHit', which is 12.")]
    public void NumbersTheWrongWayAroundAreExplained(string right, string wrong, string message)
    {
        using TemporaryDataFolder folder = new();
        string text = folder.Read(SoundsFile.FileName);
        Assert.Contains(right, text);
        folder.Write(SoundsFile.FileName, text.Replace(right, wrong, StringComparison.Ordinal));
        using GameData wrongData = GameData.OpenFolder(folder.Path);

        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => HeadlessGame.Start(start => new MarbleRunGame(start), data: wrongData).Dispose());

        Assert.Contains($"sounds/sounds.json: {message}", error.Message);
    }

    /// <summary>The recorded game has a checkpoint, a fall, three finishes and a loss.</summary>
    [Fact]
    public void EveryEventOfTheRecordedGameIsHeard()
    {
        using GameData seriesData = GameData.OpenFolder(Path.Combine(TestData.Recordings, "series"));
        using HeadlessGame<MarbleRunGame> series = HeadlessGame.Start(start => new MarbleRunGame(start), data: seriesData);

        series.Play(File.ReadAllText(Path.Combine(TestData.Recordings, "three-courses.txt")));

        Dictionary<string, int> counts = series.PlayedSounds.CountBy(sound => sound.File).ToDictionary();
        EventSounds events = file.Events;
        Assert.Equal(1, counts[events.Checkpoint.File]);
        Assert.Equal(1, counts[events.Fall.File]);
        Assert.Equal(3, counts[events.Finish.File]);
        Assert.Equal(1, counts[events.Lose.File]);
    }

    private string[] GetEffects()
    {
        return [.. game.PlayedSounds.Where(sound => !sound.IsMusic).Select(sound => sound.File)];
    }

    private PlayedSound[] GetWallHits()
    {
        return [.. game.PlayedSounds.Where(sound => sound.File == file.Hits.Wall.File)];
    }

    private PlayedSound GetFirstWallHit()
    {
        return Assert.IsType<PlayedSound>(GetWallHits().FirstOrDefault());
    }

    private PlayedSound[] GetRollingSounds()
    {
        return [.. game.PlayedSounds.Where(sound => sound.IsLoop)];
    }

    private (float Volume, float Pitch) GetRollingState()
    {
        JsonNode state = JsonNode.Parse(game.GetState().ToJson())!["rollingSound"]!;
        Assert.True((bool)state["isPlaying"]!);
        return ((float)state["volume"]!, (float)state["pitch"]!);
    }

    private void PlayUntil(string script, Func<bool> isReached)
    {
        for (int count = 0; count < 600; count++)
        {
            if (isReached())
            {
                return;
            }

            game.Play(script);
        }

        Assert.Fail("It did not happen within 10 seconds.");
    }
}
