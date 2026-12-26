using Shvlchck.Core;

namespace Shvlchck.DeepSett.Tests;

/// <summary>A copy of the game's data in the temporary folder, for a test that changes a file.</summary>
internal sealed class TemporaryDataFolder : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("shvlchck-deepsett-").FullName;

    public TemporaryDataFolder()
    {
        foreach (string file in Directory.EnumerateFiles(TestData.Folder, "*", SearchOption.AllDirectories))
        {
            string copy = Path.Combine(folder, Path.GetRelativePath(TestData.Folder, file));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file, copy);
        }

        Data = GameData.OpenFolder(folder);
    }

    public GameData Data { get; }

    /// <summary>Replaces a text in a file. It must be there exactly once.</summary>
    public void Change(string fileName, string oldText, string newText)
    {
        string path = Path.Combine(folder, fileName);
        string content = File.ReadAllText(path);
        Assert.Equal(2, content.Split(oldText).Length);
        File.WriteAllText(path, content.Replace(oldText, newText));
    }

    /// <summary>Replaces the map of the area with a drawing that uses the same legend.</summary>
    public void DrawArea(params string[] rows)
    {
        string path = Path.Combine(folder, "areas", "test-area.json");
        string content = File.ReadAllText(path);
        string start = content[..(content.IndexOf("\"rows\": [", StringComparison.Ordinal) + "\"rows\": [".Length)];
        File.WriteAllText(path, $"{start}\n{string.Join(",\n", rows.Select(row => $"\"{row}\""))}\n] }} }}");
    }

    public void Dispose()
    {
        Data.Dispose();
        Directory.Delete(folder, recursive: true);
    }
}
