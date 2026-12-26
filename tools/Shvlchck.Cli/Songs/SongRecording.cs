using Shvlchck.Audio;
using Shvlchck.Cli.Sounds;
using Shvlchck.Music;
using Shvlchck.Music.Rendering;

namespace Shvlchck.Cli.Songs;

/// <summary>A whole song as samples: the intro, and then the loop twice.</summary>
/// <remarks>
/// The Soundtrack Editor exports the same. In the second pass, the end of the loop still rings at its beginning, so that is
/// the one to repeat.
/// </remarks>
internal sealed class SongRecording
{
    private const int ChannelCount = 2;
    private const int PassCount = 2;

    /// <summary>Keeps the file well below 2 GB, which is the most that one array can hold.</summary>
    private const int LongestMinutes = 60;

    private readonly float[] samples;
    private readonly LoopRange loop;

    private SongRecording(float[] samples, LoopRange loop)
    {
        this.samples = samples;
        this.loop = loop;
    }

    public TimeSpan Length => TimeSpan.FromSeconds((double)loop.End / SoundMixer.SamplesPerSecond);

    public static SongRecording Make(Song song)
    {
        SongRenderer renderer = song.CreateRenderer();
        long length = renderer.IntroLength + (PassCount * renderer.LoopLength);

        if (length > LongestMinutes * 60L * SoundMixer.SamplesPerSecond)
        {
            throw new SongFileException(
                $"The song is {length / SoundMixer.SamplesPerSecond / 60} minutes long with its loop played twice. A WAV file can "
                    + $"hold {LongestMinutes}. Raise the song's tempo, or shorten its sections.");
        }

        float[] samples = new float[length * ChannelCount];
        renderer.Render(samples);
        return new SongRecording(samples, new LoopRange((int)(length - renderer.LoopLength), (int)length));
    }

    /// <summary>Makes a WAV file with 16 bits for each sample. The editor cuts off the rest too, instead of rounding.</summary>
    public byte[] ToWav()
    {
        short[] wholeSamples = Array.ConvertAll(samples, sample => (short)(Math.Clamp(sample, -1f, 1f) * short.MaxValue));
        return WavWriter.Write(wholeSamples, ChannelCount, SoundMixer.SamplesPerSecond, loop);
    }
}
