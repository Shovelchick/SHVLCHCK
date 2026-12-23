using System.Buffers.Binary;
using System.Text;
using Shvlchck.Core.Data;

namespace Shvlchck.Core.Tests.Data;

public sealed class PackTests
{
    private static readonly byte[] GoodPack = CreatePack(new FakeSource
    {
        ["art/ball.png"] = "a picture",
        ["empty.txt"] = "",
        ["game.json"] = "{ }",
    });

    [Fact]
    public void AGoodPackHasEveryFile()
    {
        using PackSource pack = Open(GoodPack);

        Assert.Equal(["art/ball.png", "empty.txt", "game.json"], pack.FileNames.Order(StringComparer.Ordinal));
        Assert.Equal("a picture", Encoding.UTF8.GetString(pack.Read("art/ball.png")));
        Assert.Empty(pack.Read("empty.txt"));
    }

    [Fact]
    public void AnEmptyPackWorks()
    {
        using PackSource pack = Open(CreatePack([]));

        Assert.Empty(pack.FileNames);
    }

    [Fact]
    public void TheSameFilesGiveTheSamePackInAnyOrder()
    {
        FakeSource otherOrder = new() { ["game.json"] = "{ }", ["empty.txt"] = "", ["art/ball.png"] = "a picture" };

        Assert.Equal(GoodPack, CreatePack(otherOrder));
    }

    [Fact]
    public void DamageToAnyByteIsNoticed()
    {
        for (int position = 0; position < GoodPack.Length; position++)
        {
            byte[] damaged = [.. GoodPack];
            damaged[position] ^= 0x10;

            AssertDamaged(damaged, "");
        }
    }

    [Fact]
    public void APackThatIsCutShortAnywhereIsNoticed()
    {
        for (int length = 0; length < GoodPack.Length; length++)
        {
            AssertDamaged(GoodPack[..length], "");
        }
    }

    [Fact]
    public void EachKindOfDamageHasItsOwnMessage()
    {
        AssertDamaged([1, 2, 3], "It is too short to be a pack.");
        AssertDamaged(new byte[100], "It does not start the way a pack does");
        AssertDamaged([.. GoodPack, 0], $"It should be {GoodPack.Length} bytes long, but it is {GoodPack.Length + 1}.");
        AssertDamaged(Change(PackLayout.VersionStart, 9), "It has pack version 9, but this program reads version 1.");
        AssertDamaged(Change(PackLayout.HeaderLength + 3, (byte)'x'), "Its list of files has changed.");
        AssertDamaged(Change(GoodPack.Length - 1, (byte)'x'), "The contents of 'game.json' in it have changed.");
    }

    [Fact]
    public void AnErrorSaysWhichPackAndWhatToDo()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Open([1, 2, 3]));

        Assert.Equal("SHV3004", error.Code);
        Assert.Contains("the test pack", error.Message);
        Assert.Contains("Players should download the game again.", error.Message);
    }

    /// <summary>Someone can make a pack whose checksum is right and whose records are not.</summary>
    [Theory]
    [InlineData("start", long.MaxValue)]
    [InlineData("start", 0L)]
    [InlineData("length", long.MaxValue)]
    [InlineData("length", -1L)]
    public void ImpossibleRecordsAreRefused(string field, long value)
    {
        byte[] pack = [.. GoodPack];
        int nameLength = "art/ball.png".Length;
        int fieldStart = PackLayout.HeaderLength + 2 + nameLength + (field == "length" ? 8 : 0);
        BinaryPrimitives.WriteInt64LittleEndian(pack.AsSpan(fieldStart), value);
        RenewChecksum(pack);

        AssertDamaged(pack, "Its record of 'art/ball.png' is wrong.");
    }

    [Fact]
    public void ANameThatLeavesTheDataIsRefused()
    {
        AssertDamaged(CreatePack(new FakeSource { ["../../evil.exe"] = "x" }), "Its record of '../../evil.exe' is wrong.");
    }

    [Fact]
    public void AWrongNumberOfFilesIsRefused()
    {
        byte[] pack = Change(PackLayout.FileCountStart, 4);
        RenewChecksum(pack);

        AssertDamaged(pack, "Its list of files is not complete.");
    }

    private static void AssertDamaged(byte[] pack, string expectedMessage)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => ReadEverything(pack));
        Assert.Equal("SHV3004", error.Code);
        Assert.Contains(expectedMessage, error.Message);
    }

    private static void ReadEverything(byte[] contents)
    {
        using PackSource pack = Open(contents);

        foreach (string name in pack.FileNames)
        {
            pack.Read(name);
        }
    }

    private static byte[] Change(int position, byte value)
    {
        byte[] pack = [.. GoodPack];
        pack[position] = value;
        return pack;
    }

    private static void RenewChecksum(byte[] pack)
    {
        int indexLength = (int)BinaryPrimitives.ReadInt64LittleEndian(pack.AsSpan(PackLayout.IndexLengthStart));
        byte[] checksum = PackChecksum.Calculate(pack, pack.AsSpan(PackLayout.HeaderLength, indexLength));
        checksum.CopyTo(pack.AsSpan(PackLayout.ChecksumStart));
    }

    private static PackSource Open(byte[] contents)
    {
        return new PackSource(new MemoryStream(contents), "the test pack");
    }

    private static byte[] CreatePack(FakeSource source)
    {
        using MemoryStream stream = new();
        PackWriter.Write(stream, source);
        return stream.ToArray();
    }

    private sealed class FakeSource : Dictionary<string, string>, IDataSource
    {
        public IReadOnlyCollection<string> FileNames => Keys;

        public byte[] Read(string name)
        {
            return Encoding.UTF8.GetBytes(this[name]);
        }

        public string Describe(string name)
        {
            return name;
        }

        public void Dispose()
        {
        }
    }
}
