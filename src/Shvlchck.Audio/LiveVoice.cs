namespace Shvlchck.Audio;

/// <summary>Plays music that is made while it plays. At full volume its samples are not changed at all.</summary>
internal sealed class LiveVoice
{
    private LiveMusic? music;
    private bool isStopping;
    private GlidingValue volume;
    private float loudness;

    /// <summary>Starts music, whatever this voice did before.</summary>
    public void Start(LiveMusic newMusic, float newVolume, float groupVolume)
    {
        music = newMusic;
        volume = new GlidingValue(newVolume);
        isStopping = false;

        // Music that goes on in the middle would click without a short rise from silence. A beginning needs no change.
        loudness = newMusic.HasStarted ? 0f : newVolume * groupVolume;
    }

    /// <summary>Says whether this voice plays the music and was not told to stop.</summary>
    public bool Plays(LiveMusic otherMusic)
    {
        return music == otherMusic && !isStopping;
    }

    /// <summary>Says whether this voice plays the music, or still fades it out.</summary>
    public bool Holds(LiveMusic otherMusic)
    {
        return music == otherMusic;
    }

    public void ChangeVolume(float newVolume)
    {
        volume.GlideTo(newVolume);
    }

    /// <summary>Lets the music fade out quickly.</summary>
    public void Stop()
    {
        isStopping = true;
    }

    /// <summary>Lets music that fades out go on after all.</summary>
    public void Resume(float newVolume)
    {
        isStopping = false;
        volume.GlideTo(newVolume);
    }

    /// <summary>Adds the next part of the music to what is there.</summary>
    /// <param name="output">Left and right samples in turns.</param>
    /// <param name="groupVolume">The volume of all music.</param>
    public void AddTo(Span<float> output, float groupVolume)
    {
        while (output.Length > 0 && music is not null)
        {
            ReadOnlySpan<float> samples = music.NextSamples;
            int length = Math.Min(samples.Length, output.Length);
            AddSamples(samples[..length], output, groupVolume);
            music.MoveOn(length / SoundMixer.ChannelCount);
            output = output[length..];

            if (isStopping && loudness == 0f)
            {
                music = null;
            }
        }
    }

    private void AddSamples(ReadOnlySpan<float> samples, Span<float> output, float groupVolume)
    {
        for (int index = 0; index < samples.Length; index += SoundMixer.ChannelCount)
        {
            volume.MoveOn();
            loudness = Voice.MoveToward(loudness, isStopping ? 0f : volume.Current * groupVolume);
            output[index] += samples[index] * loudness;
            output[index + 1] += samples[index + 1] * loudness;
        }
    }
}
