using Shvlchck.Cli.Tests;
using Shvlchck.Core;

namespace Shvlchck.Audio.Tests;

public sealed class WavReaderTests
{
    [Fact]
    public void SixteenBitSamplesBecomeNumbersFromMinusOneToOne()
    {
        Sound sound = Read(WavFileBuilder.Create(WavFileBuilder.ToBytes(0, 16384, -32768, 32767)));

        Assert.Equal([0f, 0.5f, -1f, 32767f / 32768f], GetSamples(sound, side: 0));
        Assert.Equal(4f / 8000f, sound.Seconds);
    }

    [Fact]
    public void TwoChannelsAreLeftAndRight()
    {
        Sound sound = Read(WavFileBuilder.Create(WavFileBuilder.ToBytes(16384, -16384, 8192, 0), channels: 2));

        Assert.Equal([0.5f, 0.25f], GetSamples(sound, side: 0));
        Assert.Equal([-0.5f, 0f], GetSamples(sound, side: 1));
    }

    [Theory]
    [InlineData(8, new byte[] { 128, 192, 0 })]
    [InlineData(24, new byte[] { 0, 0, 0, 0, 0, 0x40, 0, 0, 0x80 })]
    [InlineData(32, new byte[] { 0, 0, 0, 0, 0, 0, 0, 0x40, 0, 0, 0, 0x80 })]
    public void OtherSizesOfSamplesGiveTheSameNumbers(ushort bits, byte[] data)
    {
        Sound sound = Read(WavFileBuilder.Create(data, bits: bits));

        Assert.Equal([0f, 0.5f, -1f], GetSamples(sound, side: 0));
    }

    [Fact]
    public void FloatingPointSamplesAreTakenAsTheyAre()
    {
        byte[] data = [.. BitConverter.GetBytes(0.3f), .. BitConverter.GetBytes(-0.7f)];

        Assert.Equal([0.3f, -0.7f], GetSamples(Read(WavFileBuilder.Create(data, WavFileBuilder.FloatingPoint, bits: 32)), side: 0));
    }

    [Fact]
    public void AnExtendedFormatNamesTheRealKindFurtherOn()
    {
        byte[] format =
        [
            .. WavFileBuilder.CreateFormat(WavFileBuilder.Extended, channels: 1, samplesPerSecond: 8000, bits: 16),
            .. new byte[8],
            .. BitConverter.GetBytes(WavFileBuilder.WholeNumbers),
            .. new byte[14],
        ];
        byte[] file = WavFileBuilder.CreateFile(
            WavFileBuilder.CreateChunk("fmt ", format), WavFileBuilder.CreateChunk("data", WavFileBuilder.ToBytes(16384)));

        Assert.Equal([0.5f], GetSamples(Read(file), side: 0));
    }

    [Fact]
    public void OtherChunksAreSkippedAlsoWhenTheirLengthIsOdd()
    {
        byte[] file = WavFileBuilder.CreateFile(
            WavFileBuilder.CreateChunk("LIST", [1, 2, 3]),
            WavFileBuilder.CreateChunk("fmt ", WavFileBuilder.CreateFormat(WavFileBuilder.WholeNumbers, 1, 8000, 16)),
            WavFileBuilder.CreateChunk("note", [1]),
            WavFileBuilder.CreateChunk("data", WavFileBuilder.ToBytes(16384)));

        Assert.Equal([0.5f], GetSamples(Read(file), side: 0));
    }

    [Fact]
    public void AnUnfinishedSampleAtTheEndIsIgnored()
    {
        Assert.Equal([0.5f], GetSamples(Read(WavFileBuilder.Create([0, 0x40, 7])), side: 0));
    }

    [Fact]
    public void AFileOfAnotherKindIsRefusedWithAdvice()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Sound.FromWav("OggS and more text"u8, "sounds/hit.wav"));

        Assert.Equal("SHV5001", error.Code);
        Assert.Contains("'sounds/hit.wav'", error.Message);
        Assert.Contains("It is not a WAV file.", error.Message);
        Assert.Contains("save it as a WAV file with 16 bits", error.Message);
    }

    [Theory]
    [InlineData(2, 1, 8000, 4, "kind 2 with 4 bits")]
    [InlineData(3, 1, 8000, 64, "kind 3 with 64 bits")]
    [InlineData(1, 6, 8000, 16, "It has 6 channels")]
    [InlineData(1, 0, 8000, 16, "It has 0 channels")]
    [InlineData(1, 1, 0, 16, "It has 0 samples per second")]
    public void FormatsThatAreNotSupportedAreNamed(ushort kind, ushort channels, uint samplesPerSecond, ushort bits, string expected)
    {
        byte[] file = WavFileBuilder.Create(new byte[16], kind, channels, samplesPerSecond, bits);

        Assert.Contains(expected, GetError(file));
    }

    [Fact]
    public void AFileWithoutSoundIsRefused()
    {
        Assert.Contains("It has no sound in it.", GetError(WavFileBuilder.Create([])));
        Assert.Contains("is missing", GetError(WavFileBuilder.CreateFile()));
    }

    [Fact]
    public void SamplesThatAreNotNumbersAreRefused()
    {
        byte[] file = WavFileBuilder.Create(BitConverter.GetBytes(float.NaN), WavFileBuilder.FloatingPoint, bits: 32);

        Assert.Contains("not ordinary numbers", GetError(file));
    }

    /// <summary>A damaged file must give the engine's own error at every length, and never another one.</summary>
    [Fact]
    public void AFileThatIsCutOffAnywhereIsRefused()
    {
        byte[] file = WavFileBuilder.Create(WavFileBuilder.ToBytes(1, 2, 3, 4));

        for (int length = 0; length < file.Length; length++)
        {
            Assert.Contains("SHV5001", GetError(file[..length]));
        }
    }

    [Fact]
    public void LoadReadsASoundFromTheGamesData()
    {
        using TemporaryFolder folder = new();
        File.WriteAllBytes(folder.PathTo("hit.wav"), WavFileBuilder.Create(WavFileBuilder.ToBytes(0, 16384)));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        Assert.Equal([0f, 0.5f], GetSamples(Sound.Load(data, "hit.wav"), side: 0));
        Assert.Contains("missing.wav", Assert.Throws<ShvlchckException>(() => Sound.Load(data, "missing.wav")).Message);
    }

    private static string GetError(byte[] file)
    {
        return Assert.Throws<ShvlchckException>(() => Read(file)).Message;
    }

    private static Sound Read(byte[] file)
    {
        return Sound.FromWav(file, "test.wav");
    }

    private static float[] GetSamples(Sound sound, int side)
    {
        return [.. Enumerable.Range(0, sound.Length).Select(index => sound.GetSample(index, side))];
    }
}
