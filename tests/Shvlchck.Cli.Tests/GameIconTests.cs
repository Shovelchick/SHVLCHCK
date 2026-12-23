using System.Buffers.Binary;
using System.Text;
using Shvlchck.Cli.Export;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Cli.Tests;

public sealed class GameIconTests
{
    private static readonly Image Picture = CreatePicture();

    [Fact]
    public void TheWindowsIconHoldsEachSize()
    {
        byte[] icon = GameIcon.ToWindowsIcon(Picture);
        int count = BinaryPrimitives.ReadInt16LittleEndian(icon.AsSpan(4));

        int[] sizes =
        [
            .. Enumerable.Range(0, count).Select(index =>
            {
                ReadOnlySpan<byte> entry = icon.AsSpan(6 + (index * 16), 16);
                int length = BinaryPrimitives.ReadInt32LittleEndian(entry[8..]);
                int start = BinaryPrimitives.ReadInt32LittleEndian(entry[12..]);
                Image picture = Image.FromPng(icon.AsSpan(start, length), "icon");
                Assert.Equal(picture.Width % 256, entry[0]);
                return picture.Width;
            }),
        ];

        Assert.Equal([16, 32, 64, 128, 256], sizes);
    }

    [Fact]
    public void TheMacIconHoldsEachSize()
    {
        byte[] icon = GameIcon.ToMacIcon(Picture);
        List<(string Name, int Size)> pictures = [];

        Assert.Equal("icns", Encoding.ASCII.GetString(icon, 0, 4));
        Assert.Equal(icon.Length, BinaryPrimitives.ReadInt32BigEndian(icon.AsSpan(4)));

        for (int start = 8; start < icon.Length;)
        {
            int length = BinaryPrimitives.ReadInt32BigEndian(icon.AsSpan(start + 4));
            Image picture = Image.FromPng(icon.AsSpan(start + 8, length - 8), "icon");
            pictures.Add((Encoding.ASCII.GetString(icon, start, 4), picture.Width));
            start += length;
        }

        Assert.Equal(
            [
                ("ic11", 32), ("ic12", 64), ("ic07", 128), ("ic13", 256), ("ic08", 256), ("ic14", 512), ("ic09", 512),
                ("ic10", 1024),
            ],
            pictures);
    }

    [Fact]
    public void SeeThroughPixelsDoNotChangeTheColorOfAnEdge()
    {
        Image picture = new(2, 2);
        picture.SetPixel(0, 0, Color.White);
        picture.SetPixel(1, 0, Color.White);

        Color average = GameIcon.Shrink(picture, 1).GetPixel(0, 0);

        Assert.Equal((1f, 1f, 1f), (average.Red, average.Green, average.Blue));
        Assert.Equal(0.5f, average.Alpha, tolerance: 0.01f);
    }

    [Fact]
    public void OnlyTheRightSizeIsAccepted()
    {
        Assert.Null(GameIcon.FindMistake(Picture));
        Assert.Contains("512 by 1024 pixels", GameIcon.FindMistake(new Image(512, 1024)));
    }

    private static Image CreatePicture()
    {
        Image picture = new(GameIcon.PictureSize, GameIcon.PictureSize);
        picture.SetPixel(0, 0, Color.White);
        return picture;
    }
}
