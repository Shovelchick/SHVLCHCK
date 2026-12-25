using Shvlchck.Audio;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Plays the notes of a pitched part.</summary>
internal sealed class Synth : Instrument
{
    /// <summary>The A above the middle C.</summary>
    private const int ConcertPitch = 69;

    private const double ConcertPitchFrequency = 440;

    private readonly SynthVoice settings;
    private readonly bool hasSecondWave;
    private readonly double secondWaveSpeed;
    private readonly float filterStrength;
    private readonly float distortion;
    private float filteredSample;

    public Synth(SynthVoice settings)
    {
        this.settings = settings;
        hasSecondWave = settings.Detune > 0;
        secondWaveSpeed = Math.Pow(2, settings.Detune / 1200.0);
        filterStrength = settings.Cutoff > 0 ? 1 - MathF.Exp(-MathF.Tau * settings.Cutoff / SoundMixer.SamplesPerSecond) : 1;
        distortion = 1 + (8 * settings.Drive);
    }

    protected override void AddVoice(ref Voice voice, Span<float> stereo)
    {
        double speed = ConcertPitchFrequency * Math.Pow(2, (voice.Pitch - ConcertPitch) / 12.0) / SoundMixer.SamplesPerSecond;
        double secondSpeed = speed * secondWaveSpeed;

        for (int index = 0; index < stereo.Length && ChangeLevel(ref voice); index += 2)
        {
            double wave = GetNextHeight(ref voice.Phase, speed);

            if (hasSecondWave)
            {
                wave = (wave + GetNextHeight(ref voice.SecondPhase, secondSpeed)) * 0.7;
            }

            stereo[index] += (float)(wave * voice.Level * voice.Volume * settings.Level);
            voice.Age++;
        }
    }

    /// <summary>Weakens the high frequencies, and bends loud samples so that they sound rougher.</summary>
    protected override float Finish(float sample)
    {
        if (filterStrength < 1)
        {
            filteredSample += filterStrength * (sample - filteredSample);
            sample = filteredSample;
        }

        return settings.Drive > 0 ? MathF.Tanh(sample * distortion) / MathF.Sqrt(distortion) : sample;
    }

    /// <summary>Lets the level of a note rise, fall and fade out. Returns false when the note is over.</summary>
    private bool ChangeLevel(ref Voice voice)
    {
        float attackLength = settings.Attack * SoundMixer.SamplesPerSecond;

        if (voice.IsEnding)
        {
            voice.Level -= 1.0 / (settings.Release * SoundMixer.SamplesPerSecond);
            voice.IsActive = voice.Level > 0;
        }
        else if (voice.Age < attackLength)
        {
            voice.Level = voice.Age / attackLength;
        }
        else
        {
            voice.Level += (settings.Sustain - voice.Level) / (settings.Decay * SoundMixer.SamplesPerSecond);
        }

        return voice.IsActive;
    }

    private double GetNextHeight(ref double phase, double speed)
    {
        phase += speed;

        if (phase >= 1)
        {
            phase -= 1;
        }

        return settings.Wave switch
        {
            Wave.Triangle => Waves.GetTriangle(phase),
            Wave.Saw => (2 * phase) - 1 - SmoothJump(phase, speed),
            _ => GetPulse(phase, speed),
        };
    }

    private double GetPulse(double phase, double speed)
    {
        double duty = settings.Duty;
        double wave = phase < duty ? 1.0 : -1.0;
        wave += SmoothJump(phase, speed) - SmoothJump((phase - duty + 1) % 1, speed);

        // A wave that is up for longer than it is down would be above the middle.
        return wave - ((2 * duty) - 1);
    }

    /// <summary>Gives what makes the jump of a wave at phase 0 less sudden. Without it, high notes would whistle.</summary>
    private static double SmoothJump(double phase, double speed)
    {
        if (phase < speed)
        {
            double place = phase / speed;
            return place + place - (place * place) - 1;
        }

        if (phase > 1 - speed)
        {
            double place = (phase - 1) / speed;
            return (place * place) + place + place + 1;
        }

        return 0;
    }
}
