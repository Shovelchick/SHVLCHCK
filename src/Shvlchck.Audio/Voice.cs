namespace Shvlchck.Audio;

/// <summary>One sound that is being played. The mixer uses the same voices again and again, so that playing makes no garbage.</summary>
internal sealed class Voice
{
    /// <summary>
    /// The most that the loudness changes from one sample to the next. Going from silent to full takes a hundredth of a
    /// second, because a sudden jump is heard as a click.
    /// </summary>
    private const float LargestLoudnessChange = 100f / SoundMixer.SamplesPerSecond;

    private Sound? sound;
    private bool isLooping;
    private bool isStopping;
    private float volume;
    private float pan;

    /// <summary>The place in the sound. It is between two samples most of the time.</summary>
    private double position;

    /// <summary>How far to move in the sound for each sample that goes to the speakers.</summary>
    private double samplesPerOutput;

    private float leftLoudness;
    private float rightLoudness;

    public bool IsPlaying => sound is not null;

    /// <summary>Starts a sound from its beginning, whatever this voice did before.</summary>
    public void Start(Sound newSound, float newVolume, float newPan, float pitch, bool loops, float groupVolume)
    {
        sound = newSound;
        volume = newVolume;
        pan = newPan;
        isLooping = loops;
        isStopping = false;
        position = 0d;
        samplesPerOutput = (double)pitch * newSound.SamplesPerSecond / SoundMixer.SamplesPerSecond;
        (leftLoudness, rightLoudness) = GetWantedLoudness(groupVolume);
    }

    /// <summary>Says whether this voice plays the sound and was not told to stop.</summary>
    public bool Plays(Sound otherSound)
    {
        return sound == otherSound && !isStopping;
    }

    public void ChangeVolume(float newVolume)
    {
        volume = newVolume;
    }

    /// <summary>Lets the sound fade out quickly.</summary>
    public void Stop()
    {
        isStopping = true;
    }

    /// <summary>Adds the next part of the sound to what the other voices play.</summary>
    /// <param name="output">Left and right samples in turns.</param>
    /// <param name="groupVolume">The volume of all music or all effects.</param>
    public void AddTo(Span<float> output, float groupVolume)
    {
        (float wantedLeft, float wantedRight) = GetWantedLoudness(groupVolume);

        for (int index = 0; index < output.Length && sound is not null; index += SoundMixer.ChannelCount)
        {
            leftLoudness = MoveToward(leftLoudness, wantedLeft);
            rightLoudness = MoveToward(rightLoudness, wantedRight);
            output[index] += ReadSample(sound, side: 0) * leftLoudness;
            output[index + 1] += ReadSample(sound, side: 1) * rightLoudness;
            MoveOn(sound);
        }
    }

    /// <summary>At the middle both sides are as loud as in the file. Toward one side, only the other one gets quieter.</summary>
    private (float Left, float Right) GetWantedLoudness(float groupVolume)
    {
        float loudness = isStopping ? 0f : volume * groupVolume;
        return (loudness * MathF.Min(1f, 1f - pan), loudness * MathF.Min(1f, 1f + pan));
    }

    /// <summary>Mixes the two samples around the position.</summary>
    private float ReadSample(Sound playedSound, int side)
    {
        int index = (int)position;
        float before = playedSound.GetSample(index, side);
        float after = GetSampleAfter(playedSound, index, side);
        return float.Lerp(before, after, (float)(position - index));
    }

    private float GetSampleAfter(Sound playedSound, int index, int side)
    {
        if (index + 1 < playedSound.Length)
        {
            return playedSound.GetSample(index + 1, side);
        }

        return isLooping ? playedSound.GetSample(0, side) : 0f;
    }

    private void MoveOn(Sound playedSound)
    {
        position += samplesPerOutput;

        if (isStopping && leftLoudness == 0f && rightLoudness == 0f)
        {
            sound = null;
        }
        else if (position >= playedSound.Length)
        {
            position %= playedSound.Length;
            sound = isLooping ? playedSound : null;
        }
    }

    private static float MoveToward(float loudness, float wanted)
    {
        return loudness + Math.Clamp(wanted - loudness, -LargestLoudnessChange, LargestLoudnessChange);
    }
}
