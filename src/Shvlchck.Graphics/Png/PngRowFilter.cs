namespace Shvlchck.Graphics.Png;

/// <summary>Turns the rows of a PNG file back into their real values.</summary>
internal static class PngRowFilter
{
    /// <summary>Undoes the filter of one row in place.</summary>
    /// <param name="filter">The filter that the row uses.</param>
    /// <param name="row">The row to change.</param>
    /// <param name="rowAbove">The finished row above it, or zeros for the first row.</param>
    /// <param name="distance">How many bytes back the pixel on the left is.</param>
    /// <returns>False when the filter does not exist.</returns>
    public static bool TryUndo(PngFilter filter, Span<byte> row, ReadOnlySpan<byte> rowAbove, int distance)
    {
        switch (filter)
        {
            case PngFilter.None:
                return true;
            case PngFilter.Left:
                UndoLeft(row, distance);
                return true;
            case PngFilter.Up:
                UndoUp(row, rowAbove);
                return true;
            case PngFilter.Average:
                UndoAverage(row, rowAbove, distance);
                return true;
            case PngFilter.Paeth:
                UndoPaeth(row, rowAbove, distance);
                return true;
            default:
                return false;
        }
    }

    private static void UndoLeft(Span<byte> row, int distance)
    {
        for (int index = distance; index < row.Length; index++)
        {
            row[index] += row[index - distance];
        }
    }

    private static void UndoUp(Span<byte> row, ReadOnlySpan<byte> rowAbove)
    {
        for (int index = 0; index < row.Length; index++)
        {
            row[index] += rowAbove[index];
        }
    }

    private static void UndoAverage(Span<byte> row, ReadOnlySpan<byte> rowAbove, int distance)
    {
        for (int index = 0; index < row.Length; index++)
        {
            int left = index >= distance ? row[index - distance] : 0;
            row[index] += (byte)((left + rowAbove[index]) / 2);
        }
    }

    private static void UndoPaeth(Span<byte> row, ReadOnlySpan<byte> rowAbove, int distance)
    {
        for (int index = 0; index < row.Length; index++)
        {
            bool hasLeftNeighbor = index >= distance;
            int left = hasLeftNeighbor ? row[index - distance] : 0;
            int aboveLeft = hasLeftNeighbor ? rowAbove[index - distance] : 0;
            row[index] += PredictPaeth(left, rowAbove[index], aboveLeft);
        }
    }

    /// <summary>Picks the neighbor closest to left + above - above left. The standard says who wins a tie.</summary>
    private static byte PredictPaeth(int left, int above, int aboveLeft)
    {
        int leftDifference = Math.Abs(above - aboveLeft);
        int aboveDifference = Math.Abs(left - aboveLeft);
        int aboveLeftDifference = Math.Abs(left + above - (2 * aboveLeft));

        if (leftDifference <= aboveDifference && leftDifference <= aboveLeftDifference)
        {
            return (byte)left;
        }

        return (byte)(aboveDifference <= aboveLeftDifference ? above : aboveLeft);
    }
}
