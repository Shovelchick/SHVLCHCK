namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>The seven bars of a digit, like on a pocket calculator. Step 6 of the engine replaces them with text.</summary>
[Flags]
internal enum DigitBars
{
    None = 0,
    Top = 1,
    TopLeft = 2,
    TopRight = 4,
    Middle = 8,
    BottomLeft = 16,
    BottomRight = 32,
    Bottom = 64,
}

/// <summary>Knows which bars make up each digit.</summary>
internal static class DigitShape
{
    private const DigitBars All = (DigitBars)127;

    private static readonly DigitBars[] BarsByDigit =
    [
        All & ~DigitBars.Middle,
        DigitBars.TopRight | DigitBars.BottomRight,
        All & ~(DigitBars.TopLeft | DigitBars.BottomRight),
        All & ~(DigitBars.TopLeft | DigitBars.BottomLeft),
        DigitBars.TopLeft | DigitBars.TopRight | DigitBars.Middle | DigitBars.BottomRight,
        All & ~(DigitBars.TopRight | DigitBars.BottomLeft),
        All & ~DigitBars.TopRight,
        DigitBars.Top | DigitBars.TopRight | DigitBars.BottomRight,
        All,
        All & ~DigitBars.BottomLeft,
    ];

    /// <summary>Gives the bars of one digit of a number.</summary>
    /// <param name="number">The number, which is not below 0.</param>
    /// <param name="place">0 for the last digit, 1 for the one before it, and so on.</param>
    public static DigitBars GetBars(int number, int place)
    {
        for (int skipped = 0; skipped < place; skipped++)
        {
            number /= 10;
        }

        return BarsByDigit[number % 10];
    }
}
