using Shvlchck.Audio;
using Shvlchck.Music.Arranging;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Turns a song into samples: the intro once, and then sections A, B, A and C again and again.</summary>
internal sealed class SongRenderer : SectionRenderer
{
    private const int SecondsPerMinute = 60;

    /// <summary>Every section, at the place of its <see cref="SongSection"/>.</summary>
    private readonly SectionEvents[] sections;

    private SongSection kind = SongSection.Intro;

    /// <summary>Which section of the loop comes after this one.</summary>
    private int nextInLoop;

    public SongRenderer(SongProject project, Arrangement arrangement)
        : this(project, arrangement, CreateSections(project, arrangement), project.BeatsPerMinute * arrangement.TempoScale)
    {
    }

    private SongRenderer(SongProject project, Arrangement arrangement, SectionEvents[] sections, double beatsPerMinute)
        : base(new Band(project, arrangement.Cutoff, beatsPerMinute), beatsPerMinute, sections[(int)SongSection.Intro])
    {
        this.sections = sections;
        IntroLength = CountSamples(sections[(int)SongSection.Intro].LengthInTicks);
        LoopLength = CountSamples(Score.Loop.Sum(part => (long)sections[(int)part].LengthInTicks));
    }

    /// <summary>
    /// Called on the first sample of each beat, before the notes that start with it. It can change the layers, the filter and
    /// the section. When the time is rounded in an unlucky way, this happens in the middle of a render.
    /// </summary>
    public Action? BeatStarted { get; set; }

    /// <summary>How many samples each channel has for the intro.</summary>
    public long IntroLength { get; }

    /// <summary>How many samples each channel has for sections A, B, A and C together.</summary>
    public long LoopLength { get; }

    /// <summary>
    /// Where the next sample is, once <see cref="SectionRenderer.PlayWhatIsDue"/> or a render has begun. After the end it stays
    /// at the last beat.
    /// </summary>
    public SongPosition Position
    {
        get
        {
            (int bar, int beat) = Math.DivRem(CurrentBeat, MusicTime.BeatsPerBar);
            return new SongPosition(kind, bar + 1, beat + 1);
        }
    }

    /// <summary>The place of the chord's first note in the scale, from 0 to 6.</summary>
    /// <remarks>
    /// It follows from the time as in the editor. In the first moment of a bar that can still be the chord before it, because the
    /// time is not exact.
    /// </remarks>
    public int Chord => Section.Chords[Math.Min((int)(Tick / MusicTime.TicksPerBar), Section.Chords.Count - 1)];

    /// <summary>Goes to the start of a section now, also after the end.</summary>
    public void GoTo(SongSection section)
    {
        kind = section;

        // The intro and the break are not in the loop. After them it starts from its beginning.
        nextInLoop = (FindInLoop(section) + 1) % Score.Loop.Count;
        Start(sections[(int)section]);
    }

    /// <summary>Fades a layer in or out.</summary>
    public void SetLayer(SongLayer layer, bool isHeard, bool atOnce)
    {
        Band.SetLayer(layer, isHeard, atOnce);
    }

    /// <summary>Weakens the frequencies above a limit, in hertz.</summary>
    public void SetCutoff(float hertz, bool atOnce)
    {
        Band.SetCutoff(hertz, atOnce);
    }

    protected override SectionEvents? ChooseNextSection()
    {
        if (kind == SongSection.Outro)
        {
            return null;
        }

        kind = Score.Loop[nextInLoop];
        nextInLoop = (nextInLoop + 1) % Score.Loop.Count;
        return sections[(int)kind];
    }

    protected override void OnBeatStarted()
    {
        BeatStarted?.Invoke();
    }

    private static SectionEvents[] CreateSections(SongProject project, Arrangement arrangement)
    {
        return
        [
            .. Enum.GetValues<SongSection>().Select(section => new SectionEvents(arrangement.Score[section], project.Octave)),
        ];
    }

    /// <returns>The first place of the section in the loop, or -1 when it is not part of it.</returns>
    private static int FindInLoop(SongSection section)
    {
        for (int place = 0; place < Score.Loop.Count; place++)
        {
            if (Score.Loop[place] == section)
            {
                return place;
            }
        }

        return -1;
    }

    private long CountSamples(long ticks)
    {
        double seconds = ticks * (double)SecondsPerMinute / (BeatsPerMinute * MusicTime.TicksPerBeat);
        return (long)Math.Round(seconds * SoundMixer.SamplesPerSecond);
    }
}
