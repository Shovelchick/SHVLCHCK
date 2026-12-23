using Shvlchck.Cli.Data;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;
using Shvlchck.Core;

namespace Shvlchck.Cli.Export;

/// <summary>Turns a program made with the engine into a file that runs on its own, for the system this runs on.</summary>
internal sealed class ExportCommand(
    Sdl3StaticBuilder sdl3Builder,
    IProgramRunner programs,
    Func<ExportPlatform> findPlatform,
    TextWriter output,
    TextWriter errors)
{
    private const string DebugSymbolsFolderExtension = ".dSYM";

    /// <summary>What a build leaves next to the program for programmers. Players do not need it.</summary>
    private static readonly string[] DeveloperFileExtensions = [".pdb", ".xml"];

    /// <summary>Exports a program with the repository that contains the starting folder.</summary>
    /// <param name="startingFolder">Any folder inside the engine's repository.</param>
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    public async Task<int> RunAsync(string startingFolder, string programPath)
    {
        try
        {
            string exportedPath = await ExportAsync(RepositoryFolder.FindFrom(startingFolder), programPath);
            output.WriteLine($"Exported {exportedPath} ({MeasureMegabytes(exportedPath):0.0} MB)");
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception
            is ExportException or SetupException or ProgramFailedException or DataProblemsException or ShvlchckException
                or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"Export failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    private async Task<string> ExportAsync(string repositoryFolder, string programPath)
    {
        ExportPlatform platform = findPlatform();
        string projectPath = ExportedProgram.FindProject(programPath);
        ExportedProgram program = await ExportedProgram.ReadAsync(programs, projectPath, platform);

        // This stops at once when the data has a problem, before anything slow happens.
        string packPath = GamePacker.Pack(repositoryFolder, GameDataFolder.Find(projectPath));
        await sdl3Builder.BuildAsync(repositoryFolder, Sdl3Source.Pinned, platform);

        string executablePath = await CompileAsync(repositoryFolder, program, packPath, platform);
        string exportFolder = GetProgramFolder(repositoryFolder, "export", program, platform);
        OutputFolder.Recreate(exportFolder);

        if (platform == ExportPlatform.MacOS)
        {
            return await new MacAppBundle(programs).CreateAsync(executablePath, program, exportFolder);
        }

        string exportedPath = Path.Combine(exportFolder, Path.GetFileName(executablePath));
        File.Copy(executablePath, exportedPath);
        return exportedPath;
    }

    private static string GetProgramFolder(
        string repositoryFolder, string purpose, ExportedProgram program, ExportPlatform platform)
    {
        return Path.Combine(repositoryFolder, "artifacts", purpose, platform.RuntimeIdentifier, program.Name);
    }

    /// <summary>Compiles to native code, and returns the path of the one file that players need.</summary>
    private async Task<string> CompileAsync(
        string repositoryFolder, ExportedProgram program, string packPath, ExportPlatform platform)
    {
        string publishFolder = GetProgramFolder(repositoryFolder, "publish", program, platform);
        OutputFolder.Recreate(publishFolder);
        output.WriteLine($"Compiling {program.Name} {program.Version} for {platform.RuntimeIdentifier}");

        await programs.RunAsync(
            "dotnet",
            "publish",
            program.ProjectPath,
            "--configuration", "Release",
            "--runtime", platform.RuntimeIdentifier,
            "--output", publishFolder,
            "-p:ShvlchckExport=true",
            $"-p:ShvlchckDataPack={packPath}",
            $"-p:AppleMinOSVersion={ExportPlatform.OldestMacOSVersion}");

        string executablePath = Path.Combine(publishFolder, program.Name + platform.ProgramExtension);
        CheckProgramIsOneFile(publishFolder, executablePath);
        return executablePath;
    }

    /// <summary>Stops the export if the program would be missing a file on the player's computer.</summary>
    private static void CheckProgramIsOneFile(string publishFolder, string executablePath)
    {
        if (!File.Exists(executablePath))
        {
            throw new ExportException($"The build finished, but did not make '{executablePath}'.");
        }

        string[] otherFiles =
        [
            .. Directory.EnumerateFiles(publishFolder, "*", SearchOption.AllDirectories)
                .Where(path => path != executablePath && !IsDeveloperFile(path))
                .Select(path => Path.GetRelativePath(publishFolder, path)),
        ];

        if (otherFiles.Length > 0)
        {
            throw new ExportException(
                "The program should be one file, but the build also made files that it may need: "
                    + $"{string.Join(", ", otherFiles)}. Exporting does not support extra files yet.");
        }
    }

    private static bool IsDeveloperFile(string path)
    {
        return DeveloperFileExtensions.Contains(Path.GetExtension(path))
            || path.Contains(DebugSymbolsFolderExtension + Path.DirectorySeparatorChar);
    }

    private static double MeasureMegabytes(string exportedPath)
    {
        long bytes = File.Exists(exportedPath)
            ? new FileInfo(exportedPath).Length
            : new DirectoryInfo(exportedPath).EnumerateFiles("*", SearchOption.AllDirectories).Sum(file => file.Length);
        return bytes / 1_000_000.0;
    }
}
