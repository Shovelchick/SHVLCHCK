using Shvlchck.Cli.Export;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Run;

/// <summary>Builds a game and plays it without a window. The game does the playing itself, in GameRunner of the engine.</summary>
internal sealed class RunCommand(IProgramRunner programs, TextWriter output, TextWriter errors)
{
    private const string OutputOption = "--output";

    /// <summary>GameArguments in the engine knows this option, and all the others that are passed on.</summary>
    private const string HeadlessOption = "--headless";

    /// <param name="startingFolder">Any folder inside the engine's repository.</param>
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    /// <param name="options">How to play it. The game checks them.</param>
    public async Task<int> RunAsync(string startingFolder, string programPath, IReadOnlyList<string> options)
    {
        try
        {
            string projectPath = ExportedProgram.FindProject(programPath);

            if (!await BuildAsync(projectPath))
            {
                return ExitCode.GameDoesNotBuild;
            }

            IReadOnlyList<string> allOptions = options.Contains(OutputOption)
                ? options
                : [.. options, OutputOption, PrepareResultsFolder(startingFolder, projectPath)];
            return Explain(await programs.RunVisiblyAsync(
                "dotnet", ["run", "--no-build", "--project", projectPath, "--", HeadlessOption, .. allOptions]));
        }
        catch (Exception exception) when (exception
            is ExportException or SetupException or ProgramFailedException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"Run failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    private async Task<bool> BuildAsync(string projectPath)
    {
        output.WriteLine($"Building {Path.GetFileNameWithoutExtension(projectPath)}");

        try
        {
            await programs.RunAsync("dotnet", "build", projectPath, "--nologo", "--verbosity", "quiet");
            return true;
        }
        catch (ProgramFailedException exception)
        {
            errors.WriteLine($"The game does not build. {exception.Message}");
            return false;
        }
    }

    /// <summary>Makes a new folder, so that the screenshots of an earlier run are not mixed in.</summary>
    private static string PrepareResultsFolder(string startingFolder, string projectPath)
    {
        string folder = Path.Combine(
            RepositoryFolder.FindFrom(startingFolder), "artifacts", "runs", Path.GetFileNameWithoutExtension(projectPath));
        OutputFolder.Recreate(folder);
        return folder;
    }

    /// <summary>Explains the end of a game that could not do it itself.</summary>
    private int Explain(int exitCode)
    {
        if (exitCode is >= ExitCode.Success and <= ExitCode.GameCrashed)
        {
            return exitCode;
        }

        errors.WriteLine(
            $"The game stopped suddenly with code {exitCode}. The usual reason is a method or property that calls itself forever.");
        return ExitCode.GameCrashed;
    }
}
