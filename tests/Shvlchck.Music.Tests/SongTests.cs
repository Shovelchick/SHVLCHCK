using System.Text;
using System.Text.Json.Nodes;
using Shvlchck.Cli.Tests;
using Shvlchck.Audio;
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
    [InlineData("castle.SHVLCHCK_SNDTRK_project")]
    [InlineData("castle.txt")]
    public void ADroppedSongCanHaveAnyEnding(string name)
    {
        DroppedFile file = Drop(name, ReferenceSongs.ReadBytes("chiptune.json"));

        Song song = Song.Load(file);

        Assert.Equal(name, song.Name);
        Assert.Equal(ReferenceSongs.Load("chiptune.json").StateNames, song.StateNames);
    }

    [Fact]
    public void ADroppedSongIsReadAnewEachTime()
    {
        DroppedFile file = Drop("castle", ReferenceSongs.ReadBytes("chiptune.json"));
        Assert.DoesNotContain("rooftop", Song.Load(file).StateNames);

        Drop("castle", ReferenceSongs.Change("chiptune.json", project =>
        {
            JsonArray states = project["states"]!.AsArray();
            JsonNode added = states[0]!.DeepClone();
            added["name"] = "rooftop";
            states.Add(added);
        }));

        Assert.Contains("rooftop", Song.Load(file).StateNames);
    }

    [Theory]
    [InlineData("a.txt", "Dear diary", "SHV7004")]
    [InlineData("a.txt", "", "SHV7004")]
    [InlineData("a.json", "[1, 2]", "SHV7004")]
    [InlineData("a.json", "{ \"formatVersion\": 1 }", "SHV7004")]
    [InlineData("a.json", "{ \"schemaVersion\": \"5\" }", "SHV7004")]
    [InlineData("a.zip", "PK...", "SHV7004")]
    [InlineData("a.SHVLCHCK_SNDTRK_project", "PK...", "SHV7005")]
    [InlineData("a.json", "{ \"schemaVersion\": 4 }", "SHV7005")]
    [InlineData("a.json", "\uFEFF{ \"project\": { \"schemaVersion\": 5 }, \"schemaVersion\": 6 }", "SHV7006")]
    [InlineData("a.json", "{ \"schemaVersion\": 5, \"project\": { \"so", "SHV7001")]
    [InlineData("a.json", "{ \"schemaVersion\": 5 }", "SHV7001")]
    public void ADroppedFileThatCannotBePlayedIsExplained(string name, string contents, string expectedCode)
    {
        DroppedFile file = Drop(name, Encoding.UTF8.GetBytes(contents));

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Song.Load(file));

        Assert.Equal(expectedCode, error.Code);
        Assert.Contains(file.Path, error.Message);
    }

    /// <summary>A game catches only this kind of error, so any other one would end it.</summary>
    [Fact]
    public void ADamagedSongNeverGivesAnotherKindOfError()
    {
        byte[] good = ReferenceSongs.ReadBytes("chiptune.json");
        Random random = new(Seed: 3);
        int refused = 0;

        for (int attempt = 0; attempt < 200; attempt++)
        {
            byte[] damaged = Damage(good, random);

            try
            {
                PlayBeginning(new SongPlayer(Song.Load(Drop("castle", damaged)), "exploration"));
            }
            catch (ShvlchckException)
            {
                refused++;
            }
        }

        Assert.InRange(refused, 50, 200);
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

    /// <summary>Changes a few characters into others that JSON uses, or leaves out the end.</summary>
    private static byte[] Damage(byte[] good, Random random)
    {
        byte[] damaged = [.. good];
        ReadOnlySpan<byte> characters = "0123456789-.eE\",:{}[]ntf"u8;

        for (int change = random.Next(3); change >= 0; change--)
        {
            damaged[random.Next(damaged.Length)] = characters[random.Next(characters.Length)];
        }

        return random.Next(4) == 0 ? damaged[..random.Next(damaged.Length)] : damaged;
    }

    /// <summary>Plays one second, as the sound device would.</summary>
    private static void PlayBeginning(SongPlayer player)
    {
        int left = SoundMixer.SamplesPerSecond;

        while (left > 0)
        {
            int count = player.NextSamples.Length / SoundMixer.ChannelCount;
            player.MoveOn(count);
            left -= count;
        }
    }

    private DroppedFile Drop(string name, byte[] contents)
    {
        string path = folder.PathTo(name);
        File.WriteAllBytes(path, contents);
        return new DroppedFile(path);
    }
}
