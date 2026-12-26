using Shvlchck.Audio;
using Shvlchck.Cli.Songs;
using Shvlchck.Music;
using Shvlchck.Music.Rendering;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Cli.Tests;

public sealed class SongCommandTests : IDisposable
{
    private static readonly string SongPath =
        Path.Combine(SavedSchema.FindRepository(), "tests", "Shvlchck.Music.Tests", "References", "chiptune.json");

    private readonly TemporaryFolder folder = new();
    private readonly StringWriter output = new();
    private readonly StringWriter errors = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void TheFileHasTheIntroAndTheLoopTwiceAndRepeatsTheSecond()
    {
        SongRenderer renderer = Song.Read(File.ReadAllBytes(SongPath), "chiptune", "chiptune").CreateRenderer();
        (int intro, int loop) = ((int)renderer.IntroLength, (int)renderer.LoopLength);
        float[] expected = new float[(intro + (2 * loop)) * 2];
        renderer.Render(expected);
        string wavPath = folder.PathTo("new folder", "song.wav");

        Assert.Equal(ExitCode.Success, Run(SongPath, wavPath));

        Sound sound = Sound.FromWav(File.ReadAllBytes(wavPath), "song.wav");
        Assert.Equal((2, 48_000), (sound.ChannelCount, sound.SamplesPerSecond));
        Assert.Equal(intro + (2 * loop), sound.Length);
        Assert.Equal(new LoopRange(intro + loop, intro + (2 * loop)), sound.Loop);
        Assert.All(
            Enumerable.Range(0, sound.Length).Where(index => index % 1001 == 0),
            index => Assert.Equal(expected[(index * 2) + 1], sound.GetSample(index, side: 1), tolerance: 0.0001f));
        Assert.Contains($"Saved {wavPath}", output.ToString());
        Assert.Contains("It has 20.8 seconds of music", output.ToString());
    }

    [Fact]
    public void WithoutAPathTheFileIsNamedAfterTheSong()
    {
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");

        Assert.Equal(ExitCode.Success, Run(SongPath));

        Assert.True(File.Exists(folder.PathTo("artifacts", "songs", "chiptune.wav")));
    }

    [Fact]
    public void ASongIsNeverReplacedByItsSound()
    {
        string copy = folder.PathTo("chiptune.json");
        File.Copy(SongPath, copy);

        Assert.Equal(ExitCode.Failed, Run(SongPath, copy));

        Assert.Contains("Its name must end in .wav.", errors.ToString());
        Assert.Equal(File.ReadAllBytes(SongPath), File.ReadAllBytes(copy));
    }

    [Fact]
    public void AMissingFileAndAMistakeAreExplained()
    {
        string brokenPath = folder.PathTo("broken.json");
        File.WriteAllText(brokenPath, "{ \"schemaVersion\": 5 }");

        Assert.Equal(ExitCode.Failed, Run(folder.PathTo("missing.json"), folder.PathTo("song.wav")));
        Assert.Equal(ExitCode.Failed, Run(brokenPath, folder.PathTo("song.wav")));

        Assert.Contains("No WAV file was made. ", errors.ToString());
        Assert.Contains("missing.json", errors.ToString());
        Assert.Contains("broken.json, line 1: 'project' is missing.", errors.ToString());
        Assert.False(File.Exists(folder.PathTo("song.wav")));
    }

    /// <summary>With one beat in a minute, even slowed down, the small song lasts for more than an hour.</summary>
    [Fact]
    public void ASongThatIsTooLongIsExplained()
    {
        string slowPath = folder.PathTo("slow.json");
        string slowSong = File.ReadAllText(SongPath)
            .Replace("\"tempo\":150", "\"tempo\":1")
            .Replace("\"remix\":\"None\"", "\"remix\":\"Slower\"");
        File.WriteAllText(slowPath, slowSong);

        Assert.Equal(ExitCode.Failed, Run(slowPath, folder.PathTo("song.wav")));

        Assert.Contains("The song is 69 minutes long", errors.ToString());
    }

    private int Run(string songPath, string? wavPath = null)
    {
        return new SongCommand(output, errors).Run(folder.FullPath, songPath, wavPath);
    }
}
