using Shvlchck.Audio;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Plays the notes of a drum part. The pitch of a note chooses the drum, as in MIDI.</summary>
internal sealed class DrumMachine(DrumKit kit) : Instrument
{
    private const int Kick = 36;
    private const int Snare = 38;
    private const int Tom = 45;
    private const int OpenHat = 46;

    /// <summary>A quieter drum is over.</summary>
    private const double Silence = 0.001;

    /// <summary>In seconds. A drum that has only just started is quiet too, but not over.</summary>
    private const double ShortestTime = 0.005;

    /// <summary>In samples. Without it, every drum would start with a click.</summary>
    private const double FadeInLength = 24;

    private readonly bool isElectronic = kit == DrumKit.Electronic;

    protected override void AddVoice(ref Voice voice, Span<float> stereo)
    {
        for (int index = 0; index < stereo.Length && voice.IsActive; index += 2)
        {
            stereo[index] += GetNextSample(ref voice);
            voice.Age++;
        }
    }

    private float GetNextSample(ref Voice voice)
    {
        double time = (double)voice.Age / SoundMixer.SamplesPerSecond;
        ChangeNoise(ref voice);
        DrumSample drum = voice.Pitch switch
        {
            Kick => GetKick(ref voice, time),
            Snare => GetSnare(ref voice),
            Tom => GetTom(ref voice, time),
            OpenHat => new DrumSample(voice.Noise, FadeTime: 0.12, Loudness: 0.10),
            _ => new DrumSample(voice.Noise, FadeTime: 0.02, Loudness: 0.13),
        };

        double level = Math.Exp(-time / drum.FadeTime) * Math.Min(1, voice.Age / FadeInLength);
        voice.IsActive = level >= Silence || time <= ShortestTime;
        return (float)(drum.Height * level * voice.Volume * drum.Loudness);
    }

    /// <summary>
    /// Makes the noise jump up or down, which it does as if by chance. Old game consoles could not do that for every sample,
    /// and it sounds more like them when it happens less often.
    /// </summary>
    private void ChangeNoise(ref Voice voice)
    {
        const int SamplesPerChange = 3;

        if (isElectronic || voice.Age % SamplesPerChange == 0)
        {
            uint newBit = (voice.NoiseBits ^ (voice.NoiseBits >> 1)) & 1;
            voice.NoiseBits = (voice.NoiseBits >> 1) | (newBit << 14);
            voice.Noise = (voice.NoiseBits & 1) == 0 ? 1 : -1;
        }
    }

    /// <summary>A tone that quickly gets lower.</summary>
    private DrumSample GetKick(ref Voice voice, double time)
    {
        if (isElectronic)
        {
            voice.Phase += (45 + (140 * Math.Exp(-time * 45))) / SoundMixer.SamplesPerSecond;
            return new DrumSample(Math.Sin(Math.Tau * voice.Phase), FadeTime: 0.16, Loudness: 0.7);
        }

        voice.Phase += (50 + (110 * Math.Exp(-time * 30))) / SoundMixer.SamplesPerSecond;
        return new DrumSample(Waves.GetTriangle(voice.Phase), FadeTime: 0.09, Loudness: 0.6);
    }

    /// <summary>Noise with a tone below it.</summary>
    private DrumSample GetSnare(ref Voice voice)
    {
        voice.Phase += 190.0 / SoundMixer.SamplesPerSecond;
        double tone = Waves.GetTriangle(voice.Phase);
        return isElectronic
            ? new DrumSample((voice.Noise * 0.85) + (tone * 0.15), FadeTime: 0.11, Loudness: 0.24)
            : new DrumSample((voice.Noise * 0.7) + (tone * 0.3), FadeTime: 0.07, Loudness: 0.28);
    }

    /// <summary>A tone that gets a little lower.</summary>
    private static DrumSample GetTom(ref Voice voice, double time)
    {
        voice.Phase += (90 + (60 * Math.Exp(-time * 18))) / SoundMixer.SamplesPerSecond;
        return new DrumSample(Waves.GetTriangle(voice.Phase), FadeTime: 0.11, Loudness: 0.36);
    }

    /// <param name="Height">The place in the sound wave, from -1 to 1.</param>
    /// <param name="FadeTime">How long this drum takes to get about three times as quiet, in seconds.</param>
    /// <param name="Loudness">How loud this drum is, from 0 to 1.</param>
    private readonly record struct DrumSample(double Height, double FadeTime, double Loudness);
}
