using Shvlchck.Games.Breakout.Drawing;

namespace Shvlchck.Breakout.Tests;

public sealed class DigitShapeTests
{
    [Fact]
    public void EveryDigitLooksDifferent()
    {
        Assert.Equal(10, Enumerable.Range(0, 10).Select(digit => DigitShape.GetBars(digit, 0)).Distinct().Count());
    }

    [Theory]
    [InlineData(0, 7)]
    [InlineData(1, 4)]
    [InlineData(2, 1)]
    [InlineData(3, 0)]
    public void ANumberIsReadFromItsLastDigit(int place, int expectedDigit)
    {
        Assert.Equal(DigitShape.GetBars(expectedDigit, 0), DigitShape.GetBars(147, place));
    }
}
