using System.Numerics;
using Shvlchck.Cli.Tests;
using Shvlchck.Core.Input;

namespace Shvlchck.Core.Tests.Input;

public sealed class InputScriptTests
{
    private static readonly string[] Actions = ["jump", "move-left"];

    [Fact]
    public void EachInstructionTakesItsSteps()
    {
        InputRecording recording = Read(
            """
            # The player waits, then jumps to the left.
            wait 1 step

            hold move-left for 2 steps   # still on the ground
            press jump
            hold move-left at 0.5 and jump for 1 step
            """);

        Assert.Equal(6, recording.StepCount);
        Assert.Equal((60, 9), (recording.StepsPerSecond, recording.Seed));
        Assert.Equal([(0f, 0f), (0f, 1f), (0f, 1f), (1f, 0f), (0f, 0f), (1f, 0.5f)], Play(recording));
    }

    [Fact]
    public void EveryPressCountsAsANewOne()
    {
        InputRecording recording = Read("press jump\npress jump");

        Assert.Equal([true, false, true, false], recording.Play().Select(input => input.WasPressed("jump")));
    }

    [Fact]
    public void AnActionThatIsHeldOnIsNotPressedAgain()
    {
        InputRecording recording = Read("hold jump for 2 steps\nhold jump and move-left for 2 steps");

        Assert.Equal([true, false, false, false], recording.Play().Select(input => input.WasPressed("jump")));
    }

    [Fact]
    public void TheMouseIsThereFromTheNextStepOn()
    {
        InputRecording recording = Read("wait 1 step\nmove mouse to 640 -2.5\nwait 2 steps");
        InputState input = new(Actions);

        Assert.Equal(
            [null, new Vector2(640f, -2.5f), new Vector2(640f, -2.5f)],
            recording.Play(input).Select(step => step.MousePosition).ToArray());
    }

    [Fact]
    public void LosingTheFocusCountsInTheNextStepOnly()
    {
        InputRecording recording = Read("wait 1 step\nlose focus\nwait 2 steps\nlose focus\nwait 1 step");

        Assert.Equal(4, recording.StepCount);
        Assert.Equal([false, true, false, true], recording.Play().Select(input => input.WasFocusLost));
    }

    [Fact]
    public void FilesAreDroppedInTheNextStepOnly()
    {
        using TemporaryFolder folder = new();
        string first = folder.PathTo("first.txt");
        string second = folder.PathTo("second  file.txt");
        File.WriteAllText(first, "");
        File.WriteAllText(second, "");

        InputRecording recording = InputScript.Read(
            $"wait 1 step\ndrop file first.txt\ndrop  file   {second}   # with two spaces in its name\nwait 2 steps",
            "test.txt",
            Actions,
            stepsPerSecond: 60,
            seed: 9,
            folder.FullPath);

        Assert.Equal<string[]>(
            [[], [first, second], []],
            recording.Play().Select(step => step.DroppedFiles.Select(file => file.Path).ToArray()));
    }

    [Fact]
    public void AFolderCanBeDroppedAndMustBeFollowedByAStep()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Read("wait 1 step\ndrop file ."));

        Assert.Contains("A file is dropped after the last step", error.Message);
    }

    [Theory]
    [InlineData("drop file missing.txt\nwait 1 step", "There is no file")]
    [InlineData("drop file", "'drop file' is not an instruction.")]
    [InlineData("jump", "'jump' is not an instruction.")]
    [InlineData("wait 1 step\nlose focus", "The focus is lost after the last step")]
    [InlineData("wait 5", "'wait 5' is not an instruction.")]
    [InlineData("wait 0 steps", "'0' is not a number of steps.")]
    [InlineData("hold jump for many steps", "'many' is not a number of steps.")]
    [InlineData("press jmp", "There is no action named 'jmp'. Did you mean 'jump'?")]
    [InlineData("press fly-to-the-moon", "The game's actions are: jump, move-left.")]
    [InlineData("press", "The name of an action is missing.")]
    [InlineData("press jump and", "The name of an action is missing.")]
    [InlineData("press jump and jump", "The action 'jump' is named twice.")]
    [InlineData("press jump move-left", "There is 'move-left' after 'jump'. Put 'and' between two actions.")]
    [InlineData("hold jump at 2 for 3 steps", "'2' is not a strength.")]
    [InlineData("move mouse to left top", "'left top' is not a place.")]
    [InlineData("move mouse to 1 2", "The mouse moves after the last step")]
    [InlineData("wait 2147483647 steps\nwait 1 step", "All steps together are more than 2147483647.")]
    public void MistakesAreExplained(string script, string expected)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Read(script));

        Assert.Equal("SHV4003", error.Code);
        Assert.Contains(expected, error.Message);
        Assert.Contains("hold move-left for 30 steps", error.Message);
    }

    [Fact]
    public void AllMistakesAreListedWithTheirLines()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Read("press jump\nduck\n\npress duck"));

        Assert.Contains("test.txt, line 2:", error.Message);
        Assert.Contains("test.txt, line 4:", error.Message);
        Assert.DoesNotContain("test.txt, line 1:", error.Message);
    }

    [Fact]
    public void AGameWithoutActionsIsNamedAsTheReason()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => InputScript.Read("press jump", "test.txt", actionNames: [], stepsPerSecond: 60, seed: 0));

        Assert.Contains("The game has no actions, because it has no input.json.", error.Message);
    }

    private static InputRecording Read(string script)
    {
        return InputScript.Read(script, "test.txt", Actions, stepsPerSecond: 60, seed: 9);
    }

    private static List<(float Jump, float MoveLeft)> Play(InputRecording recording)
    {
        return [.. recording.Play(new InputState(Actions)).Select(input => (input.GetStrength("jump"), input.GetStrength("move-left")))];
    }
}
