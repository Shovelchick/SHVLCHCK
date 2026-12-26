using System.IO.Compression;

namespace Shvlchck.Graphics.Png;

/// <summary>Reads PNG pictures. .NET undoes the compression, and everything else is our own.</summary>
internal static class PngDecoder
{
    /// <summary>PNG's compression cannot make data more than this many times smaller.</summary>
    private const long LargestCompressionRatio = 1032;

    public static Image Decode(ReadOnlySpan<byte> file, string fileName)
    {
        PngErrors errors = new(fileName);
        PngChunkReader chunks = new(file, errors);
        chunks.ReadNext();

        if (!chunks.Type.SequenceEqual(PngFormat.HeaderChunk))
        {
            throw errors.Create("It does not start with a header.");
        }

        PngHeader header = PngHeader.Read(chunks.Data, errors);
        ReadOnlySpan<byte> palette = [];
        ReadOnlySpan<byte> transparency = [];
        using MemoryStream compressedRows = new();

        while (true)
        {
            chunks.ReadNext();

            if (chunks.Type.SequenceEqual(PngFormat.EndChunk))
            {
                break;
            }

            if (chunks.Type.SequenceEqual(PngFormat.DataChunk))
            {
                compressedRows.Write(chunks.Data);
            }
            else if (chunks.Type.SequenceEqual(PngFormat.PaletteChunk))
            {
                palette = chunks.Data;
            }
            else if (chunks.Type.SequenceEqual(PngFormat.TransparencyChunk))
            {
                transparency = chunks.Data;
            }
            else if (chunks.IsRequired)
            {
                throw errors.Create("It has a part that is not in the PNG standard.");
            }
        }

        PngColorReader colors = PngColorReader.Create(header, palette, transparency, errors);
        CheckDataLength(header, compressedRows.Length, errors);
        return ReadPixels(header, colors, compressedRows, errors);
    }

    /// <summary>Stops a tiny file that claims to be enormous before it takes up memory.</summary>
    private static void CheckDataLength(in PngHeader header, long compressedLength, PngErrors errors)
    {
        long expectedLength = 0;

        foreach (PngPass pass in PngPass.GetPasses(header))
        {
            expectedLength += pass.GetLength(header);
        }

        if (expectedLength > compressedLength * LargestCompressionRatio)
        {
            throw CreateMissingPixelsError(errors);
        }
    }

    private static Image ReadPixels(
        in PngHeader header, PngColorReader colors, MemoryStream compressedRows, PngErrors errors)
    {
        Image image = new(header.Width, header.Height);
        compressedRows.Position = 0;
        using ZLibStream rows = new(compressedRows, CompressionMode.Decompress);

        try
        {
            foreach (PngPass pass in PngPass.GetPasses(header))
            {
                ReadPass(header, pass, colors, rows, image, errors);
            }
        }
        catch (EndOfStreamException exception)
        {
            throw CreateMissingPixelsError(errors, exception);
        }
        catch (InvalidDataException exception)
        {
            throw errors.Create("It is damaged, because its pixels cannot be unpacked.", exception);
        }

        return image;
    }

    private static void ReadPass(
        in PngHeader header, PngPass pass, PngColorReader colors, Stream rows, Image image, PngErrors errors)
    {
        int width = pass.GetWidth(header);
        int height = pass.GetHeight(header);

        if (width == 0)
        {
            return;
        }

        // The first byte of a row is its filter. The row above the first one counts as zeros.
        byte[] row = new byte[1 + header.GetRowLength(width)];
        byte[] rowAbove = new byte[row.Length];

        for (int rowIndex = 0; rowIndex < height; rowIndex++)
        {
            rows.ReadExactly(row);

            if (!PngRowFilter.TryUndo((PngFilter)row[0], row.AsSpan(1), rowAbove.AsSpan(1), header.FilterDistance))
            {
                throw errors.Create("It is damaged, because a row of pixels uses an unknown filter.");
            }

            CopyRow(row.AsSpan(1), width, pass, rowIndex, colors, image);
            (row, rowAbove) = (rowAbove, row);
        }
    }

    private static void CopyRow(
        ReadOnlySpan<byte> row, int width, PngPass pass, int rowIndex, PngColorReader colors, Image image)
    {
        int y = pass.FirstY + (rowIndex * pass.StepY);
        Span<byte> imageRow = image.Pixels.Slice(y * image.Width * Image.BytesPerPixel, image.Width * Image.BytesPerPixel);

        if (colors.StoresPixelsLikeAnImage && pass.StepX == 1)
        {
            row.CopyTo(imageRow);
            return;
        }

        for (int pixelIndex = 0; pixelIndex < width; pixelIndex++)
        {
            int x = pass.FirstX + (pixelIndex * pass.StepX);
            colors.Read(row, pixelIndex).CopyTo(imageRow[(x * Image.BytesPerPixel)..]);
        }
    }

    private static Exception CreateMissingPixelsError(PngErrors errors, Exception? innerException = null)
    {
        return errors.Create("It is not complete, because it has too few pixels for its size.", innerException);
    }
}
