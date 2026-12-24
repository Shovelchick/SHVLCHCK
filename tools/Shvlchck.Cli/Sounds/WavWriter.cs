using System.Buffers.Binary;

namespace Shvlchck.Cli.Sounds;

/// <summary>Writes WAV files with one channel and 16 bits for each sample.</summary>
internal static class WavWriter
{
    private const int HeaderLength = 44;
    private const int FormatLength = 16;
    private const ushort WholeNumbers = 1;
    private const ushort ChannelCount = 1;

    /// <param name="samples">The samples, from -1 to 1.</param>
    /// <returns>The contents of the file.</returns>
    public static byte[] Write(double[] samples)
    {
        int dataLength = samples.Length * sizeof(short);
        byte[] file = new byte[HeaderLength + dataLength];
        Span<byte> header = file;
        "RIFF"u8.CopyTo(header);
        BinaryPrimitives.WriteInt32LittleEndian(header[4..], file.Length - 8);
        "WAVEfmt "u8.CopyTo(header[8..]);
        BinaryPrimitives.WriteInt32LittleEndian(header[16..], FormatLength);
        BinaryPrimitives.WriteUInt16LittleEndian(header[20..], WholeNumbers);
        BinaryPrimitives.WriteUInt16LittleEndian(header[22..], ChannelCount);
        BinaryPrimitives.WriteInt32LittleEndian(header[24..], SoundMaker.SamplesPerSecond);
        BinaryPrimitives.WriteInt32LittleEndian(header[28..], SoundMaker.SamplesPerSecond * ChannelCount * sizeof(short));
        BinaryPrimitives.WriteUInt16LittleEndian(header[32..], ChannelCount * sizeof(short));
        BinaryPrimitives.WriteUInt16LittleEndian(header[34..], 8 * sizeof(short));
        "data"u8.CopyTo(header[36..]);
        BinaryPrimitives.WriteInt32LittleEndian(header[40..], dataLength);

        for (int index = 0; index < samples.Length; index++)
        {
            short sample = (short)Math.Round(samples[index] * short.MaxValue);
            BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(HeaderLength + (index * sizeof(short))), sample);
        }

        return file;
    }
}
