using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>A rectangle of flat tiles that notices the marble: a checkpoint or the finish.</summary>
internal sealed record ZoneEntry
{
    [DataValue("Its far left tile. All its tiles must be flat ground of the same height.")]
    public required GridPlace On { get; init; }

    [DataValue("How many tiles wide it is, from left to right. 1 if it is left out.", Minimum = 1, Maximum = 100)]
    public int? Columns { get; init; }

    [DataValue("How many tiles deep it is, from the far side to the near side. 1 if it is left out.", Minimum = 1, Maximum = 100)]
    public int? Rows { get; init; }
}

/// <summary>A round post that pushes every marble away that hits it.</summary>
internal sealed record BumperEntry
{
    [DataValue("The tile on which it stands, in the middle. It must be flat, and nothing else can stand there.")]
    public required GridPlace On { get; init; }

    [DataValue("The distance from its middle to its side. It must fit on its tile, also beside a wall.", Minimum = 0.1, Maximum = 10)]
    public required float Radius { get; init; }

    [DataValue(
        "How high it is. One that is lower than the middle of a marble throws the marble up over it.", Minimum = 0.1, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue(
        "The speed, in units per second, with which it pushes a marble away, however slowly the marble came. Compare it with "
            + "'fastestPushedSpeed' in feel.json.",
        Minimum = 0,
        Maximum = 1000)]
    public required float Kick { get; init; }
}

/// <summary>A flat piece of ground that moves from point to point.</summary>
internal sealed record PlatformEntry
{
    [DataValue("How many tiles wide it is, from left to right.", Minimum = 1, Maximum = 100)]
    public required int Columns { get; init; }

    [DataValue("How many tiles deep it is, from the far side to the near side.", Minimum = 1, Maximum = 100)]
    public required int Rows { get; init; }

    [DataValue("How thick it is.", Minimum = 0.01, Maximum = 100)]
    public required float Thickness { get; init; }

    [DataValue(
        "The points that it moves to, one after the other. After the last one it goes back to the first one. At least two of them "
            + "must be different.")]
    public required IReadOnlyList<PathPoint> Path { get; init; }
}

/// <summary>A place where a platform stops for a moment.</summary>
internal sealed record PathPoint
{
    [DataValue("The column of tiles where the left side of the platform is, counted from 0.", Minimum = 0, Maximum = 1000)]
    public required int Column { get; init; }

    [DataValue("The row of tiles where the far side of the platform is, counted from 0.", Minimum = 0, Maximum = 1000)]
    public required int Row { get; init; }

    [DataValue(
        "How high its top is, counted like the numbers in 'ground'. With the same number, a marble rolls onto it without a step.",
        Minimum = -99,
        Maximum = 99)]
    public required int Height { get; init; }

    [DataValue("How long it waits here.", Minimum = 0, Maximum = 1000)]
    public required float WaitSeconds { get; init; }

    [DataValue(
        "How long it then takes to the next point. It starts and stops gently, but a marble on it still slides when it has to "
            + "hurry. Take at least about 1 second for 2 tiles, and 2 seconds for 6 tiles.",
        Minimum = 0.1,
        Maximum = 1000)]
    public required float SecondsToNext { get; init; }
}

/// <summary>A marble that nobody steers. The player's marble can push it around.</summary>
internal sealed record LooseMarbleEntry
{
    [DataValue(
        "The tile on which it lies, in the middle. It must be flat, and nothing else can stand there. The marble returns here "
            + "when it falls off the course.")]
    public required GridPlace On { get; init; }

    [DataValue(
        "Its radius. One that is twice as large as the player's marble is eight times as heavy.", Minimum = 0.1, Maximum = 10)]
    public required float Radius { get; init; }
}

/// <summary>A picture that stands on the course.</summary>
internal sealed record SceneryEntry
{
    [DataValue("The tile on which it stands, in the middle. It must be flat, and nothing else can stand there.")]
    public required GridPlace On { get; init; }

    [DataValue("What it is: one of the names in 'scenery' of look.json.")]
    public required string Kind { get; init; }
}
