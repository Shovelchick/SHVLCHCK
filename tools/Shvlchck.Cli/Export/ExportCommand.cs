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

    /// <summary>Exports a program. What is made on the way goes to the artifacts folder of the engine, or of a game outside it.</summary>
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    public async Task<int> RunAsync(string programPath)
    {
        try
        {
            string exportedPath = await ExportAsync(programPath);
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

    private async Task<string> ExportAsync(string programPath)
    {
        ExportPlatform platform = findPlatform();
        string projectPath = ExportedProgram.FindProject(programPath);
        Workplace workplace = Workplace.FindFrom(Path.GetDirectoryName(projectPath)!);

        // This stops at once when the data has a problem, before anything slow happens.
        string packPath = GamePacker.Pack(workplace.WorkFolder, GameDataFolder.Find(projectPath));
        GameDetails game = GameDetails.Read(packPath);
        ExportedProgram program = await ExportedProgram.ReadAsync(programs, projectPath, platform);
        string sdl3Folder = await sdl3Builder.BuildAsync(workplace, Sdl3Source.Pinned, platform);

        if (game.Icon is null)
        {
            output.WriteLine("The game has no icon of its own. Name one with 'icon' in its game.json.");
        }

        string executablePath = await CompileAsync(workplace, program, game, packPath, sdl3Folder, platform);
        string exportFolder = GetProgramFolder(workplace.WorkFolder, "export", program, platform);
        OutputFolder.Recreate(exportFolder);
        string exportedPath = await CreateProgramAsync(executablePath, game, exportFolder, platform);

        return GameRelease.FindFolder(projectPath) is string releaseFolder
            ? await new GameRelease(programs).MoveToZipAsync(exportedPath, releaseFolder, program.Name, platform)
            : exportedPath;
    }

    /// <summary>Makes the one file or bundle that players start, and returns its path.</summary>
    private async Task<string> CreateProgramAsync(
        string executablePath, GameDetails game, string exportFolder, ExportPlatform platform)
    {
        if (platform == ExportPlatform.MacOS)
        {
            return await new MacAppBundle(programs).CreateAsync(executablePath, game, exportFolder);
        }

        string exportedPath = Path.Combine(exportFolder, game.FileName + platform.ProgramExtension);
        File.Copy(executablePath, exportedPath);
        return exportedPath;
    }

    private static string GetProgramFolder(
        string workFolder, string purpose, ExportedProgram program, ExportPlatform platform)
    {
        return Path.Combine(workFolder, "artifacts", purpose, platform.RuntimeIdentifier, program.Name);
    }

    /// <summary>Compiles to native code, and returns the path of the one file that players need.</summary>
    private async Task<string> CompileAsync(
        Workplace workplace, ExportedProgram program, GameDetails game, string packPath, string sdl3Folder, ExportPlatform platform)
    {
        string publishFolder = GetProgramFolder(workplace.WorkFolder, "publish", program, platform);
        OutputFolder.Recreate(publishFolder);
        output.WriteLine($"Compiling {game.Title} {game.Version} for {platform.RuntimeIdentifier}");

        string licensesPath = Path.ChangeExtension(packPath, ".licenses.txt");
        File.WriteAllText(licensesPath, LicenseText.Create(game.Title, workplace.EngineFolder, sdl3Folder, program.DotNetFolder));

        await programs.RunAsync(
            "dotnet",
            "publish",
            program.ProjectPath,
            "--configuration", "Release",
            "--runtime", platform.RuntimeIdentifier,
            "--output", publishFolder,
            "-p:ShvlchckExport=true",
            BuildProperty.Set("ShvlchckDataPack", packPath),
            BuildProperty.Set("ShvlchckSdl3Folder", sdl3Folder),
            BuildProperty.Set("ShvlchckLicenses", licensesPath),
            BuildProperty.Set("ShvlchckGameTitle", game.Title),
            BuildProperty.Set("ShvlchckGamePublisher", game.Publisher),
            BuildProperty.Set("ShvlchckGameVersion", game.Version),
            BuildProperty.Set("ShvlchckGameIcon", platform == ExportPlatform.Windows ? SaveWindowsIcon(game, packPath) : ""),
            $"-p:AppleMinOSVersion={ExportPlatform.OldestMacOSVersion}");

        string executablePath = Path.Combine(publishFolder, program.Name + platform.ProgramExtension);
        CheckProgramIsOneFile(publishFolder, executablePath);
        return executablePath;
    }

    /// <summary>Returns the path of the icon, or an empty text when the game has none.</summary>
    private static string SaveWindowsIcon(GameDetails game, string packPath)
    {
        if (game.Icon is null)
        {
            return "";
        }

        string iconPath = Path.ChangeExtension(packPath, ".ico");
        File.WriteAllBytes(iconPath, GameIcon.ToWindowsIcon(game.Icon));
        return iconPath;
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
