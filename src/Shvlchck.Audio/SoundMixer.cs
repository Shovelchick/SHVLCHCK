namespace Shvlchck.Audio;

/// <summary>Plays sounds, many at once. A game gets it when it loads.</summary>
/// <remarks>
/// There are two groups with a volume each: effects, which play once, and music, which repeats until it is stopped.<br/>
/// On a computer without a sound device everything works the same, but nothing is heard.<br/>
/// It can be used from several threads at once.
/// </remarks>
public sealed class SoundMixer
{
    /// <summary>The most effects that play at once. One more takes the place of the one that started first.</summary>
    public const int MostEffects = 64;

    /// <summary>The slowest and lowest that a sound can be played, compared to its normal pitch.</summary>
    public const float LowestPitch = 0.125f;

    /// <summary>The fastest and highest that a sound can be played, compared to its normal pitch.</summary>
    public const float HighestPitch = 8f;

    /// <summary>What the mixer makes. SDL turns it into what the speakers need.</summary>
    internal const int SamplesPerSecond = 48_000;

    /// <summary>Left and right.</summary>
    internal const int ChannelCount = 2;

    /// <summary>Quieter samples are not changed. Louder ones are bent, so that they get close to 1 but never above it.</summary>
    private const float LoudestUnchanged = 0.8f;

    /// <summary>The speakers ask for sound on a thread of their own. Nothing slow happens while this is held.</summary>
    private readonly Lock access = new();

    private readonly Voice[] effects = CreateVoices(MostEffects);

    /// <summary>One for the music, and one for older music that is still fading out.</summary>
    private readonly Voice[] music = CreateVoices(2);

    /// <summary>When each effect started, as a number that counts up.</summary>
    private readonly long[] startNumbers = new long[MostEffects];

    private long nextStartNumber = 1;
    private int currentMusic;
    private float effectsVolume = 1f;
    private float musicVolume = 1f;

    /// <summary>Gets or sets the volume of all effects, from 0 for silent to 1.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the volume is not from 0 to 1.
    /// </exception>
    public float EffectsVolume
    {
        get
        {
            lock (access)
            {
                return effectsVolume;
            }
        }

        set
        {
            ThrowIfOutside(value, 0f, 1f, nameof(EffectsVolume));

            lock (access)
            {
                effectsVolume = value;
            }
        }
    }

    /// <summary>Gets or sets the volume of the music, from 0 for silent to 1.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the volume is not from 0 to 1.
    /// </exception>
    public float MusicVolume
    {
        get
        {
            lock (access)
            {
                return musicVolume;
            }
        }

        set
        {
            ThrowIfOutside(value, 0f, 1f, nameof(MusicVolume));

            lock (access)
            {
                musicVolume = value;
            }
        }
    }

    /// <summary>Called for each effect, and for music that was not playing yet. It is null while a person plays.</summary>
    internal Action<StartedSound>? SoundStarted { get; init; }

    /// <summary>How many effects are being played. Tests use this.</summary>
    internal int PlayingEffects
    {
        get
        {
            lock (access)
            {
                return effects.Count(voice => voice.IsPlaying);
            }
        }
    }

    /// <summary>Plays an effect once.</summary>
    /// <param name="sound">The sound.</param>
    /// <param name="volume">How loud it is, from 0 for silent to 1 for as loud as in the file.</param>
    /// <param name="pan">Where it is, from -1 for only left to 1 for only right.</param>
    /// <param name="pitch">
    /// How fast it is played, which also makes it higher or lower. 2 is twice as fast and one octave higher. It can be from
    /// <see cref="LowestPitch"/> to <see cref="HighestPitch"/>.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when one of the numbers is outside its limits.
    /// </exception>
    public void PlayEffect(Sound sound, float volume = 1f, float pan = 0f, float pitch = 1f)
    {
        ArgumentNullException.ThrowIfNull(sound);
        ThrowIfOutside(volume, 0f, 1f, nameof(volume));
        ThrowIfOutside(pan, -1f, 1f, nameof(pan));
        ThrowIfOutside(pitch, LowestPitch, HighestPitch, nameof(pitch));

        lock (access)
        {
            int index = FindVoiceForEffect();
            effects[index].Start(sound, volume, pan, pitch, loops: false, effectsVolume);
            startNumbers[index] = nextStartNumber;
            nextStartNumber++;
        }

        SoundStarted?.Invoke(new StartedSound(sound.Name, IsMusic: false, volume, pan, pitch));
    }

    /// <summary>Plays music, again and again, until <see cref="StopMusic"/> is called or other music starts.</summary>
    /// <remarks>If the same music is already playing, it goes on, and only its volume changes.</remarks>
    /// <param name="sound">The music. Its end should fit to its beginning.</param>
    /// <param name="volume">How loud it is, from 0 for silent to 1 for as loud as in the file.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the volume is not from 0 to 1.
    /// </exception>
    public void PlayMusic(Sound sound, float volume = 1f)
    {
        ArgumentNullException.ThrowIfNull(sound);
        ThrowIfOutside(volume, 0f, 1f, nameof(volume));

        lock (access)
        {
            if (music[currentMusic].Plays(sound))
            {
                music[currentMusic].ChangeVolume(volume);
                return;
            }

            music[currentMusic].Stop();
            currentMusic = 1 - currentMusic;
            music[currentMusic].Start(sound, volume, newPan: 0f, pitch: 1f, loops: true, musicVolume);
        }

        SoundStarted?.Invoke(new StartedSound(sound.Name, IsMusic: true, volume, Pan: 0f, Pitch: 1f));
    }

    /// <summary>Stops the music. Without music, this does nothing.</summary>
    public void StopMusic()
    {
        lock (access)
        {
            music[currentMusic].Stop();
        }
    }

    /// <summary>Makes the next part of what is heard. The sound device calls this on its own thread.</summary>
    /// <param name="output">Gets left and right samples in turns, from -1 to 1. What was in it is replaced.</param>
    internal void Mix(Span<float> output)
    {
        output.Clear();

        lock (access)
        {
            AddVoices(effects, effectsVolume, output);
            AddVoices(music, musicVolume, output);
        }

        foreach (ref float sample in output)
        {
            sample = Limit(sample);
        }
    }

    private static Voice[] CreateVoices(int count)
    {
        return [.. Enumerable.Range(0, count).Select(_ => new Voice())];
    }

    private static void AddVoices(Voice[] voices, float groupVolume, Span<float> output)
    {
        foreach (Voice voice in voices)
        {
            voice.AddTo(output, groupVolume);
        }
    }

    /// <summary>Many loud sounds together are more than the speakers can play. Cutting them off would crackle.</summary>
    private static float Limit(float sample)
    {
        float size = MathF.Abs(sample);

        if (size <= LoudestUnchanged)
        {
            return sample;
        }

        const float Room = 1f - LoudestUnchanged;
        return MathF.CopySign(LoudestUnchanged + (Room * MathF.Tanh((size - LoudestUnchanged) / Room)), sample);
    }

    /// <summary>Also refuses a value that is not a number.</summary>
    private static void ThrowIfOutside(float value, float lowest, float highest, string name)
    {
        if (!(value >= lowest && value <= highest))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be from {lowest} to {highest}.");
        }
    }

    /// <summary>Finds a voice that is free, or else the one that has been playing for the longest time.</summary>
    private int FindVoiceForEffect()
    {
        int oldest = 0;

        for (int index = 0; index < effects.Length; index++)
        {
            if (!effects[index].IsPlaying)
            {
                return index;
            }

            if (startNumbers[index] < startNumbers[oldest])
            {
                oldest = index;
            }
        }

        return oldest;
    }
}
