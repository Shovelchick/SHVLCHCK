using Shvlchck.Cli.Tests;
using Shvlchck.Core;

namespace Shvlchck.Music.Tests;

public sealed class SongTests : IDisposable
{
    private readonly TemporaryFolder folder = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void ASongIsReadFromTheGamesData()
    {
        File.WriteAllBytes(folder.PathTo("castle.json"), ReferenceSongs.ReadBytes("chiptune.json"));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        Song song = Song.Load(data, "castle.json");

        Assert.Equal("castle.json", song.Name);
    }

    [Fact]
    public void AnErrorNamesTheFile()
    {
        File.WriteAllText(folder.PathTo("castle.json"), "{ \"schemaVersion\": 5 }");
        using GameData data = GameData.OpenFolder(folder.FullPath);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Song.Load(data, "castle.json"));

        Assert.StartsWith("SHV7001: ", error.Message);
        Assert.Contains($"castle.json, line 1: 'project' is missing.", error.Message);
    }
}
