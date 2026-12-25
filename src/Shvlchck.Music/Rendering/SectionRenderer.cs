using Shvlchck.Audio;
using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Rendering;

/// <summary>Plays one section after the other, and starts each beat and each note at the right sample.</summary>
/// <remarks>
/// What belongs to one moment is done in the order of the Soundtrack Editor: a section ends, notes end, the beat begins, and
/// then notes start. So a change on a beat already decides how its first notes sound.
/// </remarks>
internal abstract class SectionRenderer
{
    /// <summary>In ticks. Something that is due this much later happens now, because adding up the time is not exact.</summary>
    private const double TimeTolerance = 1e-6;

    private const int SecondsPerMinute = 60;

    private readonly double ticksPerSample;

    private int nextEvent;
    private int nextBeat;

    /// <param name="band">What plays the notes.</param>
    /// <param name="beatsPerMinute">The tempo.</param>
    /// <param name="firstSection">What is played first, or null when nothing is played yet.</param>
    protected SectionRenderer(Band band, double beatsPerMinute, SectionEvents? firstSection)
    {
        Band = band;
        BeatsPerMinute = beatsPerMinute;
        ticksPerSample = beatsPerMinute * MusicTime.TicksPerBeat / SecondsPerMinute / SoundMixer.SamplesPerSecond;
        Section = firstSection ?? SectionEvents.Empty;
        HasEnded = firstSection is null;
    }

    /// <summary>Whether the last section is over. Echo and reverb may still be heard.</summary>
    public bool HasEnded { get; private set; }

    protected Band Band { get; }

    protected double BeatsPerMinute { get; }

    protected SectionEvents Section { get; private set; }

    /// <summary>The time since the start of the section.</summary>
    protected double Tick { get; private set; }

    /// <summary>The beat that plays, counted from 0 in the section.</summary>
    /// <remarks>
    /// It is counted, and does not follow from the time. Adding up the time is not exact, so it can be a little before a beat
    /// that has begun already.
    /// </remarks>
    protected int CurrentBeat => Math.Max(0, nextBeat - 1);

    /// <summary>Makes the next samples.</summary>
    /// <param name="output">Gets left and right samples in turns, from -1 to 1. What was in it is replaced.</param>
    public void Render(Span<float> output)
    {
        Render(output, []);
    }

    /// <summary>Makes the next samples, and measures the layers.</summary>
    /// <param name="output">Gets left and right samples in turns, from -1 to 1. What was in it is replaced.</param>
    /// <param name="layerPeaks">Gets the size of the loudest sample of each layer, or is empty when nobody needs them.</param>
    public void Render(Span<float> output, Span<float> layerPeaks)
    {
        layerPeaks.Clear();

        while (output.Length > 0)
        {
            PlayWhatIsDue();
            int length = Math.Min(output.Length / SoundMixer.ChannelCount, Band.LongestBlock);

            if (!HasEnded)
            {
                length = Math.Min(length, CountSamplesToNextEvent());
                Tick += length * ticksPerSample;
            }

            int valueCount = length * SoundMixer.ChannelCount;
            Band.Render(output[..valueCount], layerPeaks);
            output = output[valueCount..];
        }
    }

    /// <summary>Starts the notes, the beat and the section that begin with the next sample. Doing it twice changes nothing.</summary>
    public void PlayWhatIsDue()
    {
        while (!HasEnded)
        {
            if (Tick >= Section.LengthInTicks - TimeTolerance)
            {
                EndSection();
            }
            else if (Tick >= (nextBeat * MusicTime.TicksPerBeat) - TimeTolerance)
            {
                StartBeat();
            }
            else if (IsNextEventDue())
            {
                PlayNextEvent();
            }
            else
            {
                return;
            }
        }
    }

    /// <summary>Counts the samples before the next beat. Call <see cref="PlayWhatIsDue"/> first.</summary>
    /// <returns>The number of samples. After the end there is no other beat, so it is the largest number.</returns>
    public int CountSamplesToNextBeat()
    {
        return HasEnded ? int.MaxValue : CountSamplesTo(nextBeat * MusicTime.TicksPerBeat);
    }

    /// <summary>Goes to the start of a section, whose first beat begins now. Notes that are heard fade out.</summary>
    protected void Start(SectionEvents section)
    {
        Band.EndAllNotes();
        Section = section;
        Tick = 0;
        nextEvent = 0;
        nextBeat = 1;
        HasEnded = false;
    }

    /// <summary>Decides what comes after this section, or null when it is the last one.</summary>
    protected abstract SectionEvents? ChooseNextSection();

    /// <summary>Called when a beat has begun, before the notes that start with it.</summary>
    protected virtual void OnBeatStarted()
    {
    }

    private void EndSection()
    {
        while (nextEvent < Section.Events.Length)
        {
            PlayNextEvent();
        }

        SectionEvents? following = ChooseNextSection();

        if (following is null)
        {
            HasEnded = true;
            return;
        }

        Tick = Math.Max(0, Tick - Section.LengthInTicks);
        Section = following;
        nextEvent = 0;
        nextBeat = 0;
    }

    private void StartBeat()
    {
        while (IsNextEventDue() && !Section.Events[nextEvent].IsStart)
        {
            PlayNextEvent();
        }

        nextBeat++;
        OnBeatStarted();
    }

    private bool IsNextEventDue()
    {
        return nextEvent < Section.Events.Length && Section.Events[nextEvent].Tick <= Tick + TimeTolerance;
    }

    private void PlayNextEvent()
    {
        Band.Play(Section.Events[nextEvent]);
        nextEvent++;
    }

    /// <summary>Counts up to the next note, beat or section.</summary>
    private int CountSamplesToNextEvent()
    {
        double end = Math.Min(nextBeat * MusicTime.TicksPerBeat, Section.LengthInTicks);

        if (nextEvent < Section.Events.Length)
        {
            end = Math.Min(end, Section.Events[nextEvent].Tick);
        }

        return CountSamplesTo(end);
    }

    private int CountSamplesTo(double end)
    {
        return (int)Math.Max(1, Math.Ceiling(((end - Tick) / ticksPerSample) - TimeTolerance));
    }
}
