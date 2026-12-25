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

    /// <summary>The chunk for samplers has the number of its loops at this place, and then the loops.</summary>
    private const int LoopCountPlace = 28;

    private const int FirstLoopPlace = 36;
    private const int LoopDescriptionLength = 24;

    /// <summary>The kind of a loop that goes back to its start at its end. Others are played backward.</summary>
    private const uint ForwardLoop = 0;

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

        LoopRange? loop = ReadLoop(wav, samples.Length / format.ChannelCount, name);
        return new Sound(name, samples, format.ChannelCount, format.SamplesPerSecond, loop);
    }

    /// <summary>Reads the first loop. Returns null for a file without loop points, as most are.</summary>
    private static LoopRange? ReadLoop(ReadOnlySpan<byte> wav, int soundLength, string name)
    {
        if (!TryFindChunk(wav, "smpl"u8, name, out ReadOnlySpan<byte> chunk))
        {
            return null;
        }

        if (chunk.Length < FirstLoopPlace)
        {
            throw CreateLoopError(name, "The description of its loop points is damaged.");
        }

        if (BinaryPrimitives.ReadUInt32LittleEndian(chunk[LoopCountPlace..]) == 0)
        {
            return null;
        }

        if (chunk.Length < FirstLoopPlace + LoopDescriptionLength)
        {
            throw CreateLoopError(name, "The description of its loop points is damaged.");
        }

        ReadOnlySpan<byte> loop = chunk[FirstLoopPlace..];
        uint kind = BinaryPrimitives.ReadUInt32LittleEndian(loop[4..]);
        uint first = BinaryPrimitives.ReadUInt32LittleEndian(loop[8..]);
        uint last = BinaryPrimitives.ReadUInt32LittleEndian(loop[12..]);

        if (kind != ForwardLoop)
        {
            throw CreateLoopError(name, "Its loop is also played backward, but only loops that play forward are possible.");
        }

        if (last < first)
        {
            throw CreateLoopError(name, $"Its loop ends at sample {last}, before it starts at sample {first}.");
        }

        if (last >= soundLength)
        {
            throw CreateLoopError(
                name, $"Its loop goes from sample {first} to {last}, but the last sample of the file is {soundLength - 1}.");
        }

        // The file names the last sample that belongs to the loop.
        return new LoopRange((int)first, (int)last + 1);
    }

    private static ReadOnlySpan<byte> FindChunk(ReadOnlySpan<byte> wav, ReadOnlySpan<byte> chunkName, string name)
    {
        return TryFindChunk(wav, chunkName, name, out ReadOnlySpan<byte> contents)
            ? contents
            : throw CreateError(name, "A part that every WAV file needs is missing.");
    }

    /// <summary>
    /// Looks for a chunk. Some programs leave useless bytes after the last one, so only the wanted chunk has to be complete.
    /// </summary>
    private static bool TryFindChunk(
        ReadOnlySpan<byte> wav, ReadOnlySpan<byte> chunkName, string name, out ReadOnlySpan<byte> contents)
    {
        contents = default;
        ReadOnlySpan<byte> rest = wav[FileHeaderLength..];

        while (rest.Length >= ChunkHeaderLength)
        {
            uint length = BinaryPrimitives.ReadUInt32LittleEndian(rest[4..]);
            bool isWanted = rest.StartsWith(chunkName);
            rest = rest[ChunkHeaderLength..];

            if (length > rest.Length)
            {
                if (isWanted)
                {
                    throw CreateError(name, "It ends too early, so a part of it is missing.");
                }

                return false;
            }

            if (isWanted)
            {
                contents = rest[..(int)length];
                return true;
            }

            // A chunk with an odd length is followed by one unused byte.
            int nextChunk = (int)Math.Min(length + (length % 2), rest.Length);
            rest = rest[nextChunk..];
        }

        return false;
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
        return CreateError(
            name, problem, "Open it in a sound editor and save it as a WAV file with 16 bits (PCM) and one or two channels.");
    }

    private static ShvlchckException CreateLoopError(string name, string problem)
    {
        return CreateError(
            name, problem, "Correct the loop points in a sound editor, or remove them to repeat the whole file.");
    }

    private static ShvlchckException CreateError(string name, string problem, string advice)
    {
        return new ShvlchckException(
            AudioErrorCodes.UnreadableWav, $"Could not read the sound '{name}'. {problem} {advice}");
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
