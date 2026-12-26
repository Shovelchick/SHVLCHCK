namespace Shvlchck.Cli.Tests;

/// <summary>Remembers all files of a folder, to show later that not one was added, changed or removed.</summary>
internal sealed class FolderPicture
{
    private readonly string folder;
    private readonly string[] files;

    public FolderPicture(string folder)
    {
        this.folder = folder;
        files = Describe(folder);
    }

    public void AssertNothingChanged()
    {
        Assert.Equal(files, Describe(folder));
    }

    /// <summary>The time shows also when a file was written again with the same contents.</summary>
    private static string[] Describe(string folder)
    {
        return
        [
            .. new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories)
                .Select(file => $"{Path.GetRelativePath(folder, file.FullName)}, {file.Length} bytes, {file.LastWriteTimeUtc:O}")
                .Order(StringComparer.Ordinal),
        ];
    }
}
