namespace Shvlchck.Graphics.Png;

/// <summary>The CRC-32 checksum that ends every part of a PNG file.</summary>
internal static class PngChecksum
{
    private const uint Polynomial = 0xEDB88320;

    private static readonly uint[] Remainders = CreateRemainders();

    /// <summary>Calculates the checksum of a chunk's type and data, which follow each other in the file.</summary>
    public static uint Calculate(ReadOnlySpan<byte> typeAndData)
    {
        uint checksum = uint.MaxValue;

        foreach (byte value in typeAndData)
        {
            checksum = Remainders[(byte)(checksum ^ value)] ^ (checksum >> 8);
        }

        return ~checksum;
    }

    /// <summary>Works out the effect of every possible byte once, so that a checksum takes one step for each byte.</summary>
    private static uint[] CreateRemainders()
    {
        uint[] remainders = new uint[256];

        for (uint value = 0; value < remainders.Length; value++)
        {
            uint remainder = value;

            for (int bit = 0; bit < 8; bit++)
            {
                bool isLowestBitSet = (remainder & 1) != 0;
                remainder >>= 1;

                if (isLowestBitSet)
                {
                    remainder ^= Polynomial;
                }
            }

            remainders[value] = remainder;
        }

        return remainders;
    }
}
