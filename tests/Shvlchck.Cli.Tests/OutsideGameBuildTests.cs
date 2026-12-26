using System.Diagnostics;
using Shvlchck.Cli.New;
using Shvlchck.Cli.Setup;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

/// <summary>
/// Makes a game in a folder of its own, and does with it what its AGENTS.md says, with the real compiler. None of that may add,
/// change or remove a file in the engine's folder.
/// </summary>
/// <remarks>The engine is a copy, because the builds and tests that run next to this one write into the real folder.</remarks>
public sealed class OutsideGameBuildTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly TemporaryFolder engine = new();

    /// <summary>A space and an apostrophe are in the names of many real folders, and are easy to get wrong.</summary>
    private string GameFolder => folder.PathTo("csb's games", "Star Catch");

    public OutsideGameBuildTests()
    {
        RepositoryCopy.Add(
            engine,
            "Shvlchck.slnx",
            ".editorconfig",
            "Directory.Build.props",
            "Directory.Packages.props",
            "LICENSE",
            "global.json",
            "build",
            "schemas",
            "src",
            "games/Starter",
            "tests/Directory.Build.props",
            "tests/Shared",
            "tests/Shvlchck.Starter.Tests",
            "tools/Shvlchck.Cli",
            "artifacts/native/sdl3");
        Assert.Equal(
            ExitCode.Success, new NewCommand(TextWriter.Null, TextWriter.Null).Run(engine.FullPath, "StarCatch", GameFolder));
    }

    public void Dispose()
    {
        folder.Dispose();
        engine.Dispose();
    }

    [Fact]
    public async Task AGameIsBuiltTestedCheckedAndPlayedWithoutChangingTheEngine()
    {
        FolderPicture engineBefore = new(engine.FullPath);

        await AssertWorksAsync("Passed!", "test");
        await AssertWorksAsync("No problems found", "run", "--project", "engine", "--", "check", ".");
        await AssertWorksAsync("Ran 5 steps", "run", "--project", "engine", "--", "run", ".", "--steps", "5", "--screenshots", "end");
        await AssertWorksAsync("Files that changed: 0", "run", "--project", "engine", "--", "sounds", ".");

        Assert.True(File.Exists(Path.Combine(GameFolder, "artifacts", "runs", "StarCatch", "step-5.png")));
        engineBefore.AssertNothingChanged();
    }

    [Fact]
    public async Task AMissingEngineIsExplainedWithTheFileToChange()
    {
        string engineFolderFile = Path.Combine(GameFolder, Workplace.EngineFolderFileName);
        File.WriteAllText(engineFolderFile, folder.PathTo("not here"));

        (int exitCode, string output) = await RunDotNetAsync("build");

        Assert.NotEqual(0, exitCode);
        Assert.Contains("SHV1006", output);
        Assert.Contains("not here", output);
        Assert.Contains(Workplace.EngineFolderFileName, output);
        Assert.DoesNotContain("error CS", output);
    }

    [Fact]
    public async Task AProjectOfTheEngineIsRefusedBecauseBuildingItWouldChangeTheEngine()
    {
        FolderPicture engineBefore = new(engine.FullPath);
        string projectPath = Path.Combine(GameFolder, "src", "StarCatch.csproj");
        string physicsProject = engine.PathTo("src", "Shvlchck.Physics", "Shvlchck.Physics.csproj");
        File.WriteAllText(projectPath, File.ReadAllText(projectPath).Replace(
            "</Project>", $"<ItemGroup><ProjectReference Include=\"{physicsProject}\" /></ItemGroup></Project>"));

        (int exitCode, string output) = await RunDotNetAsync("build");

        Assert.NotEqual(0, exitCode);
        Assert.Contains("SHV1007", output);
        Assert.Contains("Shvlchck.Physics", output);
        engineBefore.AssertNothingChanged();
    }

    private async Task AssertWorksAsync(string expectedOutput, params string[] arguments)
    {
        (int exitCode, string output) = await RunDotNetAsync(arguments);

        Assert.True(exitCode == 0, $"dotnet {string.Join(' ', arguments)} ended with {exitCode}:\n{output}");
        Assert.Contains(expectedOutput, output);
    }

    private async Task<(int ExitCode, string Output)> RunDotNetAsync(params string[] arguments)
    {
        ProcessStartInfo startInfo = new("dotnet", arguments)
        {
            WorkingDirectory = GameFolder,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        // Without these, helpers of the compiler stay behind and keep files open, so that the folders cannot be deleted.
        startInfo.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        startInfo.Environment["UseSharedCompilation"] = "false";
        using Process process = Process.Start(startInfo)!;
        Task<string> errorOutput = process.StandardError.ReadToEndAsync();
        string output = await process.StandardOutput.ReadToEndAsync() + await errorOutput;
        await process.WaitForExitAsync();
        return (process.ExitCode, output);
    }
}
