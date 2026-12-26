using System.Buffers.Binary;

namespace Shvlchck.Graphics.Png;

/// <summary>Turns the stored numbers of one pixel into a color, for every way in which a PNG can store them.</summary>
internal sealed class PngColorReader
{
    private readonly PngHeader header;
    private readonly PngErrors errors;
    private readonly PackedColor[] palette;

    /// <summary>The one color that a file without alpha can mark as see-through, or null.</summary>
    private readonly ushort[]? transparentSamples;

    private PngColorReader(PngHeader header, PngErrors errors, PackedColor[] palette, ushort[]? transparentSamples)
    {
        this.header = header;
        this.errors = errors;
        this.palette = palette;
        this.transparentSamples = transparentSamples;
    }

    /// <summary>Gets whether a row is stored just as an <see cref="Image"/> keeps it, so that it only has to be copied.</summary>
    public bool StoresPixelsLikeAnImage => header is { ColorType: PngColorType.TrueColorWithAlpha, BitsPerSample: 8 };

    /// <summary>Creates a reader from the file's palette and transparency, which are empty when the file has none.</summary>
    public static PngColorReader Create(
        PngHeader header, ReadOnlySpan<byte> paletteData, ReadOnlySpan<byte> transparencyData, PngErrors errors)
    {
        return header.ColorType switch
        {
            PngColorType.Palette =>
                new PngColorReader(header, errors, ReadPalette(paletteData, transparencyData, errors), null),
            PngColorType.Grayscale or PngColorType.TrueColor when !transparencyData.IsEmpty =>
                new PngColorReader(header, errors, [], ReadTransparentSamples(header, transparencyData, errors)),
            _ => new PngColorReader(header, errors, [], null),
        };
    }

    public PackedColor Read(ReadOnlySpan<byte> row, int pixelIndex)
    {
        int firstSample = pixelIndex * header.SamplesPerPixel;

        return header.ColorType switch
        {
            PngColorType.Palette => ReadPaletteColor(ReadSample(row, firstSample)),
            PngColorType.Grayscale or PngColorType.GrayscaleWithAlpha => ReadGray(row, firstSample),
            _ => ReadTrueColor(row, firstSample),
        };
    }

    private static PackedColor[] ReadPalette(
        ReadOnlySpan<byte> paletteData, ReadOnlySpan<byte> transparencyData, PngErrors errors)
    {
        const int BytesPerColor = 3;
        int colorCount = paletteData.Length / BytesPerColor;

        if (colorCount is 0 or > 256 || paletteData.Length % BytesPerColor != 0 || transparencyData.Length > colorCount)
        {
            throw errors.Create("Its list of colors is missing or has the wrong length.");
        }

        PackedColor[] colors = new PackedColor[colorCount];

        for (int index = 0; index < colorCount; index++)
        {
            ReadOnlySpan<byte> color = paletteData.Slice(index * BytesPerColor, BytesPerColor);
            byte alpha = index < transparencyData.Length ? transparencyData[index] : byte.MaxValue;
            colors[index] = new PackedColor(color[0], color[1], color[2], alpha);
        }

        return colors;
    }

    /// <summary>Returns three numbers, which are all the same for a grayscale picture.</summary>
    private static ushort[] ReadTransparentSamples(PngHeader header, ReadOnlySpan<byte> data, PngErrors errors)
    {
        if (data.Length != header.SamplesPerPixel * sizeof(ushort))
        {
            throw errors.Create("Its see-through color has the wrong length.");
        }

        ushort first = BinaryPrimitives.ReadUInt16BigEndian(data);

        if (header.ColorType == PngColorType.Grayscale)
        {
            return [first, first, first];
        }

        return [first, BinaryPrimitives.ReadUInt16BigEndian(data[2..]), BinaryPrimitives.ReadUInt16BigEndian(data[4..])];
    }

    private PackedColor ReadPaletteColor(int index)
    {
        if (index >= palette.Length)
        {
            throw errors.Create($"It uses color number {index}, but its list has only {palette.Length} colors.");
        }

        return palette[index];
    }

    private PackedColor ReadGray(ReadOnlySpan<byte> row, int firstSample)
    {
        ushort gray = ReadSample(row, firstSample);
        byte brightness = ToByte(gray);
        byte alpha = header.ColorType == PngColorType.GrayscaleWithAlpha
            ? ToByte(ReadSample(row, firstSample + 1))
            : GetAlpha(gray, gray, gray);

        return new PackedColor(brightness, brightness, brightness, alpha);
    }

    private PackedColor ReadTrueColor(ReadOnlySpan<byte> row, int firstSample)
    {
        ushort red = ReadSample(row, firstSample);
        ushort green = ReadSample(row, firstSample + 1);
        ushort blue = ReadSample(row, firstSample + 2);
        byte alpha = header.ColorType == PngColorType.TrueColorWithAlpha
            ? ToByte(ReadSample(row, firstSample + 3))
            : GetAlpha(red, green, blue);

        return new PackedColor(ToByte(red), ToByte(green), ToByte(blue), alpha);
    }

    /// <summary>Works out the alpha of a pixel in a file that has none, except for one see-through color.</summary>
    private byte GetAlpha(ushort red, ushort green, ushort blue)
    {
        bool isTransparent = transparentSamples is not null
            && red == transparentSamples[0]
            && green == transparentSamples[1]
            && blue == transparentSamples[2];

        return isTransparent ? byte.MinValue : byte.MaxValue;
    }

    /// <summary>Reads one number. Small ones share a byte, and the first is in the byte's highest bits.</summary>
    private ushort ReadSample(ReadOnlySpan<byte> row, int sampleIndex)
    {
        switch (header.BitsPerSample)
        {
            case 16:
                return BinaryPrimitives.ReadUInt16BigEndian(row[(sampleIndex * 2)..]);

            case 8:
                return row[sampleIndex];

            default:
                int firstBit = sampleIndex * header.BitsPerSample;
                int shift = 8 - header.BitsPerSample - (firstBit % 8);
                return (ushort)((row[firstBit / 8] >> shift) & GetLargestSample());
        }
    }

    /// <summary>Stretches or shrinks a number to the range from 0 to 255.</summary>
    private byte ToByte(ushort sample)
    {
        int largestSample = GetLargestSample();
        return (byte)(((sample * 255) + (largestSample / 2)) / largestSample);
    }

    private int GetLargestSample()
    {
        return (1 << header.BitsPerSample) - 1;
    }
}
