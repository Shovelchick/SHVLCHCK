namespace Shvlchck.MarbleRun.Tests;

/// <summary>A copy of <see cref="TestData.Folder"/> in the temporary folder, for a test that changes a file.</summary>
internal sealed class TemporaryDataFolder : IDisposable
{
    public TemporaryDataFolder()
    {
        Path = Directory.CreateTempSubdirectory("shvlchck-marblerun-").FullName;

        foreach (string file in Directory.EnumerateFiles(TestData.Folder, "*", SearchOption.AllDirectories))
        {
            string copy = System.IO.Path.Combine(Path, System.IO.Path.GetRelativePath(TestData.Folder, file));
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(copy)!);
            File.Copy(file, copy);
        }
    }

    public string Path { get; }

    public void Write(string fileName, string text)
    {
        File.WriteAllText(System.IO.Path.Combine(Path, fileName), text);
    }

    public string Read(string fileName)
    {
        return File.ReadAllText(System.IO.Path.Combine(Path, fileName));
    }

    public void Dispose()
    {
        Directory.Delete(Path, recursive: true);
    }
}
