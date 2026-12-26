using System.Buffers.Binary;
using Shvlchck.Audio;

namespace Shvlchck.Cli.Sounds;

/// <summary>Writes WAV files with 16 bits for each sample.</summary>
internal static class WavWriter
{
    private const int HeaderLength = 44;
    private const int FormatLength = 16;
    private const ushort WholeNumbers = 1;

    /// <summary>The chunk with the loop, with its own header of 8 bytes. It describes a sampler, which is mostly unknown.</summary>
    private const int LoopChunkLength = 68;

    private const int MiddleC = 60;
    private const int NanosecondsPerSecond = 1_000_000_000;

    /// <summary>Writes a sound with one channel, at the rate of <see cref="SoundMaker"/>.</summary>
    /// <param name="samples">The samples, from -1 to 1.</param>
    /// <returns>The contents of the file.</returns>
    public static byte[] Write(double[] samples)
    {
        short[] wholeSamples = Array.ConvertAll(samples, sample => (short)Math.Round(sample * short.MaxValue));
        return Write(wholeSamples, channelCount: 1, SoundMaker.SamplesPerSecond);
    }

    /// <param name="samples">The samples. Those of all channels that belong to one moment are next to each other.</param>
    /// <param name="channelCount">1, or 2 for left and right.</param>
    /// <param name="samplesPerSecond">How many samples of each channel are played in a second.</param>
    /// <param name="loop">The part to repeat, if the file should name one.</param>
    /// <returns>The contents of the file.</returns>
    public static byte[] Write(ReadOnlySpan<short> samples, int channelCount, int samplesPerSecond, LoopRange? loop = null)
    {
        int dataLength = samples.Length * sizeof(short);
        byte[] file = new byte[HeaderLength + dataLength + (loop is null ? 0 : LoopChunkLength)];
        WriteHeader(file, dataLength, channelCount, samplesPerSecond);
        Span<byte> data = file.AsSpan(HeaderLength, dataLength);

        for (int index = 0; index < samples.Length; index++)
        {
            BinaryPrimitives.WriteInt16LittleEndian(data[(index * sizeof(short))..], samples[index]);
        }

        if (loop is LoopRange range)
        {
            WriteLoop(file.AsSpan(HeaderLength + dataLength), range, samplesPerSecond);
        }

        return file;
    }

    private static void WriteHeader(Span<byte> file, int dataLength, int channelCount, int samplesPerSecond)
    {
        int bytesPerMoment = channelCount * sizeof(short);
        "RIFF"u8.CopyTo(file);
        BinaryPrimitives.WriteInt32LittleEndian(file[4..], file.Length - 8);
        "WAVEfmt "u8.CopyTo(file[8..]);
        BinaryPrimitives.WriteInt32LittleEndian(file[16..], FormatLength);
        BinaryPrimitives.WriteUInt16LittleEndian(file[20..], WholeNumbers);
        BinaryPrimitives.WriteUInt16LittleEndian(file[22..], (ushort)channelCount);
        BinaryPrimitives.WriteInt32LittleEndian(file[24..], samplesPerSecond);
        BinaryPrimitives.WriteInt32LittleEndian(file[28..], samplesPerSecond * bytesPerMoment);
        BinaryPrimitives.WriteUInt16LittleEndian(file[32..], (ushort)bytesPerMoment);
        BinaryPrimitives.WriteUInt16LittleEndian(file[34..], 8 * sizeof(short));
        "data"u8.CopyTo(file[36..]);
        BinaryPrimitives.WriteInt32LittleEndian(file[40..], dataLength);
    }

    /// <summary>Everything that is not written stays 0, which stands for unknown or for the usual.</summary>
    private static void WriteLoop(Span<byte> chunk, LoopRange loop, int samplesPerSecond)
    {
        const int LoopCount = 1;
        "smpl"u8.CopyTo(chunk);
        BinaryPrimitives.WriteInt32LittleEndian(chunk[4..], LoopChunkLength - 8);
        BinaryPrimitives.WriteInt32LittleEndian(chunk[16..], NanosecondsPerSecond / samplesPerSecond);
        BinaryPrimitives.WriteInt32LittleEndian(chunk[20..], MiddleC);
        BinaryPrimitives.WriteInt32LittleEndian(chunk[36..], LoopCount);
        BinaryPrimitives.WriteInt32LittleEndian(chunk[52..], loop.Start);

        // The file names the last sample that belongs to the loop.
        BinaryPrimitives.WriteInt32LittleEndian(chunk[56..], loop.End - 1);
    }
}
