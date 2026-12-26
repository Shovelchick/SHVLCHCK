using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

public sealed class MovingLedgeTests
{
    [Fact]
    public void ItKnowsWhereItWasBeforeTheLastStep()
    {
        MovingLedge ledge = new(new Vector2(1f, 2f), width: 3f);

        ledge.MoveTo(new Vector2(1.5f, 2.25f));

        Assert.Equal(new Vector2(1.5f, 2.25f), ledge.UpperLeft);
        Assert.Equal(new Vector2(1f, 2f), ledge.PreviousUpperLeft);
        Assert.Equal(3f, ledge.Width);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void AWidthThatHoldsNobodyIsRefused(float width)
    {
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(() => new MovingLedge(Vector2.Zero, width));

        Assert.Contains("wider than 0", exception.Message, StringComparison.Ordinal);
    }
}
