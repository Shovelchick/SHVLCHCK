using Shvlchck.Core;

namespace Shvlchck.Engine.Tests;

public sealed class GameArgumentsTests
{
    [Fact]
    public void EachWayToStartIsUnderstood()
    {
        Assert.IsType<PlayArguments>(GameArguments.Parse([]));
        Assert.Equal(new RecordArguments("a.json"), GameArguments.Parse(["--record", "a.json"]));
        Assert.Equal(new PlayBackArguments("a.txt"), GameArguments.Parse(["--play", "a.txt"]));
        Assert.IsType<HeadlessArguments>(GameArguments.Parse(["--headless", "--steps", "1", "--output", "results"]));
    }

    [Fact]
    public void AllOptionsOfARunAreRead()
    {
        HeadlessArguments arguments = HeadlessArguments.ParseOptions(
        [
            "--steps", "90", "--input", "a.txt", "--seed", "7", "--screenshots", "60,end,0,60", "--size", "640x360",
            "--output", "results",
        ]);

        Assert.Equal((90, "a.txt", 7), (arguments.Steps, arguments.InputPath, arguments.Seed));
        Assert.Equal([0, 60], arguments.ScreenshotSteps);
        Assert.True(arguments.HasLastScreenshot);
        Assert.Equal(new ScreenSize(640, 360), arguments.ScreenSize);
        Assert.Equal("results", arguments.OutputFolder);
    }

    [Theory]
    [InlineData("--record", "--record needs the path of a file.")]
    [InlineData("--headles --steps 1", "The game does not understand '--headles --steps 1'.")]
    [InlineData("--headless --output r", "Say how long to run")]
    [InlineData("--headless --steps 1", "--output is missing.")]
    [InlineData("--headless --step 1 --output r", "There is no option '--step'. Did you mean --steps?")]
    [InlineData("--headless --colour red --output r", "The options are --steps, --input, --seed")]
    [InlineData("--headless --steps", "--steps needs a value after it.")]
    [InlineData("--headless --steps 1 --steps 2 --output r", "--steps is given twice.")]
    [InlineData("--headless --steps 1.5 --output r", "--steps is '1.5'. It must be a whole number, 0 or more.")]
    [InlineData("--headless --steps 1 --seed -1 --output r", "--seed is '-1'.")]
    [InlineData("--headless --steps 9 --screenshots 1,last --output r", "--screenshots has 'last'.")]
    [InlineData("--headless --steps 1 --size 640 --output r", "--size is '640'.")]
    [InlineData("--headless --steps 1 --size 0x10 --output r", "--size is '0x10'.")]
    public void WrongOptionsAreExplained(string commandLine, string expected)
    {
        WrongArgumentsException error = Assert.Throws<WrongArgumentsException>(() => GameArguments.Parse(commandLine.Split(' ')));

        Assert.Contains(expected, error.Message);
    }
}
