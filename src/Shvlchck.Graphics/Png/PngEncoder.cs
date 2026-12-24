using System.Buffers.Binary;
using System.IO.Compression;

namespace Shvlchck.Graphics.Png;

/// <summary>Writes PNG pictures with 8 bits each for red, green, blue and alpha.</summary>
internal static class PngEncoder
{
    private const byte BitsPerSample = 8;

    public static byte[] Encode(Image image)
    {
        using MemoryStream file = new();
        file.Write(PngFormat.Signature);
        WriteChunk(file, PngFormat.HeaderChunk, CreateHeader(image));
        WriteChunk(file, PngFormat.DataChunk, CompressRows(image));
        WriteChunk(file, PngFormat.EndChunk, []);
        return file.ToArray();
    }

    private static byte[] CreateHeader(Image image)
    {
        // The last three bytes stay 0: the only compression, the only set of filters, and no interlacing.
        byte[] header = new byte[PngFormat.HeaderLength];
        BinaryPrimitives.WriteInt32BigEndian(header, image.Width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), image.Height);
        header[8] = BitsPerSample;
        header[9] = (byte)PngColorType.TrueColorWithAlpha;
        return header;
    }

    /// <summary>Stores each row as its difference from the row above, because the rows of a picture are often alike.</summary>
    private static byte[] CompressRows(Image image)
    {
        int rowLength = image.Width * Image.BytesPerPixel;
        byte[] filteredRow = new byte[1 + rowLength];
        filteredRow[0] = (byte)PngFilter.Up;
        ReadOnlySpan<byte> rowAbove = new byte[rowLength];
        using MemoryStream compressedRows = new();

        // Closing the compressor writes its last bytes, so it has to close before the result is read.
        using (ZLibStream compressor = new(compressedRows, CompressionLevel.SmallestSize, leaveOpen: true))
        {
            for (int y = 0; y < image.Height; y++)
            {
                ReadOnlySpan<byte> row = image.Pixels.Slice(y * rowLength, rowLength);
                SubtractRow(row, rowAbove, filteredRow.AsSpan(1));
                compressor.Write(filteredRow);
                rowAbove = row;
            }
        }

        return compressedRows.ToArray();
    }

    private static void SubtractRow(ReadOnlySpan<byte> row, ReadOnlySpan<byte> rowAbove, Span<byte> difference)
    {
        for (int index = 0; index < row.Length; index++)
        {
            difference[index] = (byte)(row[index] - rowAbove[index]);
        }
    }

    private static void WriteChunk(MemoryStream file, ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
    {
        byte[] number = new byte[PngFormat.FieldLength];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        file.Write(number);

        byte[] typeAndData = [.. type, .. data];
        file.Write(typeAndData);

        BinaryPrimitives.WriteUInt32BigEndian(number, PngChecksum.Calculate(typeAndData));
        file.Write(number);
    }
}
