using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Core.Input;

namespace Shvlchck.Engine.Tests;

/// <summary>Records without a window. The tests play the part of the game and add the steps themselves.</summary>
public sealed class RecordingSessionTests : IDisposable
{
    private const string OlderRecording = "an older recording";

    private readonly TemporaryFolder folder = new();
    private readonly StringWriter errors = new();
    private readonly InputRecorder recorder = new(["jump"], stepsPerSecond: 30, seed: 8);

    private string RecordingPath => folder.PathTo("recording.json");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void AGameThatEndsWellReplacesTheOlderRecording(int stepCount)
    {
        File.WriteAllText(RecordingPath, OlderRecording);

        Record(() => AddSteps(stepCount));

        InputRecording recording = InputRecording.Load(RecordingPath);
        Assert.Equal((stepCount, 30, 8), (recording.StepCount, recording.StepsPerSecond, recording.Seed));
        Assert.Equal([RecordingPath], Directory.GetFileSystemEntries(folder.FullPath));
    }

    /// <summary>The program can also be ended from outside, and then nothing can clean up.</summary>
    [Fact]
    public void TheOlderRecordingIsThereWhileTheGameRuns()
    {
        File.WriteAllText(RecordingPath, OlderRecording);
        string? recordingDuringTheGame = null;

        Record(() =>
        {
            AddSteps(1);
            recordingDuringTheGame = File.ReadAllText(RecordingPath);
        });

        Assert.Equal(OlderRecording, recordingDuringTheGame);
    }

    [Fact]
    public void AGameThatNeverRanAStepKeepsTheOlderRecording()
    {
        File.WriteAllText(RecordingPath, OlderRecording);

        AssertGameFails(stepCount: 0);

        Assert.Equal(OlderRecording, File.ReadAllText(RecordingPath));
        Assert.Equal([RecordingPath], Directory.GetFileSystemEntries(folder.FullPath));
    }

    [Fact]
    public void AGameThatNeverRanAStepLeavesNoRecording()
    {
        AssertGameFails(stepCount: 0);

        Assert.Empty(Directory.GetFileSystemEntries(folder.FullPath));
    }

    [Fact]
    public void AnErrorWhilePlayingKeepsTheStepsBeforeIt()
    {
        File.WriteAllText(RecordingPath, OlderRecording);

        AssertGameFails(stepCount: 3);

        Assert.Equal(3, InputRecording.Load(RecordingPath).StepCount);
        Assert.Equal("", errors.ToString());
    }

    [Fact]
    public void TheErrorOfTheGameIsKeptWhenSavingFailsToo()
    {
        File.WriteAllText(RecordingPath, OlderRecording);

        AssertGameFails(stepCount: 3, beforeError: MakeSavingFail);

        Assert.Contains("SHV4002", errors.ToString());
        Assert.Equal(OlderRecording, File.ReadAllText(RecordingPath));
    }

    [Fact]
    public void AFailedSaveIsAnErrorWhenTheGameEndedWell()
    {
        File.WriteAllText(RecordingPath, OlderRecording);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Record(() =>
        {
            AddSteps(3);
            MakeSavingFail();
        }));

        Assert.Equal("SHV4002", error.Code);
        Assert.Equal(OlderRecording, File.ReadAllText(RecordingPath));
    }

    /// <summary>A folder with the name of the temporary file makes the write fail on every system.</summary>
    private void MakeSavingFail()
    {
        Directory.CreateDirectory(RecordingPath + ".unfinished");
    }

    private void AssertGameFails(int stepCount, Action? beforeError = null)
    {
        InvalidOperationException expected = new("The game is broken.");

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => Record(() =>
        {
            AddSteps(stepCount);
            beforeError?.Invoke();
            throw expected;
        }));

        Assert.Same(expected, error);
    }

    private void Record(Action playGame)
    {
        new RecordingSession(RecordingPath, errors).Run(recorder, playGame);
    }

    private void AddSteps(int count)
    {
        InputState input = new(["jump"]);

        for (int step = 0; step < count; step++)
        {
            input.Advance([1f], mousePosition: null, new ScreenSize(40, 20));
            recorder.Add(input);
        }
    }
}
