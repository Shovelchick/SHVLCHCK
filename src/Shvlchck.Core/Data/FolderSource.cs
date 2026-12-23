namespace Shvlchck.Core.Data;

/// <summary>Reads data straight from a folder, which is how a game runs while it is being made.</summary>
internal sealed class FolderSource : IDataSource
{
    private static readonly EnumerationOptions EveryFile = new()
    {
        RecurseSubdirectories = true,
        // The default skips hidden files without saying so.
        AttributesToSkip = FileAttributes.None,
    };

    private readonly string folder;

    public FolderSource(string folder)
    {
        this.folder = Path.GetFullPath(folder);

        if (!Directory.Exists(this.folder))
        {
            throw new ShvlchckException(
                DataErrorCodes.DataNotFound,
                $"There is no data folder '{this.folder}'. Every game needs one, with a {GameFile.FileName} in it. If the "
                    + "folder was moved, build the game again.");
        }

        FileNames =
        [
            .. Directory.EnumerateFiles(this.folder, "*", EveryFile)
                .Select(path => Path.GetRelativePath(this.folder, path).Replace(Path.DirectorySeparatorChar, '/'))
                .Where(name => !DataNames.IsSystemFile(name))
                .Order(StringComparer.Ordinal),
        ];
    }

    public IReadOnlyCollection<string> FileNames { get; }

    public byte[] Read(string name)
    {
        return File.ReadAllBytes(GetPath(name));
    }

    public string Describe(string name)
    {
        return GetPath(name);
    }

    public void Dispose()
    {
        // Files are open only while they are being read.
    }

    private string GetPath(string name)
    {
        return Path.Combine(folder, name.Replace('/', Path.DirectorySeparatorChar));
    }
}
