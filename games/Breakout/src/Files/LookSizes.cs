using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The sizes of everything that is only drawn and never touched by the ball.</summary>
internal sealed record LookSizes
{
    [DataValue("The gap that is drawn between two bricks. The ball does not notice it.", Minimum = 0, Maximum = 1)]
    public required float BrickGap { get; init; }

    [DataValue("The arrow above a ball that is ready to start.", Minimum = 0.1, Maximum = 10)]
    public required float Arrow { get; init; }

    [DataValue("The distance from the middle of the ball to the middle of the arrow.", Minimum = 0, Maximum = 10)]
    public required float ArrowDistance { get; init; }

    [DataValue("The star for winning a level.", Minimum = 0.1, Maximum = 50)]
    public required float Star { get; init; }
}
