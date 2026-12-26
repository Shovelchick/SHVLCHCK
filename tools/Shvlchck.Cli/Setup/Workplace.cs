namespace Shvlchck.Cli.Setup;

/// <summary>Where the engine is, and where commands may save what they make.</summary>
/// <remarks>
/// A game can be in the engine's repository, or in a folder of its own anywhere on the computer. For a game in a folder of its
/// own, nothing is ever written into the engine's folder, because other games and other people may use it too.
/// </remarks>
/// <param name="EngineFolder">The engine's repository.</param>
/// <param name="OutsideGameFolder">The folder of a game that is not in the repository, or null when the work is in it.</param>
internal sealed record Workplace(string EngineFolder, string? OutsideGameFolder)
{
    /// <summary>The file in the folder of such a game that holds the path of the engine's folder, and nothing else.</summary>
    /// <remarks>The game's Directory.Build.props and tests/Shared/SavedSchema.cs use the same name.</remarks>
    public const string EngineFolderFileName = "engine-folder.txt";

    private const string SolutionFileName = "Shvlchck.slnx";

    /// <summary>The folder whose <c>artifacts</c> folder gets everything that commands make.</summary>
    public string WorkFolder => OutsideGameFolder ?? EngineFolder;

    /// <summary>Looks in the starting folder and then in each folder above it.</summary>
    /// <param name="startingFolder">Any folder inside the engine's repository, or inside a game that has a folder of its own.</param>
    /// <exception cref="SetupException">There is no engine. The message says what to do.</exception>
    public static Workplace FindFrom(string startingFolder)
    {
        for (DirectoryInfo? folder = new(startingFolder); folder is not null; folder = folder.Parent)
        {
            if (IsEngine(folder.FullName))
            {
                return new Workplace(folder.FullName, OutsideGameFolder: null);
            }

            string engineFolderFile = Path.Combine(folder.FullName, EngineFolderFileName);

            if (File.Exists(engineFolderFile))
            {
                return new Workplace(ReadEngineFolder(engineFolderFile, folder.FullName), folder.FullName);
            }
        }

        throw new SetupException(
            $"Could not find {SolutionFileName} or {EngineFolderFileName} in '{startingFolder}' or any folder above it. A game must "
                + "be in the engine's repository, or in a folder that the new command made.");
    }

    private static bool IsEngine(string folder)
    {
        return File.Exists(Path.Combine(folder, SolutionFileName));
    }

    /// <summary>A path that is not a whole one starts at the game's folder.</summary>
    private static string ReadEngineFolder(string engineFolderFile, string gameFolder)
    {
        string writtenPath = File.ReadAllText(engineFolderFile).Trim();
        string engineFolder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(writtenPath, gameFolder));

        return writtenPath.Length > 0 && IsEngine(engineFolder)
            ? engineFolder
            : throw new SetupException(
                $"The engine is not in the folder '{writtenPath}'. Write the path of the engine's folder, the one with "
                    + $"{SolutionFileName}, in the file '{engineFolderFile}'.");
    }
}
