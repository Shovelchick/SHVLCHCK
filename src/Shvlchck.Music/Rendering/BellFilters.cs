using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Works out the five filters behind an equalizer. Each makes frequencies around its own louder or quieter.</summary>
/// <remarks>
/// The filters are so wide that they overlap. To get exactly what the equalizer says at its five frequencies, each filter is
/// set a little higher or lower than that. The formulas of a single filter are those of Robert Bristow-Johnson's public
/// "Audio EQ Cookbook".
/// </remarks>
internal static class BellFilters
{
    private const int Count = EqualizerBands.Count;
    private const int MostAttempts = 12;

    /// <summary>In decibels. Nobody hears a smaller mistake.</summary>
    private const double GoodEnough = 0.005;

    /// <summary>In decibels.</summary>
    private const double StrongestGain = 24;

    /// <summary>How narrow the filters are.</summary>
    private const double Sharpness = 0.7;

    /// <summary>In hertz, in the order of <see cref="EqualizerBands"/>.</summary>
    private static readonly float[] Frequencies = [80, 300, 1000, 3500, 10_000];

    /// <summary>How much each filter has to change for one decibel more at each of the frequencies.</summary>
    private static readonly double[,] NeededChanges = Invert(MeasureOverlaps());

    /// <summary>Gives the gain of each filter, in decibels, that makes the equalizer do what its settings say.</summary>
    public static double[] FindGains(EqualizerBands wanted)
    {
        double[] gains = new double[Count];

        if (wanted.IsFlat)
        {
            return gains;
        }

        double[] differences = new double[Count];

        for (int attempt = 0; attempt < MostAttempts; attempt++)
        {
            double largestDifference = 0;

            for (int band = 0; band < Count; band++)
            {
                differences[band] = wanted[band] - MeasureAll(gains, Frequencies[band]);
                largestDifference = Math.Max(largestDifference, Math.Abs(differences[band]));
            }

            if (largestDifference < GoodEnough)
            {
                break;
            }

            Correct(gains, differences);
        }

        return gains;
    }

    /// <summary>Gives the numbers for one filter.</summary>
    public static BellFactors GetFactors(int band, double decibels)
    {
        double amplitude = Math.Pow(10, Math.Clamp(decibels, -StrongestGain, StrongestGain) / 40);
        double angle = 2 * Math.PI * Frequencies[band] / SoundMixer.SamplesPerSecond;
        (double sine, double cosine) = Math.SinCos(angle);
        double alpha = sine / (2 * Sharpness);
        double scale = 1 + (alpha / amplitude);
        return new BellFactors(
            Input: (1 + (alpha * amplitude)) / scale,
            LastInput: -2 * cosine / scale,
            OlderInput: (1 - (alpha * amplitude)) / scale,
            LastOutput: -2 * cosine / scale,
            OlderOutput: (1 - (alpha / amplitude)) / scale);
    }

    private static void Correct(double[] gains, double[] differences)
    {
        for (int band = 0; band < Count; band++)
        {
            double change = 0;

            for (int other = 0; other < Count; other++)
            {
                change += NeededChanges[band, other] * differences[other];
            }

            gains[band] = Math.Clamp(gains[band] + change, -StrongestGain, StrongestGain);
        }
    }

    /// <summary>Gives how many decibels all filters together add at a frequency.</summary>
    private static double MeasureAll(double[] gains, double frequency)
    {
        double sum = 0;

        for (int band = 0; band < Count; band++)
        {
            sum += Measure(band, gains[band], frequency);
        }

        return sum;
    }

    /// <summary>Gives how many decibels one filter adds at a frequency.</summary>
    private static double Measure(int band, double decibels, double frequency)
    {
        const double Silence = 1e-9;

        if (decibels == 0)
        {
            return 0;
        }

        double angle = 2 * Math.PI * frequency / SoundMixer.SamplesPerSecond;
        Complex last = Complex.FromPolarCoordinates(1, -angle);
        Complex older = last * last;
        BellFactors factors = GetFactors(band, decibels);
        Complex response = (factors.Input + (factors.LastInput * last) + (factors.OlderInput * older))
            / (1 + (factors.LastOutput * last) + (factors.OlderOutput * older));
        return 20 * Math.Log10(Math.Max(response.Magnitude, Silence));
    }

    /// <summary>Measures what one decibel in each filter does at each of the frequencies.</summary>
    private static double[,] MeasureOverlaps()
    {
        double[,] overlaps = new double[Count, Count];

        for (int row = 0; row < Count; row++)
        {
            for (int band = 0; band < Count; band++)
            {
                overlaps[row, band] = Measure(band, decibels: 1, Frequencies[row]);
            }
        }

        return overlaps;
    }

    /// <summary>
    /// Inverts a matrix with the Gauss-Jordan method: it turns the left half into ones on the diagonal, and the right half
    /// becomes the result.
    /// </summary>
    private static double[,] Invert(double[,] matrix)
    {
        double[,] rows = new double[Count, 2 * Count];

        for (int row = 0; row < Count; row++)
        {
            for (int column = 0; column < Count; column++)
            {
                rows[row, column] = matrix[row, column];
            }

            rows[row, Count + row] = 1;
        }

        for (int column = 0; column < Count; column++)
        {
            SwapRows(rows, column, FindRowWithLargest(rows, column));
            DivideRow(rows, column, rows[column, column]);

            for (int row = 0; row < Count; row++)
            {
                if (row != column)
                {
                    SubtractRow(rows, row, column, rows[row, column]);
                }
            }
        }

        return CopyRightHalf(rows);
    }

    private static int FindRowWithLargest(double[,] rows, int column)
    {
        int largest = column;

        for (int row = column + 1; row < Count; row++)
        {
            if (Math.Abs(rows[row, column]) > Math.Abs(rows[largest, column]))
            {
                largest = row;
            }
        }

        return largest;
    }

    private static void SwapRows(double[,] rows, int first, int second)
    {
        for (int column = 0; column < 2 * Count; column++)
        {
            (rows[first, column], rows[second, column]) = (rows[second, column], rows[first, column]);
        }
    }

    private static void DivideRow(double[,] rows, int row, double divisor)
    {
        for (int column = 0; column < 2 * Count; column++)
        {
            rows[row, column] /= divisor;
        }
    }

    private static void SubtractRow(double[,] rows, int row, int subtracted, double factor)
    {
        for (int column = 0; column < 2 * Count; column++)
        {
            rows[row, column] -= factor * rows[subtracted, column];
        }
    }

    private static double[,] CopyRightHalf(double[,] rows)
    {
        double[,] result = new double[Count, Count];

        for (int row = 0; row < Count; row++)
        {
            for (int column = 0; column < Count; column++)
            {
                result[row, column] = rows[row, Count + column];
            }
        }

        return result;
    }
}

/// <summary>What a filter multiplies its last inputs and outputs with.</summary>
internal readonly record struct BellFactors(
    double Input, double LastInput, double OlderInput, double LastOutput, double OlderOutput);
