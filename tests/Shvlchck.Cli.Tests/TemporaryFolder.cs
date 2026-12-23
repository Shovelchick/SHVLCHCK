namespace Shvlchck.Cli.Tests;

/// <summary>A new, empty folder that is deleted after the test.</summary>
internal sealed class TemporaryFolder : IDisposable
{
    public string FullPath { get; } = Directory.CreateTempSubdirectory("shvlchck-tests-").FullName;

    public string PathTo(params string[] parts)
    {
        return Path.Combine([FullPath, .. parts]);
    }

    public void Dispose()
    {
        Directory.Delete(FullPath, recursive: true);
    }
}
