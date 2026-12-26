using Shvlchck.Games.DeepSett.Animating;

namespace Shvlchck.DeepSett.Tests.Animating;

public sealed class SideTurnTests
{
    /// <summary>With 8 steps for half a round, each step turns by one of the 16 sides.</summary>
    [Theory]
    [InlineData(0, 4, "1 2 3 4 4")]
    [InlineData(2, 14, "1 0 15 14 14")]
    [InlineData(12, 4, "13 14 15 0 1 2 3 4")]
    [InlineData(4, 12, "3 2 1 0 15 14 13 12")]
    public void ItTurnsTheShorterWayAndTowardTheViewerWhenBothAreEquallyLong(int from, int to, string expected)
    {
        SideTurn turn = new(new SeenSide(from), secondsToTurnAround: 8f / 60f, stepsPerSecond: 60);
        List<int> sides = [];

        for (int step = 0; step < expected.Split(' ').Length; step++)
        {
            turn.StepTo(new SeenSide(to));
            sides.Add(turn.Shown.Index);
        }

        Assert.Equal(expected, string.Join(' ', sides));
    }
}
