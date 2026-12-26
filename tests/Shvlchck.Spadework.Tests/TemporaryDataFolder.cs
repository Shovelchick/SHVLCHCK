using System.Text.Json.Nodes;
using Shvlchck.Core;

namespace Shvlchck.Spadework.Tests;

/// <summary>A copy of <see cref="TestData.Folder"/> in the temporary folder, for a test that changes a file.</summary>
internal sealed class TemporaryDataFolder : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("shvlchck-spadework-").FullName;

    /// <param name="replacements">A folder with files that replace some of the copies, or null for none.</param>
    public TemporaryDataFolder(string? replacements = null)
    {
        CopyFrom(TestData.Folder);

        if (replacements is not null)
        {
            CopyFrom(replacements);
        }

        Data = GameData.OpenFolder(folder);
    }

    public GameData Data { get; private set; }

    public string GetPath(string fileName)
    {
        return Path.Combine(folder, fileName);
    }

    /// <summary>Adds a file. <see cref="Data"/> is opened again, because it only knows the files that were there.</summary>
    public void Add(string fileName, string content)
    {
        File.WriteAllText(GetPath(fileName), content);
        Data.Dispose();
        Data = GameData.OpenFolder(folder);
    }

    /// <summary>Replaces a text in a file. It must be there exactly once.</summary>
    public void Change(string fileName, string oldText, string newText)
    {
        string content = File.ReadAllText(GetPath(fileName));
        Assert.Equal(2, content.Split(oldText).Length);
        File.WriteAllText(GetPath(fileName), content.Replace(oldText, newText));
    }

    /// <summary>Changes values in a file that are too long to be replaced as a text.</summary>
    public void ChangeJson(string fileName, Action<JsonNode> change)
    {
        JsonNode content = JsonNode.Parse(File.ReadAllText(GetPath(fileName)))!;
        change(content);
        File.WriteAllText(GetPath(fileName), content.ToJsonString());
    }

    public void Dispose()
    {
        Data.Dispose();
        Directory.Delete(folder, recursive: true);
    }

    private void CopyFrom(string source)
    {
        foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string copy = Path.Combine(folder, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file, copy, overwrite: true);
        }
    }
}
