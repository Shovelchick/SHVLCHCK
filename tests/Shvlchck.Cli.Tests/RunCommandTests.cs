using Shvlchck.Cli.External;
using Shvlchck.Cli.Run;

namespace Shvlchck.Cli.Tests;

/// <summary>Pretends to build and start a game. HeadlessRunTests of the engine play a real one.</summary>
public sealed class RunCommandTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();
    private readonly PretendGame game;

    public RunCommandTests()
    {
        game = new PretendGame(folder);
    }

    private string ResultsFolder => folder.PathTo("artifacts", "runs", "Star");

    private string ProjectPath => Path.Combine(game.ProgramFolder, "Star.csproj");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public async Task TheGameIsBuiltAndThenGetsTheOptions()
    {
        FakePrograms programs = new((_, _) => "");

        Assert.Equal(ExitCode.Success, await RunAsync(programs, "--steps", "5", "--seed", "2"));

        Assert.Equal(
            [
                $"dotnet build {ProjectPath} --nologo --verbosity quiet",
                $"dotnet run --no-build --project {ProjectPath} -- --headless --steps 5 --seed 2 --output {ResultsFolder}",
            ],
            programs.Commands);
    }

    [Fact]
    public async Task ResultsOfAnEarlierRunAreRemovedFromTheUsualFolder()
    {
        Directory.CreateDirectory(ResultsFolder);
        File.WriteAllText(Path.Combine(ResultsFolder, "step-7.png"), "");

        await RunAsync(new FakePrograms((_, _) => ""), "--steps", "5");

        Assert.Empty(Directory.GetFiles(ResultsFolder));
    }

    [Fact]
    public async Task AChosenFolderIsLeftToTheGame()
    {
        string chosenFolder = folder.PathTo("mine");
        Directory.CreateDirectory(chosenFolder);
        File.WriteAllText(Path.Combine(chosenFolder, "notes.txt"), "");
        FakePrograms programs = new((_, _) => "");

        await RunAsync(programs, "--steps", "5", "--output", chosenFolder);

        Assert.EndsWith($"--headless --steps 5 --output {chosenFolder}", programs.Commands[^1]);
        Assert.Single(Directory.GetFiles(chosenFolder));
        Assert.False(Directory.Exists(ResultsFolder));
    }

    [Fact]
    public async Task AGameThatDoesNotBuildShowsTheErrorsOfTheCompiler()
    {
        FakePrograms programs = new((_, _) => throw new ProgramFailedException("StarGame.cs(3,1): error CS1002: ; expected"));

        Assert.Equal(ExitCode.GameDoesNotBuild, await RunAsync(programs, "--steps", "5"));

        Assert.Contains("The game does not build. StarGame.cs(3,1): error CS1002", errors.ToString());
        Assert.Single(programs.Commands);
    }

    [Theory]
    [InlineData(1, ExitCode.Failed)]
    [InlineData(2, ExitCode.WrongUsage)]
    [InlineData(3, ExitCode.GameCrashed)]
    public async Task TheExitCodeOfTheGameIsPassedOn(int gameExitCode, int expected)
    {
        Assert.Equal(expected, await RunAsync(new FakePrograms((_, _) => "") { ExitCode = gameExitCode }, "--steps", "5"));
        Assert.Empty(errors.ToString());
    }

    [Fact]
    public async Task ASuddenEndIsExplained()
    {
        // Windows gives this number when a method calls itself until the memory for that is full.
        FakePrograms programs = new((_, _) => "") { ExitCode = -1073741571 };

        Assert.Equal(ExitCode.GameCrashed, await RunAsync(programs, "--steps", "5"));
        Assert.Contains("stopped suddenly with code -1073741571", errors.ToString());
    }

    [Fact]
    public async Task AFolderWithoutAProjectIsExplained()
    {
        int exitCode = await new RunCommand(new FakePrograms((_, _) => ""), output, errors)
            .RunAsync(folder.FullPath, folder.PathTo("programs"), ["--steps", "5"]);

        Assert.Equal(ExitCode.Failed, exitCode);
        Assert.Contains("Run failed.", errors.ToString());
    }

    private Task<int> RunAsync(FakePrograms programs, params string[] options)
    {
        return new RunCommand(programs, output, errors).RunAsync(folder.FullPath, game.ProgramFolder, options);
    }
}
