using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Platforming;

/// <summary>Every value that changes how a character that runs and jumps feels.</summary>
/// <remarks>Heights and distances are in tiles, so that they can be compared with a map.</remarks>
internal sealed record CharacterFeel
{
    [DataValue("The size of the box that touches the ground and the walls. The picture of the character can be larger.")]
    public required CharacterSize Size { get; init; }

    [DataValue("How the character runs.")]
    public required RunFeel Run { get; init; }

    [DataValue("How the character jumps and falls.")]
    public required JumpFeel Jump { get; init; }

    [DataValue("Small helps that make a jump work when the player only just missed. Each one is off when it is 0.")]
    public required JumpHelps Helps { get; init; }
}

/// <summary>The size of a character's box.</summary>
internal sealed record CharacterSize
{
    [DataValue("The width in tiles.", Minimum = 0.1, Maximum = 1)]
    public required float TilesWide { get; init; }

    [DataValue(
        "The height in tiles. A little less than a whole number lets the character through a gap of that many tiles.",
        Minimum = 0.1,
        Maximum = 10)]
    public required float TilesHigh { get; init; }
}

/// <summary>How a character speeds up and slows down.</summary>
internal sealed record RunFeel
{
    [DataValue("The full speed, in tiles per second. A stick that is pushed only partly gives less.", Minimum = 0.1, Maximum = 100)]
    public required float TilesPerSecond { get; init; }

    [DataValue("How fast the speed changes on the ground.")]
    public required SpeedChange OnGround { get; init; }

    [DataValue("How fast the speed changes in the air. Longer times mean less control during a jump.")]
    public required SpeedChange InAir { get; init; }
}

/// <summary>How long it takes to change the speed. With 0 it happens at once.</summary>
internal sealed record SpeedChange
{
    [DataValue("From standing to full speed, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsToFullSpeed { get; init; }

    [DataValue("From full speed to standing when the player lets go, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsToStop { get; init; }

    [DataValue("From full speed to standing when the player pushes the other way, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsToTurn { get; init; }
}

/// <summary>How a character jumps and falls. Gravity follows from these values.</summary>
internal sealed record JumpFeel
{
    [DataValue("How high the feet get when the button is held, in tiles.", Minimum = 0.1, Maximum = 50)]
    public required float TilesHigh { get; init; }

    [DataValue("How high the feet get when the button is only tapped, in tiles.", Minimum = 0.1, Maximum = 50)]
    public required float ShortestTilesHigh { get; init; }

    [DataValue("The time from the ground to the top of the highest jump, in seconds.", Minimum = 0.05, Maximum = 10)]
    public required float SecondsToTop { get; init; }

    [DataValue(
        "The time from the top of the highest jump back to the ground, in seconds. Less than 'secondsToTop' makes the character "
            + "heavier on the way down.",
        Minimum = 0.05,
        Maximum = 10)]
    public required float SecondsToFall { get; init; }

    [DataValue("The highest speed of a long fall, in tiles per second.", Minimum = 0.1, Maximum = 200)]
    public required float FastestFallTilesPerSecond { get; init; }

    [DataValue(
        "How far down the stick must point so that a jump drops through a ledge, where 1 is all the way. A key or a button is "
            + "always 1.",
        Minimum = 0.05,
        Maximum = 1)]
    public required float DownToDrop { get; init; }
}

/// <summary>Helps for jumps that the player only just missed.</summary>
internal sealed record JumpHelps
{
    [DataValue("How long after walking off an edge a jump still works, in seconds.", Minimum = 0, Maximum = 1)]
    public required float SecondsToJumpAfterEdge { get; init; }

    [DataValue("How long before landing the jump button can be pressed so that it still counts, in seconds.", Minimum = 0, Maximum = 1)]
    public required float SecondsToJumpBeforeLanding { get; init; }

    [DataValue(
        "How far the character slips to the side to pass a corner that the head only just hits, in tiles.",
        Minimum = 0,
        Maximum = 0.5)]
    public required float CornerNudgeTiles { get; init; }
}
