namespace Shvlchck.Audio;

/// <summary>
/// An effect that goes on until it is stopped, such as a motor or a rolling ball. <see cref="SoundMixer.PlayLoop"/> starts it.
/// </summary>
/// <remarks>
/// Its volume, side and pitch can change in every step. They glide to the new value within a sixtieth of a second, so that nothing
/// clicks.<br/>
/// After <see cref="Stop"/>, changes do nothing. Start a new one to hear it again.
/// </remarks>
public sealed class SoundLoop
{
    private readonly Lock access;
    private readonly Action<long>? stopped;
    private readonly long number;

    /// <summary>Null after the end, because the mixer then uses the voice for other sounds.</summary>
    private Voice? voice;

    private float volume;
    private float pan;
    private float pitch;

    /// <summary>Takes a voice that plays already.</summary>
    /// <param name="voice">The voice.</param>
    /// <param name="sound">What the mixer told about the start.</param>
    /// <param name="access">The mixer's lock for its voices.</param>
    /// <param name="stopped">Called with the sound's number when it is stopped.</param>
    internal SoundLoop(Voice voice, in StartedSound sound, Lock access, Action<long>? stopped)
    {
        this.voice = voice;
        this.access = access;
        this.stopped = stopped;
        number = sound.Number;
        volume = sound.Volume;
        pan = sound.Pan;
        pitch = sound.Pitch;
    }

    /// <summary>Gets whether it was not stopped yet. It also goes on while its volume is 0.</summary>
    public bool IsPlaying
    {
        get
        {
            lock (access)
            {
                return voice is not null;
            }
        }
    }

    /// <summary>Gets or sets how loud it is, from 0 for silent to 1 for as loud as in the file.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the volume is not from 0 to 1.
    /// </exception>
    public float Volume
    {
        get
        {
            lock (access)
            {
                return volume;
            }
        }

        set
        {
            SoundMixer.ThrowIfOutside(value, 0f, 1f, nameof(Volume));

            lock (access)
            {
                volume = value;
                voice?.ChangeVolume(value);
            }
        }
    }

    /// <summary>Gets or sets where it is, from -1 for only left to 1 for only right.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the value is not from -1 to 1.
    /// </exception>
    public float Pan
    {
        get
        {
            lock (access)
            {
                return pan;
            }
        }

        set
        {
            SoundMixer.ThrowIfOutside(value, -1f, 1f, nameof(Pan));

            lock (access)
            {
                pan = value;
                voice?.ChangePan(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets how fast it is played, which also makes it higher or lower. 2 is twice as fast and one octave higher.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the pitch is not from <see cref="SoundMixer.LowestPitch"/> to <see cref="SoundMixer.HighestPitch"/>.
    /// </exception>
    public float Pitch
    {
        get
        {
            lock (access)
            {
                return pitch;
            }
        }

        set
        {
            SoundMixer.ThrowIfOutside(value, SoundMixer.LowestPitch, SoundMixer.HighestPitch, nameof(Pitch));

            lock (access)
            {
                pitch = value;
                voice?.ChangePitch(value);
            }
        }
    }

    /// <summary>Lets it fade out within a hundredth of a second. When it was stopped before, this does nothing.</summary>
    public void Stop()
    {
        lock (access)
        {
            if (voice is null)
            {
                return;
            }

            voice.Stop();
            voice = null;
        }

        stopped?.Invoke(number);
    }
}
