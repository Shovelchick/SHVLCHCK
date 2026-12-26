using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Shvlchck.Music.Tests;

/// <summary>Many samples as one line of text. tools/Shvlchck.SongReferences wrote the same for the editor.</summary>
/// <param name="Checksum">Changes when a single bit of a sample does.</param>
/// <param name="Loudness">The root of the average square of the samples.</param>
internal sealed record SampleSummary(string Checksum, double Loudness)
{
    private const int ValuesPerQuarterSecond = 48_000 / 4 * 2;
    private const int ChecksumLength = 16;

    /// <summary>Nobody hears a smaller difference.</summary>
    private const double LoudnessTolerance = 0.001;

    /// <summary>
    /// Sines and powers can differ in the last bit between systems and processors. The editor made the references on Windows,
    /// so other computers only have to be as loud at every moment.
    /// </summary>
    private static readonly bool IsLikeTheEditorsComputer =
        OperatingSystem.IsWindows() && RuntimeInformation.ProcessArchitecture == Architecture.X64;

    public static SampleSummary Create(ReadOnlySpan<float> samples)
    {
        double sum = 0;

        foreach (float sample in samples)
        {
            sum += (double)sample * sample;
        }

        string checksum = Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(samples)))[..ChecksumLength];
        return new SampleSummary(checksum, Math.Sqrt(sum / samples.Length));
    }

    /// <summary>Reads the checksum and the loudness, with a tab between them.</summary>
    public static SampleSummary Parse(string text)
    {
        string[] values = text.Split('\t');
        return new SampleSummary(values[0], double.Parse(values[1], CultureInfo.InvariantCulture));
    }

    /// <summary>Compares each quarter of a second, so that a failure says when the first difference is heard.</summary>
    public static void AssertAreEqual(string[] expectedLines, float[] samples)
    {
        Assert.Equal(expectedLines.Length, (int)Math.Ceiling(samples.Length / (double)ValuesPerQuarterSecond));

        for (int part = 0; part < expectedLines.Length; part++)
        {
            int start = part * ValuesPerQuarterSecond;
            int length = Math.Min(ValuesPerQuarterSecond, samples.Length - start);
            Parse(expectedLines[part]).AssertIsEqual(samples.AsSpan(start, length), $"{part / 4.0} seconds after the start");
        }
    }

    public void AssertIsEqual(ReadOnlySpan<float> samples, string place)
    {
        SampleSummary actual = Create(samples);
        bool isEqual = IsLikeTheEditorsComputer
            ? actual.Checksum == Checksum
            : Math.Abs(actual.Loudness - Loudness) <= LoudnessTolerance;
        Assert.True(isEqual, $"The sound differs from the editor's {place}. It is {actual}, but the editor has {this}.");
    }
}
