namespace Shvlchck.Graphics.Rendering;

/// <summary>Sorts the things to draw by key. Entries with the same key keep their order.</summary>
/// <remarks>
/// A radix sort goes through the entries once for each byte of the key, which beats comparing them when there are many.
/// It keeps its memory between frames.
/// </remarks>
internal sealed class RadixSorter
{
    private const int BitsPerDigit = 8;
    private const int DigitCount = sizeof(ulong) * 8 / BitsPerDigit;
    private const int DigitValues = 1 << BitsPerDigit;

    /// <summary>How often each value of each digit occurs. The digits follow each other.</summary>
    private readonly int[] occurrences = new int[DigitCount * DigitValues];

    private SortEntry[] scratch = [];

    public void Sort(Span<SortEntry> entries)
    {
        if (IsSorted(entries))
        {
            return;
        }

        if (scratch.Length < entries.Length)
        {
            // Growing to twice the size means that a slowly growing game does not need new memory for every frame.
            scratch = new SortEntry[Math.Max(entries.Length, scratch.Length * 2)];
        }

        CountDigits(entries);
        Span<SortEntry> source = entries;
        Span<SortEntry> destination = scratch.AsSpan(0, entries.Length);

        for (int digit = 0; digit < DigitCount; digit++)
        {
            Span<int> digitOccurrences = occurrences.AsSpan(digit * DigitValues, DigitValues);

            // Most digits are the same everywhere, such as the layers of a game that has only one.
            if (digitOccurrences[GetDigit(source[0].Key, digit)] == entries.Length)
            {
                continue;
            }

            SortByDigit(source, destination, digit, digitOccurrences);
            Span<SortEntry> swapped = source;
            source = destination;
            destination = swapped;
        }

        if (source != entries)
        {
            source.CopyTo(entries);
        }
    }

    private static bool IsSorted(ReadOnlySpan<SortEntry> entries)
    {
        for (int index = 1; index < entries.Length; index++)
        {
            if (entries[index].Key < entries[index - 1].Key)
            {
                return false;
            }
        }

        return true;
    }

    private static int GetDigit(ulong key, int digit)
    {
        return (int)(key >> (digit * BitsPerDigit)) & (DigitValues - 1);
    }

    private static void SortByDigit(
        ReadOnlySpan<SortEntry> source, Span<SortEntry> destination, int digit, Span<int> digitOccurrences)
    {
        // Turn the number of entries with each value into the place of the first one.
        int nextStart = 0;

        for (int value = 0; value < DigitValues; value++)
        {
            int count = digitOccurrences[value];
            digitOccurrences[value] = nextStart;
            nextStart += count;
        }

        foreach (SortEntry entry in source)
        {
            int value = GetDigit(entry.Key, digit);
            destination[digitOccurrences[value]] = entry;
            digitOccurrences[value]++;
        }
    }

    private void CountDigits(ReadOnlySpan<SortEntry> entries)
    {
        Array.Clear(occurrences);

        foreach (SortEntry entry in entries)
        {
            for (int digit = 0; digit < DigitCount; digit++)
            {
                occurrences[(digit * DigitValues) + GetDigit(entry.Key, digit)]++;
            }
        }
    }
}
