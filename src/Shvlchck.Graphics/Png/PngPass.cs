namespace Shvlchck.Graphics.Png;

/// <summary>One of the smaller pictures that an interlaced PNG is split into. An ordinary PNG has a single pass.</summary>
/// <param name="FirstX">The column of the pass's first pixel in the whole picture.</param>
/// <param name="FirstY">The row of the pass's first pixel in the whole picture.</param>
/// <param name="StepX">How many columns apart the pixels are.</param>
/// <param name="StepY">How many rows apart the pixels are.</param>
internal readonly record struct PngPass(int FirstX, int FirstY, int StepX, int StepY)
{
    private static readonly PngPass[] WholePicture = [new(0, 0, 1, 1)];

    /// <summary>The seven passes of the standard's Adam7 method.</summary>
    private static readonly PngPass[] Interlaced =
    [
        new(0, 0, 8, 8),
        new(4, 0, 8, 8),
        new(0, 4, 4, 8),
        new(2, 0, 4, 4),
        new(0, 2, 2, 4),
        new(1, 0, 2, 2),
        new(0, 1, 1, 2),
    ];

    public static ReadOnlySpan<PngPass> GetPasses(in PngHeader header)
    {
        return header.IsInterlaced ? Interlaced : WholePicture;
    }

    /// <summary>Gives the number of pixels in each of this pass's rows, which is 0 for a picture that is too narrow.</summary>
    public int GetWidth(in PngHeader header)
    {
        return CountSteps(header.Width - FirstX, StepX);
    }

    /// <summary>Gives the number of rows in this pass, which is 0 for a picture that is too low.</summary>
    public int GetHeight(in PngHeader header)
    {
        return CountSteps(header.Height - FirstY, StepY);
    }

    /// <summary>Gives the number of bytes that this pass takes, with one filter byte in front of each row.</summary>
    public long GetLength(in PngHeader header)
    {
        int width = GetWidth(header);
        return width == 0 ? 0 : (long)GetHeight(header) * (1 + header.GetRowLength(width));
    }

    private static int CountSteps(int available, int step)
    {
        return available <= 0 ? 0 : ((available - 1) / step) + 1;
    }
}
