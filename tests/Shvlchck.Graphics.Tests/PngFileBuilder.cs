using System.Buffers.Binary;
using System.IO.Compression;
using Shvlchck.Graphics.Png;

namespace Shvlchck.Graphics.Tests;

/// <summary>Puts PNG files together piece by piece, so that tests can make every kind, and broken ones too.</summary>
internal sealed class PngFileBuilder
{
    private readonly MemoryStream file = new();

    public PngFileBuilder()
    {
        file.Write(PngFormat.Signature);
    }

    public PngFileBuilder AddHeader(int width, int height, byte bits, PngColorType colorType, bool isInterlaced = false)
    {
        byte[] header = new byte[PngFormat.HeaderLength];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = bits;
        header[9] = (byte)colorType;
        header[12] = (byte)(isInterlaced ? 1 : 0);
        return AddChunk("IHDR", header);
    }

    public PngFileBuilder AddChunk(string type, params byte[] data)
    {
        byte[] number = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        file.Write(number);

        byte[] typeAndData = [.. type.Select(letter => (byte)letter), .. data];
        file.Write(typeAndData);

        BinaryPrimitives.WriteUInt32BigEndian(number, PngChecksum.Calculate(typeAndData));
        file.Write(number);
        return this;
    }

    /// <summary>Adds rows that already start with their filter byte.</summary>
    public PngFileBuilder AddRows(params byte[] rows)
    {
        return AddChunk("IDAT", Compress(rows));
    }

    public byte[] Build()
    {
        AddChunk("IEND");
        return file.ToArray();
    }

    public static byte[] Compress(byte[] rows)
    {
        using MemoryStream compressed = new();

        using (ZLibStream compressor = new(compressed, CompressionLevel.Optimal, leaveOpen: true))
        {
            compressor.Write(rows);
        }

        return compressed.ToArray();
    }
}
