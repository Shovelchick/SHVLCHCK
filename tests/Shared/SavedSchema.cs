using Xunit;

namespace Shvlchck.Tests.Shared;

/// <summary>Compares schemas with the ones that are saved in the repository.</summary>
internal static class SavedSchema
{
    /// <summary>
    /// Fails when a C# type changed and its schema was not saved again. The message has one command for each of them, so give it
    /// all schemas of a game at once.
    /// </summary>
    /// <param name="schemas">
    /// The result of <c>DataFormat.CreateSchema</c> for each kind of file, and where its schema is saved, as a path from the
    /// repository folder.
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
    internal static string? FindMistake(string repositoryFolder, IEnumerable<(string CurrentSchema, string SavedPath)> schemas)
    {
        List<string> commands = [];

        foreach ((string currentSchema, string savedPath) in schemas)
        {
            if (IsCurrent(currentSchema, Path.Combine(repositoryFolder, savedPath)))
            {
                continue;
            }

            // The whole path, because several games have files with the same name.
            string newPath = $"artifacts/schemas/{savedPath}";
            string fullNewPath = Path.Combine(repositoryFolder, newPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullNewPath)!);
            File.WriteAllText(fullNewPath, currentSchema);
            commands.Add($"cp {newPath} {savedPath}");
        }

        return commands.Count == 0
            ? null
            : "These schemas do not match their C# types. If the changes are right, run this from the repository folder:\n"
                + string.Join('\n', commands);
    }

    public static string FindRepository()
    {
        DirectoryInfo? folder = new(AppContext.BaseDirectory);

        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Shvlchck.slnx")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new InvalidOperationException("The tests are not inside the repository.");
    }

    /// <summary>Git changes line endings on Windows, so they do not count.</summary>
    private static bool IsCurrent(string currentSchema, string fullSavedPath)
    {
        return File.Exists(fullSavedPath) && File.ReadAllText(fullSavedPath).ReplaceLineEndings("\n") == currentSchema;
    }
}
