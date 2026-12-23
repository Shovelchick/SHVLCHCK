namespace Shvlchck.Graphics.Png;

/// <summary>Facts about PNG files that reading and writing share.</summary>
/// <remarks>The standard is at https://www.w3.org/TR/png-3/.</remarks>
internal static class PngFormat
{
    /// <summary>A chunk is its length, its type, its data and its checksum. All but the data take 4 bytes each.</summary>
    public const int FieldLength = 4;

    public const int HeaderLength = 13;

    /// <summary>The first bytes of every PNG file.</summary>
    public static ReadOnlySpan<byte> Signature => [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A];

    public static ReadOnlySpan<byte> HeaderChunk => "IHDR"u8;

    public static ReadOnlySpan<byte> PaletteChunk => "PLTE"u8;

    public static ReadOnlySpan<byte> TransparencyChunk => "tRNS"u8;

    public static ReadOnlySpan<byte> DataChunk => "IDAT"u8;

    public static ReadOnlySpan<byte> EndChunk => "IEND"u8;
}

/// <summary>What the numbers of each pixel mean.</summary>
internal enum PngColorType : byte
{
    Grayscale = 0,
    TrueColor = 2,
    Palette = 3,
    GrayscaleWithAlpha = 4,
    TrueColorWithAlpha = 6,
}

/// <summary>How a row was changed to compress better. The first byte of each row says which one it uses.</summary>
internal enum PngFilter : byte
{
    None = 0,
    Left = 1,
    Up = 2,
    Average = 3,
    Paeth = 4,
}
