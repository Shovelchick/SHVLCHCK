using Xunit;

namespace Shvlchck.Tests.Shared;

/// <summary>Compares a schema with the one that is saved in the repository.</summary>
internal static class SavedSchema
{
    /// <summary>Fails when the C# type changed and its schema was not saved again. The message says how to do it.</summary>
    /// <param name="currentSchema">The result of <c>DataFormat.CreateSchema</c>.</param>
    /// <param name="savedPath">Where the schema is saved, as a path from the repository folder.</param>
    public static void AssertIsCurrent(string currentSchema, string savedPath)
    {
        string repositoryFolder = FindRepository();
        string fullSavedPath = Path.Combine(repositoryFolder, savedPath);

        // Git changes line endings on Windows, so they do not count.
        if (File.Exists(fullSavedPath) && File.ReadAllText(fullSavedPath).ReplaceLineEndings("\n") == currentSchema)
        {
            return;
        }

        string newPath = $"artifacts/schemas/{Path.GetFileName(savedPath)}";
        Directory.CreateDirectory(Path.Combine(repositoryFolder, "artifacts", "schemas"));
        File.WriteAllText(Path.Combine(repositoryFolder, newPath), currentSchema);
        Assert.Fail(
            $"{savedPath} does not match its C# type. The new schema is in {newPath}. If the change is right, run this from the "
                + $"repository folder: cp {newPath} {savedPath}");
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
}
