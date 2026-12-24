using System.Buffers.Binary;
using System.Text;
using Shvlchck.Graphics;

namespace Shvlchck.Cli.Export;

/// <summary>Turns the picture of a game into the icon files that Windows and macOS need.</summary>
internal static class GameIcon
{
    /// <summary>The width and height of the picture. It is the largest size that macOS shows.</summary>
    public const int PictureSize = 1024;

    /// <summary>The name and the length in front of each part of an .icns file. The length counts them too.</summary>
    private const int BlockHeaderLength = 8;

    /// <summary>Windows picks the one that fits best, from a list of files to a large tile.</summary>
    private static readonly int[] WindowsSizes = [16, 32, 64, 128, 256];

    /// <summary>
    /// Apple's names for each size. The ones that start at ic11 are for sharp screens, which use two pixels for each unit.
    /// </summary>
    private static readonly (string Name, int Size)[] MacSizes =
    [
        ("ic11", 32), ("ic12", 64), ("ic07", 128), ("ic13", 256), ("ic08", 256), ("ic14", 512), ("ic09", 512), ("ic10", 1024),
    ];

    /// <summary>Says what is wrong with the picture, or gives null when it can be used.</summary>
    public static string? FindMistake(Image picture)
    {
        return picture is { Width: PictureSize, Height: PictureSize }
            ? null
            : $"The picture is {picture.Width} by {picture.Height} pixels, but the icon in game.json must be {PictureSize} by "
                + $"{PictureSize}. Save it in that size.";
    }

    /// <summary>Makes an .ico file: a list of the pictures, and then the pictures themselves.</summary>
    public static byte[] ToWindowsIcon(Image picture)
    {
        const int HeaderLength = 6;
        const int EntryLength = 16;
        const short IconType = 1;
        const short ColorPlanes = 1;
        const short BitsPerPixel = 32;

        byte[][] pictures = [.. WindowsSizes.Select(size => Shrink(picture, size).ToPng())];
        int nextPictureStart = HeaderLength + (EntryLength * pictures.Length);
        using MemoryStream file = new();
        using BinaryWriter writer = new(file);

        writer.Write((short)0);
        writer.Write(IconType);
        writer.Write((short)pictures.Length);

        foreach ((int size, byte[] png) in WindowsSizes.Zip(pictures))
        {
            // One byte cannot hold 256, so the format uses 0 for it.
            writer.Write((byte)(size % 256));
            writer.Write((byte)(size % 256));
            writer.Write((short)0);
            writer.Write(ColorPlanes);
            writer.Write(BitsPerPixel);
            writer.Write(png.Length);
            writer.Write(nextPictureStart);
            nextPictureStart += png.Length;
        }

        foreach (byte[] png in pictures)
        {
            writer.Write(png);
        }

        writer.Flush();
        return file.ToArray();
    }

    /// <summary>Makes an .icns file: each picture follows its name and its length.</summary>
    public static byte[] ToMacIcon(Image picture)
    {
        using MemoryStream pictures = new();

        foreach ((string name, int size) in MacSizes)
        {
            WriteBlock(pictures, name, Shrink(picture, size).ToPng());
        }

        using MemoryStream file = new();
        WriteBlock(file, "icns", pictures.ToArray());
        return file.ToArray();
    }

    /// <summary>Every pixel becomes the average of the ones in its place. The size must divide the size of the picture.</summary>
    internal static Image Shrink(Image picture, int size)
    {
        int blockSize = picture.Width / size;
        Image result = new(size, size);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                AverageBlock(picture, x * blockSize, y * blockSize, blockSize)
                    .CopyTo(result.Pixels[(((y * size) + x) * Image.BytesPerPixel)..]);
            }
        }

        return result;
    }

    /// <summary>See-through pixels have a color too, which must not shine through at the edges. So alpha is the weight.</summary>
    private static byte[] AverageBlock(Image picture, int left, int top, int blockSize)
    {
        long red = 0;
        long green = 0;
        long blue = 0;
        long alpha = 0;

        for (int y = top; y < top + blockSize; y++)
        {
            ReadOnlySpan<byte> row = picture.Pixels.Slice(
                ((y * picture.Width) + left) * Image.BytesPerPixel, blockSize * Image.BytesPerPixel);

            for (int start = 0; start < row.Length; start += Image.BytesPerPixel)
            {
                byte weight = row[start + 3];
                red += row[start] * weight;
                green += row[start + 1] * weight;
                blue += row[start + 2] * weight;
                alpha += weight;
            }
        }

        return alpha == 0
            ? new byte[Image.BytesPerPixel]
            : [Divide(red, alpha), Divide(green, alpha), Divide(blue, alpha), Divide(alpha, blockSize * blockSize)];
    }

    private static byte Divide(long sum, long count)
    {
        return (byte)((sum + (count / 2)) / count);
    }

    private static void WriteBlock(Stream stream, string name, byte[] contents)
    {
        Span<byte> length = stackalloc byte[sizeof(int)];
        BinaryPrimitives.WriteInt32BigEndian(length, BlockHeaderLength + contents.Length);
        stream.Write(Encoding.ASCII.GetBytes(name));
        stream.Write(length);
        stream.Write(contents);
    }
}
