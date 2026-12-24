using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Tests;

public sealed class ProgramRunnerTests
{
    [Fact]
    public async Task ReturnsWhatTheProgramWrote()
    {
        string output = await new ProgramRunner().RunAsync("dotnet", "--version");

        Assert.Matches(@"^\d+\.\d+", output);
    }

    [Fact]
    public async Task AFailureShowsTheCommandAndItsOutput()
    {
        ProgramFailedException error = await Assert.ThrowsAsync<ProgramFailedException>(
            () => new ProgramRunner().RunAsync("dotnet", "a-command-that-does-not-exist"));

        Assert.Contains("dotnet a-command-that-does-not-exist", error.Message);
        Assert.Contains("failed with code", error.Message);
    }

    [Fact]
    public async Task AProgramThatIsShownReturnsItsExitCode()
    {
        Assert.Equal(0, await new ProgramRunner().RunVisiblyAsync("dotnet", "--version"));
        Assert.NotEqual(0, await new ProgramRunner().RunVisiblyAsync("dotnet", "a-command-that-does-not-exist"));
    }

    [Fact]
    public async Task AMissingProgramIsNamed()
    {
        ProgramFailedException error = await Assert.ThrowsAsync<ProgramFailedException>(
            () => new ProgramRunner().RunAsync("a-program-that-does-not-exist"));

        Assert.Contains("a-program-that-does-not-exist", error.Message);
    }
}
