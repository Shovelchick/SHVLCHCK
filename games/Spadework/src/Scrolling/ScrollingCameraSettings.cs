using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Scrolling;

/// <summary>Every value that changes how the view follows a character through a level that is larger than the picture.</summary>
/// <remarks>All distances are in tiles, so that they can be compared with a map.</remarks>
internal sealed record ScrollingCameraSettings
{
    [DataValue("The area around the character in which it can move while the view waits.")]
    public required WaitingArea WaitingArea { get; init; }

    [DataValue("How far the view goes ahead of a character that moves to one side.")]
    public required LookAhead LookAhead { get; init; }

    [DataValue("How far the middle of the picture is above the character's feet, in tiles.", Minimum = -20, Maximum = 20)]
    public required float HeightAboveFeet { get; init; }

    [DataValue(
        "How far the view stays behind a character that runs, in seconds. More is softer. With 0 it is never behind.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsBehind { get; init; }

    [DataValue(
        "The same for going up and down, such as after a jump onto a higher place.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsBehindInHeight { get; init; }

    [DataValue(
        "The least distance between the character's feet and the edges of the picture, in tiles. In a long fall the view keeps up "
            + "because of it. Only the edges of the level can bring the character nearer.",
        Minimum = 0,
        Maximum = 20)]
    public required float EdgeSpace { get; init; }
}

/// <summary>The area in which a character can move while the view waits.</summary>
internal sealed record WaitingArea
{
    [DataValue("The width in tiles. A small step back and forth inside it does not move the view.", Minimum = 0, Maximum = 20)]
    public required float TilesWide { get; init; }

    [DataValue(
        "How far the feet can go up in the air before the view follows, in tiles. A little more than the highest jump keeps the view "
            + "calm. On higher ground it follows anyway.",
        Minimum = 0,
        Maximum = 20)]
    public required float TilesUp { get; init; }

    [DataValue("How far the feet can fall below the last ground before the view follows, in tiles.", Minimum = 0, Maximum = 20)]
    public required float TilesDown { get; init; }
}

/// <summary>How far the view goes ahead of a character.</summary>
internal sealed record LookAhead
{
    [DataValue("The distance in tiles, to the side that the character moves to.", Minimum = 0, Maximum = 20)]
    public required float Tiles { get; init; }

    [DataValue(
        "How slowly the view goes ahead, in seconds. After about three times as long it is there.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsBehind { get; init; }
}
