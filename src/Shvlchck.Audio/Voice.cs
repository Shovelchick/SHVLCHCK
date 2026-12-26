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
    private GlidingValue volume;
    private GlidingValue pan;
    private GlidingValue pitch;

    /// <summary>The place in the sound. It is between two samples most of the time.</summary>
    private double position;

    /// <summary>How far to move in the sound at normal pitch, for each sample that goes to the speakers.</summary>
    private double samplesPerOutput;

    private float leftLoudness;
    private float rightLoudness;

    public bool IsPlaying => sound is not null;

    /// <summary>Gets whether the sound was told to stop. It still plays for a moment, to fade out.</summary>
    public bool IsStopping => isStopping;

    /// <summary>Starts a sound from its beginning, whatever this voice did before.</summary>
    public void Start(Sound newSound, float newVolume, float newPan, float newPitch, bool loops, float groupVolume)
    {
        sound = newSound;
        volume = new GlidingValue(newVolume);
        pan = new GlidingValue(newPan);
        pitch = new GlidingValue(newPitch);
        isLooping = loops;
        isStopping = false;
        position = 0d;
        samplesPerOutput = (double)newSound.SamplesPerSecond / SoundMixer.SamplesPerSecond;
        (leftLoudness, rightLoudness) = GetWantedLoudness(groupVolume);
    }

    /// <summary>
    /// Makes a sound that just started rise from silence. A sound that repeats can begin in the middle of a wave, which would
    /// click.
    /// </summary>
    public void FadeIn()
    {
        leftLoudness = 0f;
        rightLoudness = 0f;
    }

    /// <summary>Says whether this voice plays the sound and was not told to stop.</summary>
    public bool Plays(Sound otherSound)
    {
        return sound == otherSound && !isStopping;
    }

    public void ChangeVolume(float newVolume)
    {
        volume.GlideTo(newVolume);
    }

    public void ChangePan(float newPan)
    {
        pan.GlideTo(newPan);
    }

    public void ChangePitch(float newPitch)
    {
        pitch.GlideTo(newPitch);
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
        for (int index = 0; index < output.Length && sound is not null; index += SoundMixer.ChannelCount)
        {
            volume.MoveOn();
            pan.MoveOn();
            pitch.MoveOn();
            (float wantedLeft, float wantedRight) = GetWantedLoudness(groupVolume);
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
        float loudness = isStopping ? 0f : volume.Current * groupVolume;
        return (loudness * MathF.Min(1f, 1f - pan.Current), loudness * MathF.Min(1f, 1f + pan.Current));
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
        if (index + 1 < GetEnd(playedSound))
        {
            return playedSound.GetSample(index + 1, side);
        }

        return isLooping ? playedSound.GetSample(playedSound.Loop.Start, side) : 0f;
    }

    /// <summary>The place where a sound that repeats goes back, and where any other one is over.</summary>
    private int GetEnd(Sound playedSound)
    {
        return isLooping ? playedSound.Loop.End : playedSound.Length;
    }

    private void MoveOn(Sound playedSound)
    {
        position += samplesPerOutput * pitch.Current;

        if (isStopping && leftLoudness == 0f && rightLoudness == 0f)
        {
            sound = null;
        }
        else if (position >= GetEnd(playedSound))
        {
            GoBackOrEnd(playedSound.Loop);
        }
    }

    private void GoBackOrEnd(LoopRange loop)
    {
        if (isLooping)
        {
            position = loop.Start + ((position - loop.Start) % loop.Length);
        }
        else
        {
            sound = null;
        }
    }

    /// <summary>Moves a loudness one sample closer to the wanted one, slowly enough that no click is heard.</summary>
    public static float MoveToward(float loudness, float wanted)
    {
        return loudness + Math.Clamp(wanted - loudness, -LargestLoudnessChange, LargestLoudnessChange);
    }
}
