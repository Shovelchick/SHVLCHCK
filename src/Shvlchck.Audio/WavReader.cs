using System.Buffers.Binary;
using Shvlchck.Core;

namespace Shvlchck.Audio;

/// <summary>Reads WAV files. They consist of chunks, which each have a name of four letters and a length.</summary>
internal static class WavReader
{
    private const int FileHeaderLength = 12;
    private const int ChunkHeaderLength = 8;
    private const int ShortestFormatLength = 16;

    /// <summary>In an extended format, the real kind of samples is at this place in the chunk.</summary>
    private const int ExtendedKindPlace = 24;

    private const int LowestSamplesPerSecond = 1_000;
    private const int HighestSamplesPerSecond = 384_000;

    public static Sound Read(ReadOnlySpan<byte> wav, string name)
    {
        if (wav.Length < FileHeaderLength || !wav.StartsWith("RIFF"u8) || !wav[8..].StartsWith("WAVE"u8))
        {
            throw CreateError(name, "It is not a WAV file. Changing a file's name does not turn it into one.");
        }

        WavFormat format = ReadFormat(FindChunk(wav, "fmt "u8, name), name);
        ReadOnlySpan<byte> data = FindChunk(wav, "data"u8, name);
        int frameLength = format.BytesPerSample * format.ChannelCount;

        if (data.Length < frameLength)
        {
            throw CreateError(name, "It has no sound in it.");
        }

        // Some programs leave an unfinished sample at the end.
        float[] samples = ReadSamples(data[..(data.Length - (data.Length % frameLength))], format);

        if (!Array.TrueForAll(samples, float.IsFinite))
        {
            throw CreateError(name, "Some of its samples are not ordinary numbers.");
        }

        return new Sound(name, samples, format.ChannelCount, format.SamplesPerSecond);
    }

    private static ReadOnlySpan<byte> FindChunk(ReadOnlySpan<byte> wav, ReadOnlySpan<byte> chunkName, string name)
    {
        ReadOnlySpan<byte> rest = wav[FileHeaderLength..];

        while (rest.Length >= ChunkHeaderLength)
        {
            uint length = BinaryPrimitives.ReadUInt32LittleEndian(rest[4..]);
            bool isWanted = rest.StartsWith(chunkName);
            rest = rest[ChunkHeaderLength..];

            if (length > rest.Length)
            {
                throw CreateError(name, "It ends too early, so a part of it is missing.");
            }

            if (isWanted)
            {
                return rest[..(int)length];
            }

            // A chunk with an odd length is followed by one unused byte.
            int nextChunk = (int)Math.Min(length + (length % 2), rest.Length);
            rest = rest[nextChunk..];
        }

        throw CreateError(name, "A part that every WAV file needs is missing.");
    }

    private static WavFormat ReadFormat(ReadOnlySpan<byte> chunk, string name)
    {
        if (chunk.Length < ShortestFormatLength)
        {
            throw CreateError(name, "The description of its samples is damaged.");
        }

        WavSampleKind kind = (WavSampleKind)BinaryPrimitives.ReadUInt16LittleEndian(chunk);

        if (kind == WavSampleKind.Extended && chunk.Length >= ExtendedKindPlace + sizeof(ushort))
        {
            kind = (WavSampleKind)BinaryPrimitives.ReadUInt16LittleEndian(chunk[ExtendedKindPlace..]);
        }

        int channelCount = BinaryPrimitives.ReadUInt16LittleEndian(chunk[2..]);
        uint samplesPerSecond = BinaryPrimitives.ReadUInt32LittleEndian(chunk[4..]);
        int bitsPerSample = BinaryPrimitives.ReadUInt16LittleEndian(chunk[14..]);

        bool isKnownKind = (kind, bitsPerSample)
            is (WavSampleKind.WholeNumbers, 8 or 16 or 24 or 32) or (WavSampleKind.FloatingPoint, 32);

        if (!isKnownKind)
        {
            throw CreateError(
                name, $"Its samples are of a kind that the engine cannot read (kind {(int)kind} with {bitsPerSample} bits).");
        }

        if (channelCount is not (1 or 2))
        {
            throw CreateError(name, $"It has {channelCount} channels, but only 1 or 2 are possible.");
        }

        if (samplesPerSecond is < LowestSamplesPerSecond or > HighestSamplesPerSecond)
        {
            throw CreateError(
                name,
                $"It has {samplesPerSecond} samples per second, but only {LowestSamplesPerSecond} to {HighestSamplesPerSecond} are possible.");
        }

        return new WavFormat(kind, channelCount, (int)samplesPerSecond, bitsPerSample / 8);
    }

    private static float[] ReadSamples(ReadOnlySpan<byte> data, WavFormat format)
    {
        float[] samples = new float[data.Length / format.BytesPerSample];

        for (int index = 0; index < samples.Length; index++)
        {
            samples[index] = ReadSample(data[(index * format.BytesPerSample)..], format);
        }

        return samples;
    }

    /// <summary>Turns a sample into a number from -1 to 1.</summary>
    private static float ReadSample(ReadOnlySpan<byte> bytes, WavFormat format)
    {
        return (format.Kind, format.BytesPerSample) switch
        {
            (WavSampleKind.FloatingPoint, _) => BinaryPrimitives.ReadSingleLittleEndian(bytes),

            // Only samples of 8 bits have no sign. Silence is in the middle, at 128.
            (_, 1) => (bytes[0] - 128) / 128f,
            (_, 2) => BinaryPrimitives.ReadInt16LittleEndian(bytes) / 32_768f,
            (_, 3) => ((bytes[0] << 8) | (bytes[1] << 16) | (bytes[2] << 24)) / 2_147_483_648f,
            _ => BinaryPrimitives.ReadInt32LittleEndian(bytes) / 2_147_483_648f,
        };
    }

    private static ShvlchckException CreateError(string name, string problem)
    {
        return new ShvlchckException(
            AudioErrorCodes.UnreadableWav,
            $"Could not read the sound '{name}'. {problem} Open it in a sound editor and save it as a WAV file with 16 bits "
                + "(PCM) and one or two channels.");
    }

    private readonly record struct WavFormat(WavSampleKind Kind, int ChannelCount, int SamplesPerSecond, int BytesPerSample);

    /// <summary>The kinds of samples, with the numbers that WAV files use for them.</summary>
    private enum WavSampleKind : ushort
    {
        WholeNumbers = 1,
        FloatingPoint = 3,

        /// <summary>The real kind is further on in the chunk.</summary>
        Extended = 0xFFFE,
    }
}
