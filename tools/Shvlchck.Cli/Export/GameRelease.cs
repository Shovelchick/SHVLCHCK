using System.IO.Compression;
using Shvlchck.Cli.External;

namespace Shvlchck.Cli.Export;

/// <summary>Puts an exported game where visitors of the repository can download it, next to the game's source.</summary>
internal sealed class GameRelease(IProgramRunner programs)
{
    private const string FolderName = "release";

    /// <summary>Returns the release folder of a game, or null for a program without a src folder, which stays in artifacts/export.</summary>
    /// <param name="projectPath">The full path of the project.</param>
    public static string? FindFolder(string projectPath)
    {
        DirectoryInfo projectFolder = new(Path.GetDirectoryName(projectPath)!);
        return projectFolder.Name == ExportedProgram.SourceFolderName
            ? Path.Combine(projectFolder.Parent!.FullName, FolderName)
            : null;
    }

    /// <summary>Moves the exported game into a zip in the release folder. The zip of an earlier export is replaced.</summary>
    /// <param name="exportedPath">The .exe or .app.</param>
    /// <param name="releaseFolder">The result of <see cref="FindFolder"/>.</param>
    /// <param name="name">What to call the zip.</param>
    /// <param name="platform">The system that the game was exported for.</param>
    /// <returns>The path of the zip.</returns>
    public async Task<string> MoveToZipAsync(string exportedPath, string releaseFolder, string name, ExportPlatform platform)
    {
        string exportFolder = Path.GetDirectoryName(exportedPath)!;
        string zipName = $"{name}{platform.ZipNameEnding}.zip";
        string unfinishedPath = Path.Combine(exportFolder, zipName);
        string zipPath = Path.Combine(releaseFolder, zipName);

        if (platform == ExportPlatform.MacOS)
        {
            // Other ways to make a zip can lose the information that the program inside may be run.
            await programs.RunAsync("ditto", "-c", "-k", "--keepParent", exportedPath, unfinishedPath);
        }
        else
        {
            using ZipArchive zip = ZipFile.Open(unfinishedPath, ZipArchiveMode.Create);
            zip.CreateEntryFromFile(exportedPath, Path.GetFileName(exportedPath), CompressionLevel.SmallestSize);
        }

        // The old zip is replaced only now, so it stays when something goes wrong before.
        Directory.CreateDirectory(releaseFolder);
        File.Move(unfinishedPath, zipPath, overwrite: true);
        Directory.Delete(exportFolder, recursive: true);
        return zipPath;
    }
}
