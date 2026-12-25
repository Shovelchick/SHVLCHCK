using Shvlchck.Audio;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>All parts of a song together, with the effects that they share. It plays the notes that it is given.</summary>
/// <remarks>
/// Every calculation is done in the same order and with the same number types as in the Soundtrack Editor, so that each
/// sample is the same. Do not change either of them.<br/>
/// Rendering makes no garbage. All memory that it needs is taken when it is created.
/// </remarks>
internal sealed class Band
{
    /// <summary>
    /// The most samples of each channel that are made at once. Notes and beats start a new block, so most are shorter. The
    /// editor uses the same number, and another one would add up the time with other rounding errors.
    /// </summary>
    public const int LongestBlock = 64;

    /// <summary>In hertz. It is high enough to change nothing that can be heard.</summary>
    private const float HighestCutoff = 16_000;

    /// <summary>In hertz. The cutoff jumps the last bit, because it would only ever get closer to its target.</summary>
    private const float SmallestCutoffMove = 5;

    /// <summary>In samples. How long the cutoff would take if nothing came closer in the meantime.</summary>
    private const float CutoffGlide = 0.08f * SoundMixer.SamplesPerSecond;

    private const int MillisecondsPerMinute = 60_000;

    private readonly PartRenderer[] parts;
    private readonly Reverb reverb;
    private readonly Echo echo;
    private readonly Equalizer equalizer;
    private readonly LowPassFilter leftFilter;
    private readonly LowPassFilter rightFilter;
    private readonly float[] reverbSamples = new float[LongestBlock * SoundMixer.ChannelCount];
    private readonly float[] echoSamples = new float[LongestBlock * SoundMixer.ChannelCount];

    /// <summary>What the mood of the song allows, whatever a state asks for.</summary>
    private readonly float songCutoff;

    private float cutoff;
    private float targetCutoff;

    /// <param name="project">The song, for the instruments and the mixer.</param>
    /// <param name="songCutoff">Frequencies above this one are always weakened, in hertz.</param>
    /// <param name="beatsPerMinute">The tempo, which decides how fast the echo comes.</param>
    public Band(SongProject project, float songCutoff, double beatsPerMinute)
    {
        this.songCutoff = songCutoff;
        Mixer mixer = project.Mixer;
        parts = [.. SongLayers.All.Select(role => new PartRenderer(role, project.Instruments, mixer))];
        reverb = new Reverb(Math.Clamp(mixer.RoomSize, 0f, 1f));
        echo = new Echo(
            (float)(Math.Clamp(mixer.EchoBeats, 0.125f, 2f) * MillisecondsPerMinute / beatsPerMinute),
            Math.Clamp(mixer.EchoFeedback, 0f, 0.9f));
        equalizer = new Equalizer(mixer.Master);
        cutoff = Math.Min(HighestCutoff, songCutoff);
        targetCutoff = cutoff;
        leftFilter = new LowPassFilter(cutoff);
        rightFilter = new LowPassFilter(cutoff);
    }

    /// <summary>Starts or ends a note.</summary>
    public void Play(in NoteEvent noteEvent)
    {
        parts[(int)noteEvent.Role].Play(noteEvent);
    }

    /// <summary>Lets every note fade out.</summary>
    public void EndAllNotes()
    {
        foreach (PartRenderer part in parts)
        {
            part.EndAllNotes();
        }
    }

    /// <summary>Fades a layer in or out.</summary>
    /// <param name="layer">The layer.</param>
    /// <param name="isHeard">Whether it is heard from now on.</param>
    /// <param name="atOnce">Whether to leave out the fading.</param>
    public void SetLayer(SongLayer layer, bool isHeard, bool atOnce)
    {
        parts[(int)layer].SetHeard(isHeard, atOnce);
    }

    /// <summary>Weakens the frequencies above a limit. The mood of the song can keep it lower.</summary>
    /// <param name="hertz">The limit.</param>
    /// <param name="atOnce">Whether to jump there instead of gliding.</param>
    public void SetCutoff(float hertz, bool atOnce)
    {
        targetCutoff = Math.Min(hertz, songCutoff);

        if (atOnce)
        {
            ApplyCutoff(targetCutoff);
        }
    }

    /// <summary>Makes the next samples, at most <see cref="LongestBlock"/> of each channel.</summary>
    /// <param name="output">Gets left and right samples in turns, from -1 to 1. What was in it is replaced.</param>
    /// <param name="layerPeaks">
    /// Each value is raised to the size of the loudest sample of its layer. It can be empty when nobody needs them.
    /// </param>
    public void Render(Span<float> output, Span<float> layerPeaks)
    {
        Span<float> reverbBlock = reverbSamples.AsSpan(0, output.Length);
        Span<float> echoBlock = echoSamples.AsSpan(0, output.Length);
        output.Clear();
        reverbBlock.Clear();
        echoBlock.Clear();
        AddParts(output, reverbBlock, echoBlock, layerPeaks);

        echo.Process(echoBlock);
        reverb.Process(reverbBlock);

        for (int index = 0; index < output.Length; index++)
        {
            output[index] += reverbBlock[index] + echoBlock[index];
        }

        equalizer.Process(output);
        MoveCutoff(output.Length / SoundMixer.ChannelCount);

        for (int index = 0; index < output.Length; index += 2)
        {
            output[index] = RoundOffPeak(leftFilter.Process(output[index]));
            output[index + 1] = RoundOffPeak(rightFilter.Process(output[index + 1]));
        }
    }

    private void AddParts(Span<float> output, Span<float> reverbBlock, Span<float> echoBlock, Span<float> layerPeaks)
    {
        for (int index = 0; index < parts.Length; index++)
        {
            float peak = parts[index].AddTo(output, reverbBlock, echoBlock);

            if (!layerPeaks.IsEmpty)
            {
                layerPeaks[index] = MathF.Max(layerPeaks[index], peak);
            }
        }
    }

    /// <summary>Brings the cutoff closer to its target. Each block takes the same share of the way, as hearing does.</summary>
    private void MoveCutoff(int blockLength)
    {
        if (cutoff == targetCutoff)
        {
            return;
        }

        float next = cutoff * MathF.Pow(targetCutoff / cutoff, Math.Min(1f, blockLength / CutoffGlide));
        ApplyCutoff(MathF.Abs(next - targetCutoff) < SmallestCutoffMove ? targetCutoff : next);
    }

    private void ApplyCutoff(float hertz)
    {
        cutoff = hertz;
        leftFilter.SetCutoff(hertz);
        rightFilter.SetCutoff(hertz);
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
