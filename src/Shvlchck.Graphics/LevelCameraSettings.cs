using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>How a <see cref="LevelCamera"/> follows a character. It can be a data file, or a part of one.</summary>
/// <remarks>All distances are in units of the world. In a level that is a tile map, one unit is one tile.</remarks>
public sealed record LevelCameraSettings
{
    /// <summary>Gets the area around the character in which it can move while the view waits.</summary>
    [DataValue("The area around the character in which it can move while the view waits.")]
    public required CameraWaitingArea WaitingArea { get; init; }

    /// <summary>Gets how far the view goes ahead of a character that moves to one side.</summary>
    [DataValue("How far the view goes ahead of a character that moves to one side.")]
    public required CameraLookAhead LookAhead { get; init; }

    /// <summary>Gets how far the middle of the picture is above the character's feet.</summary>
    [DataValue("How far the middle of the picture is above the character's feet.", Minimum = -20, Maximum = 20)]
    public required float HeightAboveFeet { get; init; }

    /// <summary>Gets how far the view stays behind a character that runs, in seconds.</summary>
    [DataValue(
        "How far the view stays behind a character that runs, in seconds. More is softer. With 0 it is never behind.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsBehind { get; init; }

    /// <summary>Gets the same as <see cref="SecondsBehind"/>, for going up and down.</summary>
    [DataValue(
        "The same for going up and down, such as after a jump onto a higher place.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsBehindInHeight { get; init; }

    /// <summary>Gets the least distance between the character's feet and the edges of the picture.</summary>
    [DataValue(
        "The least distance between the character's feet and the edges of the picture. In a long fall the view keeps up because of "
            + "it. Only the edges of the level can bring the character nearer.",
        Minimum = 0,
        Maximum = 20)]
    public required float EdgeSpace { get; init; }
}

/// <summary>The area in which a character can move while the view of a <see cref="LevelCamera"/> waits.</summary>
public sealed record CameraWaitingArea
{
    /// <summary>Gets how wide it is.</summary>
    [DataValue("How wide it is. A small step back and forth inside it does not move the view.", Minimum = 0, Maximum = 20)]
    public required float Width { get; init; }

    /// <summary>Gets how far the feet can go up in the air before the view follows.</summary>
    [DataValue(
        "How far the feet can go up in the air before the view follows. A little more than the highest jump keeps the view calm. On "
            + "higher ground it follows anyway.",
        Minimum = 0,
        Maximum = 20)]
    public required float Up { get; init; }

    /// <summary>Gets how far the feet can fall below the last ground before the view follows.</summary>
    [DataValue("How far the feet can fall below the last ground before the view follows.", Minimum = 0, Maximum = 20)]
    public required float Down { get; init; }
}

/// <summary>How far the view of a <see cref="LevelCamera"/> goes ahead of a character.</summary>
public sealed record CameraLookAhead
{
    /// <summary>Gets how far it goes to the side that the character moves to.</summary>
    [DataValue("How far it goes to the side that the character moves to. 0 keeps the character in the middle.", Minimum = 0, Maximum = 20)]
    public required float Distance { get; init; }

    /// <summary>Gets how slowly the view goes ahead, in seconds.</summary>
    [DataValue(
        "How slowly the view goes ahead, in seconds. After about three times as long it is there.",
        Minimum = 0,
        Maximum = 5)]
    public required float SecondsBehind { get; init; }
}
