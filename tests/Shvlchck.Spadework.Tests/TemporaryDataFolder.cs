using Shvlchck.Core;

namespace Shvlchck.Spadework.Tests;

/// <summary>A copy of <see cref="TestData.Folder"/> in the temporary folder, for a test that changes a file.</summary>
internal sealed class TemporaryDataFolder : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("shvlchck-spadework-").FullName;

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

    public string GetPath(string fileName)
    {
        return Path.Combine(folder, fileName);
    }

    /// <summary>Replaces a text in a file. It must be there exactly once.</summary>
    public void Change(string fileName, string oldText, string newText)
    {
        string content = File.ReadAllText(GetPath(fileName));
        Assert.Equal(2, content.Split(oldText).Length);
        File.WriteAllText(GetPath(fileName), content.Replace(oldText, newText));
    }

    public void Dispose()
    {
        Data.Dispose();
        Directory.Delete(folder, recursive: true);
    }
}
