using Shvlchck.Audio;
using Shvlchck.Music.Arranging;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Turns a song into samples: the intro once, and then sections A, B, A and C again and again.</summary>
/// <remarks>
/// Every calculation is done in the same order and with the same number types as in the Soundtrack Editor, so that each
/// sample is the same. Do not change either of them.<br/>
/// Rendering makes no garbage. All memory that it needs is taken when it is created.
/// </remarks>
internal sealed class SongRenderer
{
    /// <summary>
    /// The most samples of each channel that are made at once. Notes and beats start a new block, so most are shorter. The
    /// editor uses the same number, and another one would add up the time with other rounding errors.
    /// </summary>
    public const int LongestBlock = 64;

    /// <summary>In ticks. Something that is due this much later happens now, because adding up the time is not exact.</summary>
    private const double TimeTolerance = 1e-6;

    /// <summary>In hertz. It is high enough to change nothing that can be heard.</summary>
    private const float HighestCutoff = 16_000;

    private const int SecondsPerMinute = 60;
    private const int MillisecondsPerMinute = 60_000;

    private readonly SectionEvents intro;
    private readonly SectionEvents[] loop;
    private readonly PartRenderer[] parts;
    private readonly Reverb reverb;
    private readonly Echo echo;
    private readonly Equalizer equalizer;
    private readonly LowPassFilter leftFilter;
    private readonly LowPassFilter rightFilter;
    private readonly float[] reverbSamples = new float[LongestBlock * 2];
    private readonly float[] echoSamples = new float[LongestBlock * 2];
    private readonly double ticksPerSample;

    private SectionEvents section;

    /// <summary>Which section of the loop comes after this one.</summary>
    private int nextInLoop;

    /// <summary>The time since the start of the section.</summary>
    private double tick;

    private int nextEvent;
    private int nextBeat;

    public SongRenderer(SongProject project, Arrangement arrangement)
    {
        double beatsPerMinute = project.BeatsPerMinute * arrangement.TempoScale;
        ticksPerSample = beatsPerMinute * MusicTime.TicksPerBeat / SecondsPerMinute / SoundMixer.SamplesPerSecond;

        Score score = arrangement.Score;
        intro = new SectionEvents(SongSection.Intro, score.Intro, project.Octave);
        loop = [.. Score.Loop.Select(kind => new SectionEvents(kind, score[kind], project.Octave))];
        section = intro;
        IntroLength = CountSamples(intro.LengthInTicks, beatsPerMinute);
        LoopLength = CountSamples(loop.Sum(part => (long)part.LengthInTicks), beatsPerMinute);

        Mixer mixer = project.Mixer;
        parts = [.. SongLayers.All.Select(role => new PartRenderer(role, project.Instruments, mixer))];
        reverb = new Reverb(Math.Clamp(mixer.RoomSize, 0f, 1f));
        echo = new Echo(
            (float)(Math.Clamp(mixer.EchoBeats, 0.125f, 2f) * MillisecondsPerMinute / beatsPerMinute),
            Math.Clamp(mixer.EchoFeedback, 0f, 0.9f));
        equalizer = new Equalizer(mixer.Master);
        leftFilter = new LowPassFilter(Math.Min(HighestCutoff, arrangement.Cutoff));
        rightFilter = new LowPassFilter(Math.Min(HighestCutoff, arrangement.Cutoff));
    }

    /// <summary>How many samples each channel has for the intro.</summary>
    public long IntroLength { get; }

    /// <summary>How many samples each channel has for sections A, B, A and C together.</summary>
    public long LoopLength { get; }

    /// <summary>Where the next sample is, once <see cref="PlayWhatIsDue"/> or a render has begun.</summary>
    /// <remarks>
    /// It follows from the beats that were counted, and not from the time. Adding up the time is not exact, so it can be a
    /// little before a beat that has begun already.
    /// </remarks>
    public SongPosition Position
    {
        get
        {
            (int bar, int beat) = Math.DivRem(Math.Max(0, nextBeat - 1), MusicTime.BeatsPerBar);
            return new SongPosition(section.Kind, bar + 1, beat + 1);
        }
    }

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
            int length = Math.Min(Math.Min(output.Length / 2, LongestBlock), CountSamplesToNextEvent());
            RenderBlock(output[..(length * 2)], layerPeaks);
            tick += length * ticksPerSample;
            output = output[(length * 2)..];
        }
    }

    /// <summary>Starts the notes, the beat and the section that begin with the next sample. Doing it twice changes nothing.</summary>
    public void PlayWhatIsDue()
    {
        while (tick >= section.LengthInTicks - TimeTolerance)
        {
            StartNextSection();
        }

        while (nextEvent < section.Events.Length && section.Events[nextEvent].Tick <= tick + TimeTolerance)
        {
            PlayNextEvent();
        }

        while (tick >= (nextBeat * MusicTime.TicksPerBeat) - TimeTolerance)
        {
            nextBeat++;
        }
    }

    /// <summary>Counts the samples before the next beat. Call <see cref="PlayWhatIsDue"/> first.</summary>
    public int CountSamplesToNextBeat()
    {
        return CountSamplesTo(nextBeat * MusicTime.TicksPerBeat);
    }

    private static long CountSamples(long ticks, double beatsPerMinute)
    {
        double seconds = ticks * (double)SecondsPerMinute / (beatsPerMinute * MusicTime.TicksPerBeat);
        return (long)Math.Round(seconds * SoundMixer.SamplesPerSecond);
    }

    private void StartNextSection()
    {
        while (nextEvent < section.Events.Length)
        {
            PlayNextEvent();
        }

        tick = Math.Max(0, tick - section.LengthInTicks);
        section = loop[nextInLoop];
        nextInLoop = (nextInLoop + 1) % loop.Length;
        nextEvent = 0;
        nextBeat = 0;
    }

    private void PlayNextEvent()
    {
        ref readonly NoteEvent noteEvent = ref section.Events[nextEvent];
        parts[(int)noteEvent.Role].Play(noteEvent);
        nextEvent++;
    }

    /// <summary>Counts up to the next note, beat or section.</summary>
    private int CountSamplesToNextEvent()
    {
        double end = Math.Min(nextBeat * MusicTime.TicksPerBeat, section.LengthInTicks);

        if (nextEvent < section.Events.Length)
        {
            end = Math.Min(end, section.Events[nextEvent].Tick);
        }

        return CountSamplesTo(end);
    }

    private int CountSamplesTo(double end)
    {
        return (int)Math.Max(1, Math.Ceiling(((end - tick) / ticksPerSample) - TimeTolerance));
    }

    private void RenderBlock(Span<float> output, Span<float> layerPeaks)
    {
        Span<float> reverbBlock = reverbSamples.AsSpan(0, output.Length);
        Span<float> echoBlock = echoSamples.AsSpan(0, output.Length);
        output.Clear();
        reverbBlock.Clear();
        echoBlock.Clear();

        for (int index = 0; index < parts.Length; index++)
        {
            float peak = parts[index].AddTo(output, reverbBlock, echoBlock);

            if (!layerPeaks.IsEmpty)
            {
                layerPeaks[index] = MathF.Max(layerPeaks[index], peak);
            }
        }

        echo.Process(echoBlock);
        reverb.Process(reverbBlock);

        for (int index = 0; index < output.Length; index++)
        {
            output[index] += reverbBlock[index] + echoBlock[index];
        }

        equalizer.Process(output);

        for (int index = 0; index < output.Length; index += 2)
        {
            output[index] = RoundOffPeak(leftFilter.Process(output[index]));
            output[index + 1] = RoundOffPeak(rightFilter.Process(output[index + 1]));
        }
    }

    /// <summary>Bends loud samples, so that they get close to 1 but never above it. Cutting them off would crackle.</summary>
    private static float RoundOffPeak(float sample)
    {
        const float LoudestUnchanged = 0.8f;
        const float Room = 1 - LoudestUnchanged;
        float size = MathF.Abs(sample);
        return size <= LoudestUnchanged
            ? sample
            : MathF.CopySign(LoudestUnchanged + (Room * MathF.Tanh((size - LoudestUnchanged) / Room)), sample);
    }
}
