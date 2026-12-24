using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace Shvlchck.Core.Data;

/// <summary>Reads data from a pack, in place. Only the index stays in memory, and nothing is ever written to disk.</summary>
internal sealed class PackSource : IDataSource
{
    private readonly Lock reading = new();
    private readonly Stream pack;
    private readonly string packName;
    private readonly Dictionary<string, PackEntry> entries;

    /// <summary>Opens a pack and closes the stream when it is disposed, or when the pack is damaged.</summary>
    /// <param name="pack">The pack, which must allow moving to any place in it.</param>
    /// <param name="packName">Where the pack is, for error messages.</param>
    public PackSource(Stream pack, string packName)
    {
        this.pack = pack;
        this.packName = packName;

        try
        {
            entries = ReadIndex();
        }
        catch
        {
            pack.Dispose();
            throw;
        }
    }

    public IReadOnlyCollection<string> FileNames => entries.Keys;

    public byte[] Read(string name)
    {
        PackEntry entry = entries[name];
        byte[] contents = new byte[entry.Length];

        lock (reading)
        {
            pack.Position = entry.Start;
            pack.ReadExactly(contents);
        }

        return SHA256.HashData(contents).AsSpan().SequenceEqual(entry.Checksum)
            ? contents
            : throw CreateDamageError($"The contents of '{name}' in it have changed.");
    }

    public string Describe(string name)
    {
        return $"{name} in {packName}";
    }

    public void Dispose()
    {
        pack.Dispose();
    }

    private Dictionary<string, PackEntry> ReadIndex()
    {
        if (pack.Length < PackLayout.HeaderLength)
        {
            throw CreateDamageError("It is too short to be a pack.");
        }

        byte[] header = new byte[PackLayout.HeaderLength];
        pack.Position = 0;
        pack.ReadExactly(header);
        CheckHeader(header);

        long indexLength = BinaryPrimitives.ReadInt64LittleEndian(header.AsSpan(PackLayout.IndexLengthStart));

        if (indexLength < 0 || indexLength > Math.Min(PackLayout.LongestIndex, pack.Length - PackLayout.HeaderLength))
        {
            throw CreateDamageError("Its list of files has an impossible length.");
        }

        byte[] index = new byte[indexLength];
        pack.ReadExactly(index);

        if (!PackChecksum.Calculate(header, index).AsSpan().SequenceEqual(header.AsSpan(PackLayout.ChecksumStart)))
        {
            throw CreateDamageError("Its list of files has changed.");
        }

        int fileCount = BinaryPrimitives.ReadInt32LittleEndian(header.AsSpan(PackLayout.FileCountStart));
        return ReadRecords(index, fileCount);
    }

    private void CheckHeader(ReadOnlySpan<byte> header)
    {
        if (!header.StartsWith(PackLayout.Signature))
        {
            throw CreateDamageError("It does not start the way a pack does, so it is damaged or is another kind of file.");
        }

        int version = BinaryPrimitives.ReadInt32LittleEndian(header[PackLayout.VersionStart..]);

        if (version != PackLayout.Version)
        {
            throw CreateDamageError($"It has pack version {version}, but this program reads version {PackLayout.Version}.");
        }

        long packLength = BinaryPrimitives.ReadInt64LittleEndian(header[PackLayout.PackLengthStart..]);

        if (packLength != pack.Length)
        {
            throw CreateDamageError($"It should be {packLength} bytes long, but it is {pack.Length}.");
        }
    }

    /// <summary>Reads the index. The checksum was right, but a pack made on purpose to cause trouble can still be wrong.</summary>
    private Dictionary<string, PackEntry> ReadRecords(ReadOnlySpan<byte> index, int fileCount)
    {
        Dictionary<string, PackEntry> records = new(StringComparer.Ordinal);
        long contentsStart = PackLayout.HeaderLength + index.Length;

        while (!index.IsEmpty)
        {
            int nameLength = index.Length < 2 ? 0 : BinaryPrimitives.ReadUInt16LittleEndian(index);
            int recordLength = PackLayout.RecordLengthWithoutName + nameLength;

            if (index.Length < recordLength)
            {
                throw CreateDamageError("Its list of files ends too early.");
            }

            string name = Encoding.UTF8.GetString(index.Slice(2, nameLength));
            ReadOnlySpan<byte> numbers = index[(2 + nameLength)..recordLength];
            long start = BinaryPrimitives.ReadInt64LittleEndian(numbers);
            long length = BinaryPrimitives.ReadInt64LittleEndian(numbers[8..]);
            bool isInside = start >= contentsStart && start <= pack.Length && length >= 0 && length <= pack.Length - start;

            if (!isInside || length > Array.MaxLength || DataNames.FindMistake(name) is not null
                || !records.TryAdd(name, new PackEntry(name, start, (int)length, numbers[16..].ToArray())))
            {
                throw CreateDamageError($"Its record of '{name}' is wrong.");
            }

            index = index[recordLength..];
        }

        return records.Count == fileCount ? records : throw CreateDamageError("Its list of files is not complete.");
    }

    private ShvlchckException CreateDamageError(string problem)
    {
        return new ShvlchckException(
            DataErrorCodes.DamagedPack,
            $"Could not read the game's data from {packName}. {problem} Players should download the game again. If you made "
                + "the pack, make it again with the pack or export command.");
    }
}
