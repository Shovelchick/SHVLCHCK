using System.Numerics;
using Shvlchck.Cli.Tests;
using Shvlchck.Core.Input;

namespace Shvlchck.Core.Tests.Input;

public sealed class InputRecordingTests : IDisposable
{
    private const string Good = """
        {
          "formatVersion": 1,
          "stepsPerSecond": 60,
          "stepCount": 5,
          "actions": ["jump", "move-left"],
          "changes": [
            { "step": 1, "strengths": { "jump": 1 }, "screen": { "width": 640, "height": 480 } },
            { "step": 3, "strengths": { "jump": 0, "move-left": 0.5 }, "pointer": { "x": 4.5, "y": 6 } }
          ]
        }
        """;

    private readonly TemporaryFolder folder = new();

    private string RecordingPath => folder.PathTo("new-folder", "game.json");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void AWrittenRecordingIsPlayed()
    {
        InputRecording recording = Load(Good);

        Assert.Equal(5, recording.StepCount);
        Assert.Equal(60, recording.StepsPerSecond);
        Assert.Equal(
            [
                new Seen(0f, 0f, null, new ScreenSize(1, 1)),
                new Seen(1f, 0f, null, new ScreenSize(640, 480)),
                new Seen(1f, 0f, null, new ScreenSize(640, 480)),
                new Seen(0f, 0.5f, new Vector2(4.5f, 6f), new ScreenSize(640, 480)),
                new Seen(0f, 0.5f, new Vector2(4.5f, 6f), new ScreenSize(640, 480)),
            ],
            Play(recording));
    }

    [Fact]
    public void ASavedRecordingGivesExactlyTheSameInput()
    {
        // Numbers such as a third have many digits, and losing one of them could change how a game ends.
        Random random = new(Seed: 5);
        InputState input = new(["jump", "move-left"]);
        InputRecorder recorder = new(input.ActionNames, stepsPerSecond: 60, seed: 7);
        List<Seen> expected = [];

        for (int step = 0; step < 500; step++)
        {
            float jump = random.Next(3) / 3f;
            Vector2? pointer = step < 10 ? null : new Vector2(random.NextSingle() * 1280f, random.Next(3));
            input.Advance([jump, random.NextSingle()], pointer, new ScreenSize(1280, 700 + (step / 100)));
            recorder.Add(input);
            expected.Add(See(input));
        }

        recorder.Finish().Save(RecordingPath);

        InputRecording loaded = InputRecording.Load(RecordingPath);
        Assert.Equal(expected, Play(loaded));
        Assert.Equal(7, loaded.Seed);
    }

    /// <summary>The size of the window comes from the recording, but whether the game is pixel art comes from the game.</summary>
    [Fact]
    public void ARecordedWindowOfAnotherSizeIsStillPixelArt()
    {
        InputState input = new(["jump", "move-left"], new ScreenSize(320, 200) { ArtPixelsPerUnit = 32 });

        InputState lastStep = Load(Good).Play(input).Last();

        Assert.Equal(new ScreenSize(640, 480) { ArtPixelsPerUnit = 32 }, lastStep.ScreenSize);
    }

    [Fact]
    public void ARecordingFitsAGameWhoseActionsHaveAnotherOrder()
    {
        InputState input = new(["duck", "move-left", "jump"], new ScreenSize(320, 200));

        List<(Seen Seen, float Duck)> steps = [.. Load(Good).Play(input).Select(step => (See(step), step.GetStrength("duck")))];

        Assert.Equal(new Seen(0f, 0f, null, new ScreenSize(320, 200)), steps[0].Seen);
        Assert.Equal(new Seen(0f, 0.5f, new Vector2(4.5f, 6f), new ScreenSize(640, 480)), steps[^1].Seen);
        Assert.All(steps, step => Assert.Equal(0f, step.Duck));
    }

    [Fact]
    public void AnActionThatTheGameDoesNotHaveIsExplained()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Load(Good).Play(new InputState(["jump", "walk-left"])));

        Assert.Equal("SHV4002", error.Code);
        Assert.Contains("'move-left', which the game does not have. The game's actions are: jump, walk-left.", error.Message);
    }

    [Fact]
    public void OnlyTheFirstStepsCanBeTaken()
    {
        InputRecording recording = Load(Good);

        Assert.Equal(Play(recording)[..3], Play(recording.TakeFirst(3)));
        Assert.Equal(3, recording.TakeFirst(3).StepCount);
        Assert.Same(recording, recording.TakeFirst(5));
    }

    [Fact]
    public void ASavedRecordingKeepsWhenTheFocusWasLost()
    {
        InputState input = new(["jump"]);
        InputRecorder recorder = new(input.ActionNames, stepsPerSecond: 60, seed: 7);

        foreach (bool wasFocusLost in new[] { false, true, false })
        {
            input.Advance([0f], null, new ScreenSize(640, 480), wasFocusLost);
            recorder.Add(input);
        }

        recorder.Finish().Save(RecordingPath);

        Assert.Equal([false, true, false], InputRecording.Load(RecordingPath).Play().Select(step => step.WasFocusLost));
    }

    [Fact]
    public void ASavedRecordingKeepsThePathsOfDroppedFiles()
    {
        string first = WriteDroppedFile("first.txt");
        string second = WriteDroppedFile("second file.txt");
        InputState input = new(["jump"]);
        InputRecorder recorder = new(input.ActionNames, stepsPerSecond: 60, seed: 7);

        foreach (string[] paths in new string[][] { [], [first, second], [], [first] })
        {
            input.Advance([0f], null, new ScreenSize(640, 480), droppedFiles: [.. paths.Select(path => new DroppedFile(path))]);
            recorder.Add(input);
        }

        recorder.Finish().Save(RecordingPath);

        Assert.Equal<string[]>(
            [[], [first, second], [], [first]],
            InputRecording.Load(RecordingPath).Play().Select(step => step.DroppedFiles.Select(file => file.Path).ToArray()));
    }

    [Fact]
    public void ADroppedFileIsFoundFromTheFolderOfTheRecording()
    {
        string path = WriteDroppedFile("castle.txt");

        InputRecording recording = Load(Good.Replace("\"step\": 3,", "\"step\": 3, \"droppedFiles\": [\"castle.txt\"],"));

        DroppedFile dropped = Assert.Single(recording.Play().SelectMany(step => step.DroppedFiles.ToArray()));
        Assert.Equal(path, dropped.Path);
    }

    [Fact]
    public void AMissingDroppedFileIsNoticedBeforeTheGameStarts()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => Load(Good.Replace("\"step\": 3,", "\"step\": 3, \"droppedFiles\": [\"castle.txt\"],")));

        Assert.Equal("SHV4002", error.Code);
        Assert.Contains("'changes[1].droppedFiles': There is no file", error.Message);
        Assert.Contains(folder.PathTo("castle.txt"), error.Message);
    }

    [Fact]
    public void StepsWithoutChangesTakeNoSpace()
    {
        InputState input = new(["jump"]);
        InputRecorder recorder = new(input.ActionNames, stepsPerSecond: 60, seed: 7);

        for (int step = 0; step < 100_000; step++)
        {
            input.Advance([1f], null, new ScreenSize(640, 480));
            recorder.Add(input);
        }

        recorder.Finish().Save(RecordingPath);

        Assert.InRange(new FileInfo(RecordingPath).Length, 1, 1000);
        Assert.Equal(100_000, InputRecording.Load(RecordingPath).StepCount);
    }

    [Theory]
    [InlineData("\"step\": 3", "\"step\": 1", "'changes[1]' is for step 1, but the change before it is for step 1.")]
    [InlineData("\"step\": 3", "\"step\": 5", "'changes[1]' is for step 5, but the recording ends after step 4.")]
    [InlineData("\"move-left\": 0.5", "\"move-right\": 0.5", "'changes[1]' uses the action 'move-right', which is not in 'actions'.")]
    [InlineData("\"move-left\": 0.5", "\"move-left\": 1.5", "'changes[1].strengths.move-left' is 1.5.")]
    [InlineData("[\"jump\", \"move-left\"]", "[\"jump\", \"move-left\", \"jump\"]", "'actions' has the same name twice.")]
    [InlineData("\"stepCount\": 5", "\"stepCount\": \"5\"", "'stepCount' is \"5\".")]
    public void MistakesAreExplained(string good, string bad, string expectedMessage)
    {
        Assert.Contains(good, Good);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Load(Good.Replace(good, bad)));

        Assert.Equal("SHV4002", error.Code);
        Assert.Contains(expectedMessage, error.Message);
    }

    [Fact]
    public void AMissingRecordingIsExplained()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => InputRecording.Load(RecordingPath));

        Assert.Equal("SHV4002", error.Code);
        Assert.Contains(RecordingPath, error.Message);
    }

    [Fact]
    public void ASavedRecordingTakesThePlaceOfAnOlderOne()
    {
        InputRecording older = Load(Good);
        older.Save(RecordingPath);

        older.TakeFirst(2).Save(RecordingPath);

        Assert.Equal(2, InputRecording.Load(RecordingPath).StepCount);
        Assert.Equal([RecordingPath], GetFilesBesideTheRecording());
    }

    [Fact]
    public void ASaveThatFailsKeepsTheOlderRecording()
    {
        InputRecording recording = Load(Good);
        recording.Save(RecordingPath);
        byte[] older = File.ReadAllBytes(RecordingPath);

        // A folder with the name of the temporary file makes the write fail on every system.
        Directory.CreateDirectory(RecordingPath + ".unfinished");

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => recording.TakeFirst(2).Save(RecordingPath));

        Assert.Equal("SHV4002", error.Code);
        Assert.Contains(RecordingPath, error.Message);
        Assert.Equal(older, File.ReadAllBytes(RecordingPath));
    }

    /// <summary>Here the new file is complete already, but it cannot take the place of the folder.</summary>
    [Fact]
    public void ASaveThatFailsAtTheEndLeavesNoTemporaryFile()
    {
        Directory.CreateDirectory(RecordingPath);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Load(Good).Save(RecordingPath));

        Assert.Equal("SHV4002", error.Code);
        Assert.Equal([RecordingPath], GetFilesBesideTheRecording());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CheckingAPathChangesNoFile(bool hasOlderRecording)
    {
        if (hasOlderRecording)
        {
            Load(Good).Save(RecordingPath);
        }

        byte[]? older = hasOlderRecording ? File.ReadAllBytes(RecordingPath) : null;

        InputRecording.ThrowIfNotWritable(RecordingPath);

        Assert.Equal(older, File.Exists(RecordingPath) ? File.ReadAllBytes(RecordingPath) : null);
        Assert.Equal(hasOlderRecording ? 1 : 0, GetFilesBesideTheRecording().Length);
    }

    [Fact]
    public void ARecordingThatMayNotBeChangedIsNoticedByTheCheck()
    {
        Load(Good).Save(RecordingPath);
        FileInfo file = new(RecordingPath) { IsReadOnly = true };

        try
        {
            ShvlchckException error = Assert.Throws<ShvlchckException>(() => InputRecording.ThrowIfNotWritable(RecordingPath));
            Assert.Equal("SHV4002", error.Code);
        }
        finally
        {
            // A read-only file cannot be deleted after the test.
            file.IsReadOnly = false;
        }
    }

    private string[] GetFilesBesideTheRecording()
    {
        return Directory.GetFileSystemEntries(Path.GetDirectoryName(RecordingPath)!);
    }

    private string WriteDroppedFile(string name)
    {
        string path = folder.PathTo(name);
        File.WriteAllText(path, "");
        return path;
    }

    private InputRecording Load(string json)
    {
        string path = folder.PathTo("recording.json");
        File.WriteAllText(path, json);
        return InputRecording.Load(path);
    }

    private static List<Seen> Play(InputRecording recording)
    {
        return [.. recording.Play().Select(See)];
    }

    private static Seen See(InputState input)
    {
        return new Seen(input.GetStrength("jump"), input.GetStrength("move-left"), input.MousePosition, input.ScreenSize);
    }

    private sealed record Seen(float Jump, float MoveLeft, Vector2? Pointer, ScreenSize Screen);
}
