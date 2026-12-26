using Xunit;

namespace Shvlchck.Tests.Shared;

/// <summary>Compares schemas with the ones that are saved in the repository, or in a game with a folder of its own.</summary>
internal static class SavedSchema
{
    /// <summary>Only a game with a folder of its own has this file, which says where the engine is.</summary>
    private const string OutsideGameMarker = "engine-folder.txt";

    /// <summary>
    /// Fails when a C# type changed and its schema was not saved again. The message has one command for each of them, so give it
    /// all schemas of a game at once.
    /// </summary>
    /// <param name="schemas">
    /// The result of <c>DataFormat.CreateSchema</c> for each kind of file, and where its schema is saved, as a path from the
    /// repository folder, or from the folder of the game.
    /// </param>
    public static void AssertAreCurrent(params (string CurrentSchema, string SavedPath)[] schemas)
    {
        if (FindMistake(FindRepository(), schemas) is string mistake)
        {
            Assert.Fail(mistake);
        }
    }

    /// <summary>Saves each schema that changed in <c>artifacts/schemas</c>.</summary>
    /// <returns>What is wrong and how to fix it, or null when every schema is current.</returns>
    internal static string? FindMistake(string rootFolder, IEnumerable<(string CurrentSchema, string SavedPath)> schemas)
    {
        List<string> commands = [];

        foreach ((string currentSchema, string savedPath) in schemas)
        {
            if (IsCurrent(currentSchema, Path.Combine(rootFolder, savedPath)))
            {
                continue;
            }

            // The whole path, because several games have files with the same name.
            string newPath = $"artifacts/schemas/{savedPath}";
            string fullNewPath = Path.Combine(rootFolder, newPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullNewPath)!);
            File.WriteAllText(fullNewPath, currentSchema);
            commands.Add($"cp {newPath} {savedPath}");
        }

        string place = File.Exists(Path.Combine(rootFolder, OutsideGameMarker)) ? "the folder of the game" : "the repository folder";
        return commands.Count == 0
            ? null
            : $"These schemas do not match their C# types. If the changes are right, run this from {place}:\n"
                + string.Join('\n', commands);
    }

    /// <summary>Finds the folder that the paths of saved files start from: the repository, or a game with a folder of its own.</summary>
    public static string FindRepository()
    {
        DirectoryInfo? folder = new(AppContext.BaseDirectory);

        while (folder is not null && !IsRoot(folder.FullName))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new InvalidOperationException("The tests are not inside the repository or a game.");
    }

    private static bool IsRoot(string folder)
    {
        return File.Exists(Path.Combine(folder, "Shvlchck.slnx")) || File.Exists(Path.Combine(folder, OutsideGameMarker));
    }

    /// <summary>Git changes line endings on Windows, so they do not count.</summary>
    private static bool IsCurrent(string currentSchema, string fullSavedPath)
    {
        return File.Exists(fullSavedPath) && File.ReadAllText(fullSavedPath).ReplaceLineEndings("\n") == currentSchema;
    }
}
