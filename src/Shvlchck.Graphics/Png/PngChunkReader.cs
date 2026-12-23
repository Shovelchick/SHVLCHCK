using System.Buffers.Binary;

namespace Shvlchck.Graphics.Png;

/// <summary>Walks through the chunks of a PNG file and checks that none of them is damaged.</summary>
internal ref struct PngChunkReader
{
    private readonly PngErrors errors;
    private ReadOnlySpan<byte> remaining;

    public PngChunkReader(ReadOnlySpan<byte> file, PngErrors errors)
    {
        this.errors = errors;

        if (!file.StartsWith(PngFormat.Signature))
        {
            throw errors.Create("Its contents are not a PNG picture, even if its name says so.");
        }

        remaining = file[PngFormat.Signature.Length..];
    }

    /// <summary>The four letters that say what the current chunk is.</summary>
    public ReadOnlySpan<byte> Type { get; private set; }

    public ReadOnlySpan<byte> Data { get; private set; }

    /// <summary>A reader may skip a chunk that it does not know, unless the first letter is a capital.</summary>
    public readonly bool IsRequired => char.IsAsciiLetterUpper((char)Type[0]);

    /// <summary>Moves to the next chunk.</summary>
    public void ReadNext()
    {
        uint dataLength = BinaryPrimitives.ReadUInt32BigEndian(Take(PngFormat.FieldLength));

        if (dataLength > int.MaxValue - PngFormat.FieldLength)
        {
            throw errors.Create("It is damaged, because one of its parts says that it is impossibly long.");
        }

        ReadOnlySpan<byte> typeAndData = Take(PngFormat.FieldLength + (int)dataLength);
        uint expectedChecksum = BinaryPrimitives.ReadUInt32BigEndian(Take(PngFormat.FieldLength));

        if (PngChecksum.Calculate(typeAndData) != expectedChecksum)
        {
            throw errors.Create("It is damaged, because a checksum in it is wrong.");
        }

        Type = typeAndData[..PngFormat.FieldLength];
        Data = typeAndData[PngFormat.FieldLength..];
    }

    private ReadOnlySpan<byte> Take(int length)
    {
        if (length > remaining.Length)
        {
            throw errors.Create("It is not complete, because the file ends too early.");
        }

        ReadOnlySpan<byte> taken = remaining[..length];
        remaining = remaining[length..];
        return taken;
    }
}
