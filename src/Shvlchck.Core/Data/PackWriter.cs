using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace Shvlchck.Core.Data;

/// <summary>Puts all of a game's data into one pack. The same data always gives the same pack.</summary>
internal static class PackWriter
{
    /// <summary>Writes the pack to a stream that starts empty.</summary>
    public static void Write(Stream pack, IDataSource source)
    {
        string[] names = [.. source.FileNames.Order(StringComparer.Ordinal)];
        long indexLength = names.Sum(name => (long)PackLayout.RecordLengthWithoutName + Encoding.UTF8.GetByteCount(name));
        long nextStart = PackLayout.HeaderLength + indexLength;
        List<PackEntry> entries = [];

        // The contents go first, because the index needs their checksums.
        pack.SetLength(nextStart);
        pack.Position = nextStart;

        foreach (string name in names)
        {
            byte[] contents = source.Read(name);
            pack.Write(contents);
            entries.Add(new PackEntry(name, nextStart, contents.Length, SHA256.HashData(contents)));
            nextStart += contents.Length;
        }

        byte[] index = CreateIndex(entries);
        pack.Position = 0;
        pack.Write(CreateHeader(entries.Count, index, packLength: nextStart));
        pack.Write(index);
    }

    private static byte[] CreateIndex(List<PackEntry> entries)
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);

        foreach (PackEntry entry in entries)
        {
            byte[] name = Encoding.UTF8.GetBytes(entry.Name);
            writer.Write(checked((ushort)name.Length));
            writer.Write(name);
            writer.Write(entry.Start);
            writer.Write((long)entry.Length);
            writer.Write(entry.Checksum);
        }

        return stream.ToArray();
    }

    private static byte[] CreateHeader(int fileCount, byte[] index, long packLength)
    {
        byte[] header = new byte[PackLayout.HeaderLength];
        PackLayout.Signature.CopyTo(header);
        BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(PackLayout.VersionStart), PackLayout.Version);
        BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(PackLayout.FileCountStart), fileCount);
        BinaryPrimitives.WriteInt64LittleEndian(header.AsSpan(PackLayout.IndexLengthStart), index.Length);
        BinaryPrimitives.WriteInt64LittleEndian(header.AsSpan(PackLayout.PackLengthStart), packLength);
        PackChecksum.Calculate(header, index).CopyTo(header.AsSpan(PackLayout.ChecksumStart));
        return header;
    }
}

/// <summary>Calculates the checksum that protects a pack's header and index.</summary>
internal static class PackChecksum
{
    public static byte[] Calculate(ReadOnlySpan<byte> header, ReadOnlySpan<byte> index)
    {
        using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(header[..PackLayout.ChecksumStart]);
        hash.AppendData(index);
        return hash.GetHashAndReset();
    }
}
