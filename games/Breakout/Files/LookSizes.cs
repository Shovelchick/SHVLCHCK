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

    [DataValue("The stars for winning and the cross for losing.", Minimum = 0.1, Maximum = 50)]
    public required float Result { get; init; }

    [DataValue("The distance from the middle of one star to the next.", Minimum = 0, Maximum = 50)]
    public required float ResultSpacing { get; init; }

    [DataValue("How many digits the score has.", Minimum = 1, Maximum = 9)]
    public required int DigitCount { get; init; }

    [DataValue("The width of a digit.", Minimum = 0.1, Maximum = 10)]
    public required float DigitWidth { get; init; }

    [DataValue("The height of a digit.", Minimum = 0.1, Maximum = 10)]
    public required float DigitHeight { get; init; }

    [DataValue("The thickness of the bars that make up a digit.", Minimum = 0.01, Maximum = 5)]
    public required float DigitThickness { get; init; }

    [DataValue("The distance from the middle of one digit to the next.", Minimum = 0, Maximum = 10)]
    public required float DigitSpacing { get; init; }

    [DataValue("The balls that show the lives.", Minimum = 0.1, Maximum = 10)]
    public required float Life { get; init; }

    [DataValue("The distance from the middle of one life to the next.", Minimum = 0, Maximum = 10)]
    public required float LifeSpacing { get; init; }

    [DataValue("The squares that show the levels.", Minimum = 0.1, Maximum = 10)]
    public required float Level { get; init; }

    [DataValue("The distance from the middle of one level's square to the next.", Minimum = 0, Maximum = 10)]
    public required float LevelSpacing { get; init; }
}
