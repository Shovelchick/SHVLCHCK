using System.Buffers.Binary;

namespace Shvlchck.Graphics.Png;

/// <summary>The size of a PNG picture and how its pixels are stored.</summary>
internal readonly record struct PngHeader(
    int Width, int Height, int BitsPerSample, PngColorType ColorType, bool IsInterlaced)
{
    /// <summary>How many numbers make one pixel.</summary>
    public int SamplesPerPixel => ColorType switch
    {
        PngColorType.TrueColor => 3,
        PngColorType.GrayscaleWithAlpha => 2,
        PngColorType.TrueColorWithAlpha => 4,
        _ => 1,
    };

    /// <summary>How far apart the filters compare bytes, which is one pixel or at least one byte.</summary>
    public int FilterDistance => Math.Max(1, SamplesPerPixel * BitsPerSample / 8);

    public static PngHeader Read(ReadOnlySpan<byte> data, PngErrors errors)
    {
        if (data.Length != PngFormat.HeaderLength)
        {
            throw errors.Create("Its header has the wrong length.");
        }

        uint width = BinaryPrimitives.ReadUInt32BigEndian(data);
        uint height = BinaryPrimitives.ReadUInt32BigEndian(data[4..]);
        byte bitsPerSample = data[8];
        PngColorType colorType = (PngColorType)data[9];
        byte compressionMethod = data[10];
        byte filterMethod = data[11];
        byte interlaceMethod = data[12];

        if (width == 0 || height == 0 || width > Image.MaximumSize || height > Image.MaximumSize)
        {
            throw errors.Create(
                $"It is {width} by {height} pixels, but both numbers must be from 1 to {Image.MaximumSize}.");
        }

        if (!IsAllowed(colorType, bitsPerSample))
        {
            throw errors.Create($"Its color type {(byte)colorType} with {bitsPerSample} bits is not in the PNG standard.");
        }

        if (compressionMethod != 0 || filterMethod != 0 || interlaceMethod > 1)
        {
            throw errors.Create("Its header uses methods that are not in the PNG standard.");
        }

        return new PngHeader((int)width, (int)height, bitsPerSample, colorType, IsInterlaced: interlaceMethod == 1);
    }

    /// <summary>Gives the number of bytes that a row of this many pixels takes, without its filter byte.</summary>
    public int GetRowLength(int pixelCount)
    {
        return ((pixelCount * SamplesPerPixel * BitsPerSample) + 7) / 8;
    }

    private static bool IsAllowed(PngColorType colorType, byte bitsPerSample)
    {
        return colorType switch
        {
            PngColorType.Grayscale => bitsPerSample is 1 or 2 or 4 or 8 or 16,
            PngColorType.Palette => bitsPerSample is 1 or 2 or 4 or 8,
            PngColorType.TrueColor or PngColorType.GrayscaleWithAlpha or PngColorType.TrueColorWithAlpha =>
                bitsPerSample is 8 or 16,
            _ => false,
        };
    }
}
