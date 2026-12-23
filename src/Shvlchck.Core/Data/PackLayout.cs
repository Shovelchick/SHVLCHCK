namespace Shvlchck.Core.Data;

/// <summary>How a pack file is laid out. All numbers are little-endian.</summary>
/// <remarks>
/// <para>A pack has three parts: a header, an index with one record for each file, and the contents of the files.</para>
/// <para>
/// Header: the signature (8 bytes), the version (4), the number of files (4), the length of the index (8), the length of
/// the whole pack (8), and the SHA-256 checksum of the header so far and the index (32).
/// </para>
/// <para>
/// Index record: the length of the name (2), the name in UTF-8, where the contents start in the pack (8), their length (8)
/// and their SHA-256 checksum (32). The records are in the order of their names.
/// </para>
/// </remarks>
internal static class PackLayout
{
    public const int Version = 1;

    public const int VersionStart = 8;
    public const int FileCountStart = 12;
    public const int IndexLengthStart = 16;
    public const int PackLengthStart = 24;
    public const int ChecksumStart = 32;
    public const int HeaderLength = 64;

    /// <summary>The bytes of an index record besides the name.</summary>
    public const int RecordLengthWithoutName = 2 + 8 + 8 + 32;

    /// <summary>Far more than any game needs. It stops a damaged pack from using up the memory.</summary>
    public const int LongestIndex = 256 * 1024 * 1024;

    public static ReadOnlySpan<byte> Signature => "GAMEPACK"u8;
}

/// <summary>Where one file is in a pack.</summary>
internal sealed record PackEntry(string Name, long Start, int Length, byte[] Checksum);
