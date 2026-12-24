using Shvlchck.Core;

namespace Shvlchck.Cli.Sounds;

/// <summary>Makes the samples of one tone, or of one note in a row.</summary>
/// <remarks>
/// It only adds, multiplies and divides. Functions such as Math.Sin give slightly different results on Windows and on a Mac, and
/// the same description must give the same file everywhere.
/// </remarks>
internal static class ToneMaker
{
    private const double FullTurn = 2d * Math.PI;

    /// <summary>With this many parts, the sine is exact to more than eight digits.</summary>
    private const int LastSineNumber = 12;

    /// <param name="tone">What it sounds like.</param>
    /// <param name="startPitch">How high it is at its start.</param>
    /// <param name="endPitch">How high it is at its end.</param>
    /// <param name="isSeamless">Whether its end must fit exactly to its beginning.</param>
    /// <param name="seed">What the random numbers of a noise follow from.</param>
    /// <returns>The samples. Without fades the largest is about 1.</returns>
    public static double[] Make(ToneDescription tone, double startPitch, double endPitch, bool isSeamless, int seed)
    {
        double[] samples = new double[Math.Max(1, SoundMaker.CountSamples(tone.Seconds))];

        if (tone.Kind == ToneKind.Noise)
        {
            FillWithNoise(samples, startPitch, endPitch, isSeamless, seed);
        }
        else
        {
            FillWithWave(samples, tone.Kind, startPitch, endPitch, isSeamless);
        }

        Fade(samples, SoundMaker.CountSamples(tone.FadeIn ?? 0d), SoundMaker.CountSamples(tone.FadeOut ?? 0d));
        return samples;
    }

    private static void FillWithWave(double[] samples, ToneKind kind, double startPitch, double endPitch, bool isSeamless)
    {
        // How far the wave is, where 1 is one whole vibration.
        double turn = 0d;

        for (int index = 0; index < samples.Length; index++)
        {
            samples[index] = GetWave(kind, turn);
            double turnPerSample = isSeamless
                ? GetSeamlessTurnPerSample(startPitch, samples.Length)
                : GetPitch(startPitch, endPitch, index, samples.Length) / SoundMaker.SamplesPerSecond;
            turn += turnPerSample;
            turn -= Math.Floor(turn);
        }
    }

    /// <summary>Only a whole number of vibrations ends where it began, so the pitch changes a tiny bit.</summary>
    private static double GetSeamlessTurnPerSample(double pitch, int length)
    {
        double vibrations = Math.Max(1d, Math.Round(pitch * length / SoundMaker.SamplesPerSecond));
        return vibrations / length;
    }

    private static double GetWave(ToneKind kind, double turn)
    {
        return kind switch
        {
            ToneKind.Sine => GetSine(turn),
            ToneKind.Triangle => 1d - (4d * Math.Abs(((turn + 0.25d) % 1d) - 0.5d)),
            ToneKind.Square => turn < 0.5d ? 1d : -1d,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "This kind of tone is not a wave."),
        };
    }

    /// <summary>Adds up the first parts of the row that the sine is made of. They are exact enough for a sound.</summary>
    /// <param name="turn">From 0 to 1, where 1 is one whole vibration.</param>
    internal static double GetSine(double turn)
    {
        // Near zero few parts are enough, so the turn is folded into the quarter before or after it.
        double folded = turn switch
        {
            < 0.25d => turn,
            < 0.75d => 0.5d - turn,
            _ => turn - 1d,
        };
        double angle = folded * FullTurn;
        double square = angle * angle;
        double part = angle;
        double sum = angle;

        // Each part follows from the one before it: x, then -x³/(2·3), then x⁵/(2·3·4·5) and so on.
        for (int number = 2; number <= LastSineNumber; number += 2)
        {
            part *= -square / (number * (number + 1));
            sum += part;
        }

        return sum;
    }

    /// <summary>Takes random samples and smooths them. The more they are smoothed, the lower the noise sounds.</summary>
    private static void FillWithNoise(double[] samples, double startPitch, double endPitch, bool isSeamless, int seed)
    {
        RandomNumbers random = new(seed);
        double[] roughSamples = [.. samples.Select(_ => (double)random.NextFloat(-1f, 1f))];
        double once = 0d;
        double twice = 0d;

        // The smoothing remembers what came before. Going around once more makes the beginning follow from the end.
        int rounds = isSeamless ? 2 : 1;

        for (int index = 0; index < samples.Length * rounds; index++)
        {
            int place = index % samples.Length;
            double angle = FullTurn * GetPitch(startPitch, endPitch, place, samples.Length) / SoundMaker.SamplesPerSecond;
            double share = angle / (1d + angle);
            once += (roughSamples[place] - once) * share;
            twice += (once - twice) * share;
            samples[place] = twice;
        }

        MakeAsLoudAsPossible(samples);
    }

    private static double GetPitch(double startPitch, double endPitch, int index, int length)
    {
        return startPitch + ((endPitch - startPitch) * index / length);
    }

    /// <summary>Smooth noise is much quieter than rough noise, but the volume in a description should mean the same for both.</summary>
    private static void MakeAsLoudAsPossible(double[] samples)
    {
        double loudest = samples.Max(Math.Abs);

        for (int index = 0; index < samples.Length; index++)
        {
            samples[index] /= loudest;
        }
    }

    private static void Fade(double[] samples, int fadeInLength, int fadeOutLength)
    {
        for (int index = 0; index < samples.Length; index++)
        {
            double rise = index < fadeInLength ? (double)index / fadeInLength : 1d;
            int samplesLeft = samples.Length - 1 - index;
            double fall = samplesLeft < fadeOutLength ? (double)samplesLeft / fadeOutLength : 1d;
            samples[index] *= rise * fall * fall;
        }
    }
}
