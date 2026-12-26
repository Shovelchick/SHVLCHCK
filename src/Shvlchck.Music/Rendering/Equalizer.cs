using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Makes some frequencies of a sound louder and others quieter.</summary>
internal sealed class Equalizer
{
    /// <summary>In decibels. A filter that does less is left out.</summary>
    private const double SmallestGain = 0.01;

    private readonly BellFilter[] left;
    private readonly BellFilter[] right;

    public Equalizer(EqualizerBands bands)
    {
        double[] gains = BellFilters.FindGains(bands);
        BellFactors[] factors =
        [
            .. Enumerable.Range(0, gains.Length)
                .Where(band => Math.Abs(gains[band]) > SmallestGain)
                .Select(band => BellFilters.GetFactors(band, gains[band])),
        ];
        left = [.. factors.Select(filter => new BellFilter(filter))];
        right = [.. factors.Select(filter => new BellFilter(filter))];
    }

    /// <summary>Changes left and right samples, which are in turns.</summary>
    public void Process(Span<float> stereo)
    {
        for (int band = 0; band < left.Length; band++)
        {
            BellFilter leftFilter = left[band];
            BellFilter rightFilter = right[band];

            for (int index = 0; index < stereo.Length; index += 2)
            {
                stereo[index] = leftFilter.Process(stereo[index]);
                stereo[index + 1] = rightFilter.Process(stereo[index + 1]);
            }
        }
    }

    /// <summary>Changes the frequencies around one of the bands, for one channel.</summary>
    private sealed class BellFilter(BellFactors factors)
    {
        /// <summary>What the inputs and outputs so far add to the next output.</summary>
        private double next;

        /// <summary>What they add to the output after it.</summary>
        private double afterNext;

        public float Process(float input)
        {
            double output = (factors.Input * input) + next;
            next = (factors.LastInput * input) - (factors.LastOutput * output) + afterNext;
            afterNext = (factors.OlderInput * input) - (factors.OlderOutput * output);
            return (float)output;
        }
    }
}
