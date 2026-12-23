using Shvlchck.Cli.Export;
using Shvlchck.Cli.Setup;
using Shvlchck.Core;

namespace Shvlchck.Cli.Data;

/// <summary>Checks a game's data and makes a pack of it.</summary>
internal sealed class PackCommand(TextWriter output, TextWriter errors)
{
    /// <param name="startingFolder">Any folder inside the engine's repository.</param>
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    public int Run(string startingFolder, string programPath)
    {
        try
        {
            string repositoryFolder = RepositoryFolder.FindFrom(startingFolder);
            string packPath = GamePacker.Pack(repositoryFolder, GameDataFolder.Find(programPath));
            output.WriteLine($"Packed {packPath} ({new FileInfo(packPath).Length / 1000.0:0.0} KB)");
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception is DataProblemsException or ExportException or SetupException
            or ShvlchckException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"Pack failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }
}
