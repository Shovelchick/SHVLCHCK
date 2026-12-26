using Shvlchck.Cli.Tests;

namespace Shvlchck.Core.Tests;

public sealed class DroppedFileTests : IDisposable
{
    private readonly TemporaryFolder folder = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void ItHasTheNameAndThePath()
    {
        string path = folder.PathTo("My songs", "Castle äöü.txt");

        DroppedFile file = new(path);

        Assert.Equal(path, file.Path);
        Assert.Equal("Castle äöü.txt", file.Name);
    }

    [Fact]
    public void ItIsReadAnewEachTime()
    {
        string path = folder.PathTo("castle.txt");
        DroppedFile file = new(path);

        File.WriteAllText(path, "one");
        Assert.Equal("one"u8, file.ReadBytes());

        File.WriteAllText(path, "three");
        Assert.Equal("three"u8, file.ReadBytes());
    }

    [Fact]
    public void AFileThatAnotherProgramStillHasOpenIsRead()
    {
        string path = folder.PathTo("castle.txt");
        using FileStream writer = new(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
        writer.Write("open"u8);
        writer.Flush();

        Assert.Equal("open"u8, new DroppedFile(path).ReadBytes());
    }

    [Fact]
    public void AFolderIsExplained()
    {
        AssertCannotBeRead(folder.FullPath, "It is a folder.");
    }

    [Fact]
    public void AMissingFileIsExplained()
    {
        AssertCannotBeRead(folder.PathTo("missing.txt"), "drag it onto the window again");
    }

    [Fact]
    public void AFileThatIsTooLargeIsNotRead()
    {
        string path = folder.PathTo("film.mp4");

        using (FileStream stream = File.Create(path))
        {
            stream.SetLength(DroppedFile.LargestSize + 1L);
        }

        AssertCannotBeRead(path, "It is larger than 64 MB.");
    }

    private static void AssertCannotBeRead(string path, string reason)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(new DroppedFile(path).ReadBytes);

        Assert.Equal("SHV4004", error.Code);
        Assert.Contains(path, error.Message);
        Assert.Contains(reason, error.Message);
    }
}
