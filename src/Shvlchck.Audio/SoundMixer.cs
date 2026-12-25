namespace Shvlchck.Audio;

/// <summary>Plays sounds, many at once. A game gets it when it loads.</summary>
/// <remarks>
/// There are two groups with a volume each: effects and music. Most effects play once, and <see cref="PlayLoop"/> starts one that
/// goes on until it is stopped. Music always does. It comes from a WAV file or is made while it plays.<br/>
/// On a computer without a sound device everything works the same, but nothing is heard.<br/>
/// It can be used from several threads at once.
/// </remarks>
public sealed class SoundMixer
{
    /// <summary>The most effects that play at once. One more takes the place of the one that started first.</summary>
    public const int MostEffects = 64;

    /// <summary>
    /// The most loops from <see cref="PlayLoop"/> at once. They have their own places, so that other effects never end them.
    /// </summary>
    public const int MostLoops = 32;

    /// <summary>The slowest and lowest that a sound can be played, compared to its normal pitch.</summary>
    public const float LowestPitch = 0.125f;

    /// <summary>The fastest and highest that a sound can be played, compared to its normal pitch.</summary>
    public const float HighestPitch = 8f;

    /// <summary>What the mixer makes. SDL turns it into what the speakers need.</summary>
    internal const int SamplesPerSecond = 48_000;

    /// <summary>Left and right.</summary>
    internal const int ChannelCount = 2;

    /// <summary>
    /// How many samples, left and right together, are mixed with live music at once. The sound device usually asks for this many.
    /// </summary>
    private const int LongestLivePart = 1024;

    /// <summary>Quieter samples are not changed. Louder ones are bent, so that they get close to 1 but never above it.</summary>
    private const float LoudestUnchanged = 0.8f;

    /// <summary>
    /// The speakers ask for sound on a thread of their own. The slowest thing that happens while this is held is making a few
    /// milliseconds of live music, which takes a small part of a millisecond.
    /// </summary>
    private readonly Lock access = new();

    private readonly Voice[] effects = CreateVoices(MostEffects);

    private readonly Voice[] loops = CreateVoices(MostLoops);

    /// <summary>One for the music, and one for older music that is still fading out.</summary>
    private readonly Voice[] music = CreateVoices(2);

    /// <summary>The same for music that is made while it plays. Only one of all four music voices is not fading out.</summary>
    private readonly LiveVoice[] liveMusic = [new LiveVoice(), new LiveVoice()];

    private readonly float[] liveSamples = new float[LongestLivePart];

    /// <summary>When each effect started, as a number that counts up.</summary>
    private readonly long[] startNumbers = new long[MostEffects];

    private long nextStartNumber = 1;

    /// <summary>The number of the last loop or music, which <see cref="SoundStopped"/> tells again.</summary>
    private long lastSoundNumber;

    private long currentMusicNumber;
    private int currentMusic;
    private int currentLiveMusic;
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

    /// <summary>Called with the number of a loop or of music when it is stopped. It is null while a person plays.</summary>
    internal Action<long>? SoundStopped { get; init; }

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

    /// <summary>Plays an effect again and again until it is stopped, such as a motor or a rolling ball.</summary>
    /// <remarks>
    /// Keep what this returns, because only that can change or stop it. It fades in within a hundredth of a second.<br/>
    /// Start it once, not in every step.<br/>
    /// When the file has loop points, only the part between them repeats, after everything before it was played once.
    /// </remarks>
    /// <param name="sound">The sound. The end of what repeats should fit to its beginning.</param>
    /// <param name="volume">How loud it is, from 0 for silent to 1 for as loud as in the file.</param>
    /// <param name="pan">Where it is, from -1 for only left to 1 for only right.</param>
    /// <param name="pitch">
    /// How fast it is played, from <see cref="LowestPitch"/> to <see cref="HighestPitch"/>. 1 is as in the file.
    /// </param>
    /// <returns>The playing sound.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when one of the numbers is outside its limits.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="MostLoops"/> are playing already.
    /// </exception>
    public SoundLoop PlayLoop(Sound sound, float volume = 1f, float pan = 0f, float pitch = 1f)
    {
        ArgumentNullException.ThrowIfNull(sound);
        ThrowIfOutside(volume, 0f, 1f, nameof(volume));
        ThrowIfOutside(pan, -1f, 1f, nameof(pan));
        ThrowIfOutside(pitch, LowestPitch, HighestPitch, nameof(pitch));
        Voice voice;
        StartedSound started;

        lock (access)
        {
            voice = FindVoiceForLoop();
            voice.Start(sound, volume, pan, pitch, loops: true, effectsVolume);
            voice.FadeIn();
            lastSoundNumber++;
            started = new StartedSound(sound.Name, IsMusic: false, volume, pan, pitch) { IsLoop = true, Number = lastSoundNumber };
        }

        SoundStarted?.Invoke(started);
        return new SoundLoop(voice, started, access, SoundStopped);
    }

    /// <summary>Plays music, again and again, until <see cref="StopMusic"/> is called or other music starts.</summary>
    /// <remarks>
    /// If the same music is already playing, it goes on, and only its volume changes.<br/>
    /// When the file has loop points, only the part between them repeats. An intro before it is played once.
    /// </remarks>
    /// <param name="sound">The music. The end of what repeats should fit to its beginning.</param>
    /// <param name="volume">How loud it is, from 0 for silent to 1 for as loud as in the file.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the volume is not from 0 to 1.
    /// </exception>
    public void PlayMusic(Sound sound, float volume = 1f)
    {
        ArgumentNullException.ThrowIfNull(sound);
        ThrowIfOutside(volume, 0f, 1f, nameof(volume));

        long numberOfOldMusic;
        long numberOfNewMusic;

        lock (access)
        {
            if (music[currentMusic].Plays(sound))
            {
                music[currentMusic].ChangeVolume(volume);
                return;
            }

            numberOfOldMusic = StopCurrentMusic();
            currentMusic = 1 - currentMusic;
            music[currentMusic].Start(sound, volume, newPan: 0f, newPitch: 1f, loops: true, musicVolume);
            lastSoundNumber++;
            currentMusicNumber = lastSoundNumber;
            numberOfNewMusic = lastSoundNumber;
        }

        TellThatMusicStopped(numberOfOldMusic);
        SoundStarted?.Invoke(
            new StartedSound(sound.Name, IsMusic: true, volume, Pan: 0f, Pitch: 1f) { Number = numberOfNewMusic });
    }

    /// <summary>Plays music that is made while it plays, until <see cref="StopMusic"/> is called or other music starts.</summary>
    /// <remarks>
    /// If the same music is already playing, it goes on, and only its volume changes. If it was stopped, it goes on from
    /// there.<br/>
    /// At full volume, and as long as no other sound plays, the speakers get exactly the samples of the music.
    /// </remarks>
    /// <param name="music">The music, such as a <c>SongPlayer</c>.</param>
    /// <param name="volume">How loud it is, from 0 for silent to 1 for as loud as it was made.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the volume is not from 0 to 1.
    /// </exception>
    public void PlayMusic(LiveMusic music, float volume = 1f)
    {
        ArgumentNullException.ThrowIfNull(music);
        ThrowIfOutside(volume, 0f, 1f, nameof(volume));

        long numberOfOldMusic;
        long numberOfNewMusic;

        lock (access)
        {
            if (liveMusic[currentLiveMusic].Plays(music))
            {
                liveMusic[currentLiveMusic].ChangeVolume(volume);
                return;
            }

            numberOfOldMusic = StopCurrentMusic();
            StartLiveMusic(music, volume);
            lastSoundNumber++;
            currentMusicNumber = lastSoundNumber;
            numberOfNewMusic = lastSoundNumber;
        }

        TellThatMusicStopped(numberOfOldMusic);
        SoundStarted?.Invoke(
            new StartedSound(music.Name, IsMusic: true, volume, Pan: 0f, Pitch: 1f) { Number = numberOfNewMusic });
    }

    /// <summary>Stops the music. Without music, this does nothing.</summary>
    public void StopMusic()
    {
        long number;

        lock (access)
        {
            number = StopCurrentMusic();
        }

        TellThatMusicStopped(number);
    }

    /// <summary>Makes the next part of what is heard. The sound device calls this on its own thread.</summary>
    /// <param name="output">Gets left and right samples in turns, from -1 to 1. What was in it is replaced.</param>
    internal void Mix(Span<float> output)
    {
        output.Clear();

        lock (access)
        {
            AddVoices(effects, effectsVolume, output);
            AddVoices(loops, effectsVolume, output);
            AddVoices(music, musicVolume, output);

            while (output.Length > 0)
            {
                Span<float> part = output[..Math.Min(output.Length, LongestLivePart)];
                AddLiveMusic(part);
                output = output[part.Length..];
            }
        }
    }

    /// <summary>
    /// Lets live music go on as if it was heard. It stands still otherwise when there are no speakers that ask for sound.
    /// </summary>
    /// <param name="samplesPerChannel">For how long, in samples of each side.</param>
    internal void SkipLiveMusic(int samplesPerChannel)
    {
        lock (access)
        {
            int left = samplesPerChannel * ChannelCount;

            while (left > 0)
            {
                Span<float> part = liveSamples.AsSpan(0, Math.Min(left, LongestLivePart));
                part.Clear();

                foreach (LiveVoice voice in liveMusic)
                {
                    voice.AddTo(part, musicVolume);
                }

                left -= part.Length;
            }
        }
    }

    /// <summary>Also refuses a value that is not a number.</summary>
    internal static void ThrowIfOutside(float value, float lowest, float highest, string name)
    {
        if (!(value >= lowest && value <= highest))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be from {lowest} to {highest}.");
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
    /// <param name="sample">All sounds together.</param>
    /// <param name="loudestUnchanged">Where the bending begins, up to 1.</param>
    private static float Limit(float sample, float loudestUnchanged)
    {
        float size = MathF.Abs(sample);

        if (size <= loudestUnchanged)
        {
            return sample;
        }

        float room = 1f - loudestUnchanged;
        float excess = room > 0f ? room * MathF.Tanh((size - loudestUnchanged) / room) : 0f;
        return MathF.CopySign(loudestUnchanged + excess, sample);
    }

    /// <summary>Adds the live music to the other sounds, and makes sure that the result is not too loud.</summary>
    /// <remarks>
    /// Live music has its loud samples bent already, and bending them again would change how it sounds. So a sample of it that
    /// is alone stays as it is. Where another sound joins in, the bending begins at the sample of the live music instead of
    /// <see cref="LoudestUnchanged"/>. The quieter the other sound is, the less is changed, so nothing jumps when it begins or
    /// ends.
    /// </remarks>
    /// <param name="output">Has the other sounds, and gets the result.</param>
    private void AddLiveMusic(Span<float> output)
    {
        // Older live music that fades out counts as another sound, because two songs together can be too loud.
        liveMusic[1 - currentLiveMusic].AddTo(output, musicVolume);

        Span<float> live = liveSamples.AsSpan(0, output.Length);
        live.Clear();
        liveMusic[currentLiveMusic].AddTo(live, musicVolume);

        for (int index = 0; index < output.Length; index++)
        {
            float loudestUnchanged = Math.Clamp(MathF.Abs(live[index]), LoudestUnchanged, 1f);
            output[index] = Limit(live[index] + output[index], loudestUnchanged);
        }
    }

    /// <summary>Starts live music, or lets it go on when it is still fading out, so that it is never played twice at once.</summary>
    private void StartLiveMusic(LiveMusic newMusic, float volume)
    {
        if (liveMusic[currentLiveMusic].Holds(newMusic))
        {
            liveMusic[currentLiveMusic].Resume(volume);
            return;
        }

        currentLiveMusic = 1 - currentLiveMusic;

        if (liveMusic[currentLiveMusic].Holds(newMusic))
        {
            liveMusic[currentLiveMusic].Resume(volume);
        }
        else
        {
            liveMusic[currentLiveMusic].Start(newMusic, volume, musicVolume);
        }
    }

    /// <summary>Returns the number of the music that this stops, or 0 when no music was playing.</summary>
    private long StopCurrentMusic()
    {
        music[currentMusic].Stop();
        liveMusic[currentLiveMusic].Stop();
        long number = currentMusicNumber;
        currentMusicNumber = 0;
        return number;
    }

    private void TellThatMusicStopped(long number)
    {
        if (number != 0)
        {
            SoundStopped?.Invoke(number);
        }
    }

    /// <summary>
    /// Finds a voice that is free, or else one that only fades out. Without a sound device nothing ever fades to its end, so
    /// games without a window use those all the time.
    /// </summary>
    private Voice FindVoiceForLoop()
    {
        return Array.Find(loops, voice => !voice.IsPlaying)
            ?? Array.Find(loops, voice => voice.IsStopping)
            ?? throw new InvalidOperationException(
                $"{MostLoops} loops are playing, and more are not possible. Keep the SoundLoop that PlayLoop returns, change that in "
                    + "every step instead of starting a new one, and call its Stop method at the end.");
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
