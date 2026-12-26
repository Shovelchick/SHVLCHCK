using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Walking;

/// <summary>How somebody walks. Distances are in tiles, and times in seconds.</summary>
internal sealed record WalkFeel
{
    [DataValue("The box around the feet that walls stop. The picture is higher, so the head can cover what is behind.")]
    public required BoxSize Box { get; init; }

    [DataValue("The speed, in tiles per second. It is the same in every direction.", Minimum = 0.1, Maximum = 100)]
    public required float TilesPerSecond { get; init; }

    [DataValue(
        "How much of the speed is left while the player holds the key for walking slowly. 1 is all of it. A stick that is pushed only a "
            + "little is slow without it.",
        Minimum = 0.05,
        Maximum = 1)]
    public required float SlowShare { get; init; }

    [DataValue("How long it takes to get from standing to the full speed. With 0 it happens at once.", Minimum = 0, Maximum = 5)]
    public required float SecondsToFullSpeed { get; init; }

    [DataValue("How long it takes to stop from the full speed. With 0 it happens at once.", Minimum = 0, Maximum = 5)]
    public required float SecondsToStop { get; init; }

    [DataValue(
        "How long it takes to get rid of the full speed when the player steers to the other side. With 0 it happens at once.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsToTurn { get; init; }

    [DataValue("The help for getting around a corner that is only just in the way.")]
    public required CornerHelp CornerHelp { get; init; }

    [DataValue(
        "How much farther than to the side that is seen now the player must steer to another one before it is seen. 1 is no farther. More "
            + "keeps the picture from flickering when a stick points diagonally.",
        Minimum = 1,
        Maximum = 10)]
    public required float LeanToTurn { get; init; }
}

/// <summary>The size of the box around the feet.</summary>
internal sealed record BoxSize
{
    [DataValue("How wide it is, in tiles.", Minimum = 0.1, Maximum = 20)]
    public required float TilesWide { get; init; }

    [DataValue("How far it goes from the lower to the upper side on the picture, in tiles.", Minimum = 0.1, Maximum = 20)]
    public required float TilesHigh { get; init; }
}

/// <summary>How somebody who walks straight against the end of a wall gets around it.</summary>
internal sealed record CornerHelp
{
    [DataValue("How far somebody goes aside for it by themselves, in tiles. 0 turns the help off.", Minimum = 0, Maximum = 2)]
    public required float TilesAside { get; init; }

    [DataValue(
        "How far a stick may lean to the side while the player still walks straight, as a part of the way ahead. 0 is not at all, and 1 "
            + "is a diagonal.",
        Minimum = 0,
        Maximum = 1)]
    public required float MostLean { get; init; }
}
