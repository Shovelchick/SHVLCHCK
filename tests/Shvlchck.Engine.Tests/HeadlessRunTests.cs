using System.Text.Json.Nodes;
using Shvlchck.Core;

namespace Shvlchck.Engine.Tests;

/// <summary>Runs without screenshots, so this needs no graphics card.</summary>
public sealed class HeadlessRunTests : IDisposable
{
    private readonly TestGameData files = new();
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();

    private string OutputFolder => files.Folder.PathTo("results");

    private string StatePath => Path.Combine(OutputFolder, "state.json");

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void AScriptIsPlayedAndTheStateIsSavedAndPrinted()
    {
        string script = files.WriteFile("jumps.txt", "press jump\npress jump\nwait 6 steps");

        Assert.Equal(0, Run("--input", script, "--seed", "3"));

        JsonNode report = JsonNode.Parse(File.ReadAllText(StatePath))!;
        Assert.Equal((10, 3), ((int)report["steps"]!, (int)report["seed"]!));
        Assert.False((bool)report["closedItself"]!);
        Assert.Equal(2, (int)report["state"]!["jumps"]!);
        Assert.Contains("Ran 10 steps (0.3 seconds of the game)", output.ToString());
        Assert.Contains("\"jumps\": 2", output.ToString());
        Assert.Empty(errors.ToString());
    }

    [Fact]
    public void TwoRunsWriteExactlyTheSameFile()
    {
        Run("--steps", "50", "--seed", "3");
        string first = File.ReadAllText(StatePath);

        Run("--steps", "50", "--seed", "3");
        Assert.Equal(first, File.ReadAllText(StatePath));

        Run("--steps", "50", "--seed", "4");
        Assert.NotEqual(first, File.ReadAllText(StatePath));
    }

    [Theory]
    [InlineData("3", 1, 3)]
    [InlineData("20", 2, 20)]
    public void TheNumberOfStepsCanBeOtherThanThatOfTheInput(string steps, int expectedJumps, int expectedSteps)
    {
        string script = files.WriteFile("jumps.txt", "press jump\nwait 2 steps\npress jump");

        Assert.Equal(0, Run("--input", script, "--steps", steps));

        JsonNode report = JsonNode.Parse(File.ReadAllText(StatePath))!;
        Assert.Equal(expectedSteps, (int)report["steps"]!);
        Assert.Equal(expectedJumps, (int)report["state"]!["jumps"]!);
    }

    [Fact]
    public void TheSeedOfARecordingIsUsed()
    {
        string recording = files.WriteFile("recording.json", """
            { "formatVersion": 1, "stepsPerSecond": 30, "seed": 12, "stepCount": 4, "actions": ["jump"], "changes": [] }
            """);

        Assert.Equal(0, Run("--input", recording));

        Assert.Equal(12, (int)JsonNode.Parse(File.ReadAllText(StatePath))!["seed"]!);
        Assert.Contains("made with the seed 12", RunAndGetError("--input", recording, "--seed", "1").Message);
    }

    [Fact]
    public void AMistakeInTheGameNamesTheStepAndTheLineOfCode()
    {
        int exitCode = Run(start => new RecordingGame(start) { BrokenStep = 45 }, "--steps", "100");

        Assert.Equal(3, exitCode);
        Assert.Contains("failed while running step 45 (at 1.50 seconds)", errors.ToString());
        Assert.Contains("The game is broken.", errors.ToString());
        Assert.Contains("RecordingGame.cs", errors.ToString());
    }

    [Fact]
    public void AGameThatClosesItselfIsNoMistake()
    {
        Assert.Equal(0, Run(start => new RecordingGame(start) { LastStep = 4 }, "--steps", "100"));

        Assert.Contains("The game closed itself after 5 steps.", output.ToString());
        Assert.True((bool)JsonNode.Parse(File.ReadAllText(StatePath))!["closedItself"]!);
    }

    [Fact]
    public void AGameThatSaysNothingGetsAdvice()
    {
        Assert.Equal(0, Run(start => new RecordingGame(start) { SaysNothing = true }, "--steps", "1"));

        Assert.Contains("Override ReportState", output.ToString());
    }

    [Fact]
    public void TheGameAlsoDrawsWhenNobodyWantsAPicture()
    {
        RecordingGame? game = null;

        Run(start => game = new RecordingGame(start), "--steps", "2");

        Assert.Equal("draw", game!.Calls[^1]);
    }

    [Fact]
    public void AMissingOrUnknownInputFileIsExplained()
    {
        Assert.Contains("Could not read the script", RunAndGetError("--input", files.Folder.PathTo("missing.txt")).Message);
        Assert.Contains("neither a recording nor a script", RunAndGetError("--input", "input.yaml").Message);
    }

    [Fact]
    public void ResultsThatCannotBeSavedAreNotTheFaultOfTheGame()
    {
        // A file is in the place of the folder.
        files.WriteFile("results", "");

        Assert.Equal(1, Run("--steps", "1"));

        Assert.Contains("Could not save the results.", errors.ToString());
    }

    [Fact]
    public void AScreenshotAfterTheEndIsRefused()
    {
        WrongArgumentsException error = Assert.Throws<WrongArgumentsException>(() => Run("--steps", "10", "--screenshots", "5,11"));

        Assert.Contains("--screenshots has step 11, but the run ends after 10 steps", error.Message);
    }

    private int Run(params string[] options)
    {
        return Run(start => new RecordingGame(start), options);
    }

    private int Run(Func<GameStart, RecordingGame> createGame, params string[] options)
    {
        HeadlessArguments arguments = HeadlessArguments.ParseOptions([.. options, "--output", OutputFolder]);
        return new HeadlessRun(arguments, files.Data, output, errors).Run(createGame);
    }

    private ShvlchckException RunAndGetError(params string[] options)
    {
        return Assert.Throws<ShvlchckException>(() => Run(options));
    }
}
