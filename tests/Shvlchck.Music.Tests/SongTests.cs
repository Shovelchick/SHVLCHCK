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
        File.WriteAllBytes(folder.PathTo("castle.song"), ReferenceSongs.ReadBytes("chiptune.json"));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        Song song = Song.Load(data, "castle.song");

        Assert.Equal("castle.song", song.Name);
    }

    [Fact]
    public void AnErrorNamesTheFile()
    {
        File.WriteAllText(folder.PathTo("castle.song"), "{ \"schemaVersion\": 5 }");
        using GameData data = GameData.OpenFolder(folder.FullPath);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Song.Load(data, "castle.song"));

        Assert.StartsWith("SHV7001: ", error.Message);
        Assert.Contains($"castle.song, line 1: 'project' is missing.", error.Message);
    }

    [Theory]
    [InlineData("castle.json")]
    [InlineData("castle.SONG")]
    [InlineData("castle")]
    public void AnotherEndingIsExplained(string name)
    {
        using GameData data = GameData.OpenFolder(folder.FullPath);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Song.Load(data, name));

        Assert.StartsWith($"SHV7002: '{name}' is not the name of a song.", error.Message);
        Assert.Contains("songs/castle.song", error.Message);
    }
}
