using System.Text;

namespace Shvlchck.Audio.Tests;

/// <summary>Makes the contents of WAV files, also of wrong ones.</summary>
internal static class WavFileBuilder
{
    public const ushort WholeNumbers = 1;
    public const ushort FloatingPoint = 3;
    public const ushort Extended = 0xFFFE;

    public static byte[] Create(
        byte[] data, ushort kind = WholeNumbers, ushort channels = 1, uint samplesPerSecond = 8000, ushort bits = 16)
    {
        return CreateFile(CreateChunk("fmt ", CreateFormat(kind, channels, samplesPerSecond, bits)), CreateChunk("data", data));
    }

    public static byte[] CreateFile(params byte[][] chunks)
    {
        byte[] body = [.. "WAVE"u8, .. chunks.SelectMany(chunk => chunk)];
        return [.. "RIFF"u8, .. BitConverter.GetBytes(body.Length), .. body];
    }

    public static byte[] CreateChunk(string name, byte[] contents)
    {
        byte[] filler = contents.Length % 2 == 0 ? [] : [0];
        return [.. Encoding.ASCII.GetBytes(name), .. BitConverter.GetBytes(contents.Length), .. contents, .. filler];
    }

    public static byte[] CreateFormat(ushort kind, ushort channels, uint samplesPerSecond, ushort bits)
    {
        ushort frameLength = (ushort)(channels * bits / 8);
        return
        [
            .. BitConverter.GetBytes(kind),
            .. BitConverter.GetBytes(channels),
            .. BitConverter.GetBytes(samplesPerSecond),
            .. BitConverter.GetBytes(samplesPerSecond * frameLength),
            .. BitConverter.GetBytes(frameLength),
            .. BitConverter.GetBytes(bits),
        ];
    }

    /// <summary>Makes the chunk that music programs write for one loop.</summary>
    /// <param name="first">The first sample of the loop.</param>
    /// <param name="last">The last sample that belongs to the loop.</param>
    /// <param name="kind">0 for a loop that plays forward.</param>
    public static byte[] CreateLoopChunk(uint first, uint last, uint kind = 0)
    {
        const uint LoopCount = 1;
        uint[] values = [0, 0, 0, 60, 0, 0, 0, LoopCount, 0, 0, kind, first, last, 0, 0];
        return CreateChunk("smpl", [.. values.SelectMany(BitConverter.GetBytes)]);
    }

    /// <summary>Makes a file with 16 bits, with other chunks after its samples.</summary>
    public static byte[] CreateWithChunks(short[] samples, ushort channels, params byte[][] laterChunks)
    {
        return CreateFile(
            [
                CreateChunk("fmt ", CreateFormat(WholeNumbers, channels, SoundMixer.SamplesPerSecond, bits: 16)),
                CreateChunk("data", ToBytes(samples)),
                .. laterChunks,
            ]);
    }

    public static byte[] ToBytes(params short[] samples)
    {
        return [.. samples.SelectMany(BitConverter.GetBytes)];
    }
}
