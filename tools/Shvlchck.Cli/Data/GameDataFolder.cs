using Shvlchck.Cli.Export;

namespace Shvlchck.Cli.Data;

/// <summary>Finds the data folder of a program made with the engine.</summary>
internal static class GameDataFolder
{
    /// <summary>build/Shvlchck.Game.targets uses the same name.</summary>
    private const string FolderName = "data";

    /// <summary>Returns a short path when the folder is inside the current one, because it is easier to read.</summary>
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    public static string Find(string programPath)
    {
        string projectFolder = Path.GetDirectoryName(ExportedProgram.FindProject(programPath))!;
        string fullPath = Path.Combine(projectFolder, FolderName);
        string shortPath = Path.GetRelativePath(Environment.CurrentDirectory, fullPath);
        return (shortPath.StartsWith("..", StringComparison.Ordinal) ? fullPath : shortPath).Replace('\\', '/');
    }
}
