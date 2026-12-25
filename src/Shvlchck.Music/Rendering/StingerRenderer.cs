using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Music.Arranging;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Plays the stingers of a song over its music, one at a time, and lowers the music under them.</summary>
/// <remarks>
/// It has a band of its own with the sound of the song. So the state of the game changes neither its layers nor its filter.
/// </remarks>
internal sealed class StingerRenderer : SectionRenderer
{
    private const int SecondsPerMinute = 60;

    /// <summary>What is left of a stinger that nobody hears any more.</summary>
    private const float Silence = 1e-4f;

    private readonly StingerTunes tunes;
    private readonly VolumeDip dip = new();
    private readonly float[] samples;

    /// <summary>The version that each stinger was played with the last time, or null when it was not played yet.</summary>
    private readonly int?[] lastVersions = new int?[Enum.GetValues<SongStinger>().Length];

    private SongStinger lastStinger;
    private bool isHeard;

    /// <param name="project">The song.</param>
    /// <param name="arrangement">How the song is played.</param>
    /// <param name="longestRender">The most samples of each channel that <see cref="AddTo"/> gets at once.</param>
    public StingerRenderer(SongProject project, Arrangement arrangement, int longestRender)
        : this(project, arrangement, longestRender, project.BeatsPerMinute * arrangement.TempoScale)
    {
    }

    private StingerRenderer(SongProject project, Arrangement arrangement, int longestRender, double beatsPerMinute)
        : base(new Band(project, arrangement.Cutoff, beatsPerMinute), beatsPerMinute, firstSection: null)
    {
        tunes = new StingerTunes(project.Stingers, arrangement.Score);
        samples = new float[longestRender * SoundMixer.ChannelCount];
    }

    /// <summary>The stinger that plays now, or null when none does. Its echo and reverb can be heard for longer.</summary>
    public SongStinger? Current => HasEnded ? null : lastStinger;

    /// <summary>Chooses any version but the one that was played last.</summary>
    /// <param name="stinger">The stinger.</param>
    /// <param name="random">Gives exactly one number, or none when there is only one version. So it does not matter for the
    /// numbers after it whether the stinger was played before.</param>
    public int ChooseVersion(SongStinger stinger, RandomNumbers random)
    {
        int count = tunes.CountVersions(stinger);

        if (count == 1)
        {
            return 0;
        }

        return lastVersions[(int)stinger] is int last
            ? (last + 1 + random.NextInteger(0, count - 2)) % count
            : random.NextInteger(0, count - 1);
    }

    /// <summary>Starts a stinger with the next sample. One that is still playing fades out.</summary>
    /// <param name="stinger">The stinger.</param>
    /// <param name="version">The version, from 0.</param>
    /// <param name="chord">The chord that the song plays, as the place of its first note in the scale.</param>
    public void Play(SongStinger stinger, int version, int chord)
    {
        SectionEvents tune = tunes.Get(stinger, version, chord);
        Start(tune);
        dip.Start(CountSamplesOfBars(tune.Chords.Count));
        lastStinger = stinger;
        lastVersions[(int)stinger] = version;
        isHeard = true;
    }

    /// <summary>Lowers the next samples of the music while a stinger plays, and adds the stinger.</summary>
    public void AddTo(Span<float> music)
    {
        dip.Apply(music);

        if (!isHeard)
        {
            return;
        }

        Span<float> stinger = samples.AsSpan(0, music.Length);
        Render(stinger);
        float peak = 0f;

        for (int index = 0; index < music.Length; index++)
        {
            peak = MathF.Max(peak, MathF.Abs(stinger[index]));
            music[index] = Math.Clamp(music[index] + stinger[index], -1f, 1f);
        }

        isHeard = !HasEnded || peak >= Silence;
    }

    /// <summary>Nothing follows a stinger.</summary>
    protected override SectionEvents? ChooseNextSection()
    {
        return null;
    }

    private int CountSamplesOfBars(int bars)
    {
        return (int)(bars * MusicTime.BeatsPerBar * SecondsPerMinute / BeatsPerMinute * SoundMixer.SamplesPerSecond);
    }
}
