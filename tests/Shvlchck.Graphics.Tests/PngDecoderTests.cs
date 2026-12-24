using Shvlchck.Core;
using Shvlchck.Graphics.Png;

namespace Shvlchck.Graphics.Tests;

public sealed class PngDecoderTests
{
    private static readonly PackedColor Black = new(0, 0, 0, 255);
    private static readonly PackedColor White = new(255, 255, 255, 255);

    [Fact]
    public void ReadsGrayscaleWithOneBit()
    {
        byte[] file = Start(3, 1, bits: 1, PngColorType.Grayscale).AddRows(0, 0b1010_0000).Build();

        Assert.Equal([White, Black, White], ReadPixels(file));
    }

    [Fact]
    public void ReadsGrayscaleWithTwoBits()
    {
        byte[] file = Start(4, 1, bits: 2, PngColorType.Grayscale).AddRows(0, 0b00_01_10_11).Build();

        Assert.Equal([Black, Gray(85), Gray(170), White], ReadPixels(file));
    }

    [Fact]
    public void ReadsGrayscaleWithFourBits()
    {
        byte[] file = Start(3, 1, bits: 4, PngColorType.Grayscale).AddRows(0, 0x0F, 0x80).Build();

        Assert.Equal([Black, White, Gray(136)], ReadPixels(file));
    }

    [Fact]
    public void ReadsGrayscaleWithEightBits()
    {
        byte[] file = Start(2, 1, bits: 8, PngColorType.Grayscale).AddRows(0, 7, 200).Build();

        Assert.Equal([Gray(7), Gray(200)], ReadPixels(file));
    }

    [Fact]
    public void ReducesSixteenBitsToEight()
    {
        byte[] file = Start(3, 1, bits: 16, PngColorType.Grayscale).AddRows(0, 0xFF, 0xFF, 0x80, 0x80, 0x00, 0x90).Build();

        // 0x0090 is 144 of 65535, which is closer to 1 of 255 than to 0.
        Assert.Equal([White, Gray(128), Gray(1)], ReadPixels(file));
    }

    [Fact]
    public void ReadsGrayscaleWithAlpha()
    {
        byte[] file = Start(1, 2, bits: 8, PngColorType.GrayscaleWithAlpha).AddRows(0, 10, 20, 0, 30, 40).Build();

        Assert.Equal([new(10, 10, 10, 20), new(30, 30, 30, 40)], ReadPixels(file));
    }

    [Fact]
    public void ReadsTrueColor()
    {
        byte[] file = Start(2, 1, bits: 8, PngColorType.TrueColor).AddRows(0, 1, 2, 3, 4, 5, 6).Build();

        Assert.Equal([new(1, 2, 3, 255), new(4, 5, 6, 255)], ReadPixels(file));
    }

    [Fact]
    public void ReadsTrueColorWithAlphaAndSixteenBits()
    {
        byte[] file = Start(1, 1, bits: 16, PngColorType.TrueColorWithAlpha)
            .AddRows(0, 1, 1, 2, 2, 3, 3, 4, 4)
            .Build();

        Assert.Equal([new(1, 2, 3, 4)], ReadPixels(file));
    }

    [Theory]
    [InlineData(1, new byte[] { 0b0110_0000 }, new[] { 0, 1, 1 })]
    [InlineData(2, new byte[] { 0b00_01_10_00 }, new[] { 0, 1, 2 })]
    [InlineData(4, new byte[] { 0x01, 0x20 }, new[] { 0, 1, 2 })]
    [InlineData(8, new byte[] { 0, 1, 2 }, new[] { 0, 1, 2 })]
    public void ReadsColorsFromAPalette(byte bits, byte[] row, int[] expectedColors)
    {
        // The third color has no alpha of its own, so it is solid.
        PackedColor[] palette = [new(10, 20, 30, 0), new(40, 50, 60, 128), new(70, 80, 90, 255)];
        byte[] file = Start(3, 1, bits, PngColorType.Palette)
            .AddChunk("PLTE", 10, 20, 30, 40, 50, 60, 70, 80, 90)
            .AddChunk("tRNS", 0, 128)
            .AddRows([0, .. row])
            .Build();

        Assert.Equal(expectedColors.Select(index => palette[index]), ReadPixels(file));
    }

    [Fact]
    public void OneShadeOfGrayCanBeSeeThrough()
    {
        byte[] file = Start(2, 1, bits: 8, PngColorType.Grayscale).AddChunk("tRNS", 0, 7).AddRows(0, 7, 8).Build();

        Assert.Equal([new(7, 7, 7, 0), Gray(8)], ReadPixels(file));
    }

    [Fact]
    public void OneColorCanBeSeeThrough()
    {
        byte[] file = Start(2, 1, bits: 8, PngColorType.TrueColor)
            .AddChunk("tRNS", 0, 1, 0, 2, 0, 3)
            .AddRows(0, 1, 2, 3, 1, 2, 4)
            .Build();

        Assert.Equal([new(1, 2, 3, 0), new(1, 2, 4, 255)], ReadPixels(file));
    }

    [Fact]
    public void UndoesEveryFilter()
    {
        // Worked out by hand from the PNG standard. Every row ends up as 10, 20, 30 except the last.
        byte[] file = Start(3, 5, bits: 8, PngColorType.Grayscale)
            .AddRows(
                (byte)PngFilter.None, 10, 20, 30,
                (byte)PngFilter.Left, 10, 10, 10,
                (byte)PngFilter.Up, 0, 0, 0,
                (byte)PngFilter.Average, 5, 5, 5,
                (byte)PngFilter.Paeth, 1, 1, 1)
            .Build();

        // Paeth predicts 10 (above), 20 (above is closest to 11 + 20 - 10 = 21) and 30 (closest to 21 + 30 - 20 = 31).
        byte[] expected = [10, 20, 30, 10, 20, 30, 10, 20, 30, 10, 20, 30, 11, 21, 31];
        Assert.Equal(expected.Select(Gray), ReadPixels(file));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 2)]
    [InlineData(8, 8)]
    [InlineData(13, 11)]
    public void InterlacedPicturesLookTheSameAsOrdinaryOnes(int width, int height)
    {
        Image image = TestImages.CreateVaried(width, height);
        byte[] file = Start(width, height, bits: 8, PngColorType.TrueColorWithAlpha, isInterlaced: true)
            .AddRows(CreateInterlacedRows(image))
            .Build();

        Assert.Equal(image.Pixels.ToArray(), Image.FromPng(file, "test.png").Pixels.ToArray());
    }

    [Fact]
    public void ThePixelsCanBeSplitOverSeveralParts()
    {
        byte[] compressed = PngFileBuilder.Compress([0, 7, 200]);
        byte[] file = Start(2, 1, bits: 8, PngColorType.Grayscale)
            .AddChunk("IDAT", compressed[..3])
            .AddChunk("IDAT", compressed[3..])
            .Build();

        Assert.Equal([Gray(7), Gray(200)], ReadPixels(file));
    }

    [Fact]
    public void OptionalPartsAreSkipped()
    {
        byte[] file = Start(1, 1, bits: 8, PngColorType.Grayscale).AddChunk("tEXt", 1, 2, 3).AddRows(0, 9).Build();

        Assert.Equal([Gray(9)], ReadPixels(file));
    }

    [Fact]
    public void AFileOfAnotherKindIsRejected()
    {
        AssertFails("Its contents are not a PNG picture", "GIF89a, not a PNG"u8.ToArray());
        AssertFails("Its contents are not a PNG picture", []);
    }

    [Fact]
    public void AFileThatStopsAnywhereIsRejected()
    {
        byte[] file = Start(2, 1, bits: 8, PngColorType.Grayscale).AddRows(0, 7, 200).Build();

        for (int length = 0; length < file.Length; length++)
        {
            byte[] shortFile = file[..length];

            Assert.Throws<ShvlchckException>(() => Image.FromPng(shortFile, "test.png"));
        }
    }

    [Fact]
    public void ADamagedByteIsNoticed()
    {
        byte[] file = Start(2, 1, bits: 8, PngColorType.Grayscale).AddRows(0, 7, 200).Build();
        file[^20] ^= 1;

        AssertFails("a checksum in it is wrong", file);
    }

    [Fact]
    public void PixelsThatCannotBeUnpackedAreRejected()
    {
        byte[] file = Start(1, 1, bits: 8, PngColorType.Grayscale).AddChunk("IDAT", 1, 2, 3, 4, 5, 6).Build();

        AssertFails("its pixels cannot be unpacked", file);
    }

    [Fact]
    public void MissingPixelsAreNoticed()
    {
        AssertFails("too few pixels", Start(2, 2, bits: 8, PngColorType.Grayscale).AddRows(0, 1, 2).Build());
        AssertFails("too few pixels", Start(2, 2, bits: 8, PngColorType.Grayscale).Build());
    }

    [Fact]
    public void ATinyFileThatClaimsToBeEnormousIsRejectedBeforeItTakesMemory()
    {
        byte[] file = Start(Image.MaximumSize, Image.MaximumSize, bits: 16, PngColorType.TrueColorWithAlpha)
            .AddRows(0)
            .Build();
        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

        AssertFails("too few pixels", file);

        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - allocatedBefore, 0, 1_000_000);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(Image.MaximumSize + 1, 1)]
    [InlineData(1, -1)]
    public void ImpossibleSizesAreRejected(int width, int height)
    {
        AssertFails("both numbers must be from 1 to 16384", Start(width, height, bits: 8, PngColorType.Grayscale).Build());
    }

    [Theory]
    [InlineData(3, (byte)PngColorType.Grayscale)]
    [InlineData(4, (byte)PngColorType.TrueColor)]
    [InlineData(16, (byte)PngColorType.Palette)]
    [InlineData(8, 5)]
    public void UnknownWaysToStorePixelsAreRejected(byte bits, byte colorType)
    {
        AssertFails("not in the PNG standard", Start(1, 1, bits, (PngColorType)colorType).AddRows(0, 0).Build());
    }

    [Fact]
    public void AnUnknownFilterIsRejected()
    {
        AssertFails("unknown filter", Start(1, 1, bits: 8, PngColorType.Grayscale).AddRows(9, 0).Build());
    }

    [Fact]
    public void AnUnknownRequiredPartIsRejected()
    {
        byte[] file = Start(1, 1, bits: 8, PngColorType.Grayscale).AddChunk("ABCD").Build();

        AssertFails("a part that is not in the PNG standard", file);
    }

    [Fact]
    public void ABrokenPaletteIsRejected()
    {
        AssertFails("list of colors", Start(1, 1, bits: 8, PngColorType.Palette).AddRows(0, 0).Build());
        AssertFails("list of colors", Start(1, 1, bits: 8, PngColorType.Palette).AddChunk("PLTE", 1, 2).AddRows(0, 0).Build());
        AssertFails(
            "color number 1, but its list has only 1",
            Start(1, 1, bits: 8, PngColorType.Palette).AddChunk("PLTE", 1, 2, 3).AddRows(0, 1).Build());
    }

    [Fact]
    public void AFileWithoutAHeaderIsRejected()
    {
        AssertFails("does not start with a header", new PngFileBuilder().AddRows(0, 0).Build());
    }

    [Fact]
    public void ErrorsNameTheFileAndHaveACode()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Image.FromPng([], "Hero.png"));

        Assert.Equal("SHV2003", error.Code);
        Assert.Contains("'Hero.png'", error.Message);
    }

    private static PngFileBuilder Start(
        int width, int height, byte bits, PngColorType colorType, bool isInterlaced = false)
    {
        return new PngFileBuilder().AddHeader(width, height, bits, colorType, isInterlaced);
    }

    private static PackedColor Gray(byte brightness)
    {
        return new PackedColor(brightness, brightness, brightness, 255);
    }

    private static PackedColor[] ReadPixels(byte[] file)
    {
        return [.. Image.FromPng(file, "test.png").Pixels.ToArray().Chunk(4).Select(pixel => PackedColor.FromBytes(pixel))];
    }

    private static void AssertFails(string expectedMessage, byte[] file)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Image.FromPng(file, "test.png"));
        Assert.Contains(expectedMessage, error.Message);
    }

    /// <summary>Splits a picture into the standard's seven passes, straight from the table in the standard.</summary>
    private static byte[] CreateInterlacedRows(Image image)
    {
        // For each pass: first column, first row, columns between pixels, rows between pixels.
        int[][] passes =
            [[0, 0, 8, 8], [4, 0, 8, 8], [0, 4, 4, 8], [2, 0, 4, 4], [0, 2, 2, 4], [1, 0, 2, 2], [0, 1, 1, 2]];
        List<byte> rows = [];

        foreach (int[] pass in passes)
        {
            for (int y = pass[1]; y < image.Height; y += pass[3])
            {
                List<byte> row = [];

                for (int x = pass[0]; x < image.Width; x += pass[2])
                {
                    row.AddRange(image.Pixels.Slice(((y * image.Width) + x) * 4, 4));
                }

                // A pass without columns has no rows either.
                if (row.Count > 0)
                {
                    rows.Add((byte)PngFilter.None);
                    rows.AddRange(row);
                }
            }
        }

        return [.. rows];
    }
}
