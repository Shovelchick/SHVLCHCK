namespace Shvlchck.Core.Data;

/// <summary>Turns a place in a file into a line number.</summary>
internal static class LineFinder
{
    /// <summary>Returns the line, starting at 1, of the byte at the offset.</summary>
    public static int Find(ReadOnlySpan<byte> text, long offset)
    {
        return text[..(int)Math.Min(offset, text.Length)].Count((byte)'\n') + 1;
    }
}
