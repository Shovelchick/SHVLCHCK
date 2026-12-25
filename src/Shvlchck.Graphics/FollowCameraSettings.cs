using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>How a <see cref="FollowCamera"/> looks at something and follows it. It can be a data file, or a part of one.</summary>
public sealed record FollowCameraSettings
{
    /// <summary>Gets how steeply the camera looks down, in degrees. 90 looks straight down.</summary>
    [DataValue("How steeply the camera looks down, in degrees. 90 looks straight down.", Minimum = 1, Maximum = 90)]
    public required float DegreesDown { get; init; }

    /// <summary>Gets how far the camera is turned around, in degrees. With 0 it looks at the far end, toward negative Z.</summary>
    [DataValue(
        "How far the camera is turned around, in degrees. With 0 it looks at the far end. With 45 it stands to the right and looks "
            + "diagonally across the world.",
        Minimum = -180,
        Maximum = 180)]
    public required float DegreesAround { get; init; }

    /// <summary>Gets how far away from its target the camera is.</summary>
    [DataValue("How far away the camera is.", Minimum = 0.1, Maximum = 1000)]
    public required float Distance { get; init; }

    /// <summary>Gets the angle between the bottom and the top of the picture, in degrees.</summary>
    [DataValue("The angle between the bottom and the top of the picture, in degrees. More shows more, and makes depth look stronger.", Minimum = 1, Maximum = 170)]
    public required float DegreesOfView { get; init; }

    /// <summary>Gets how slowly the camera follows. In this many seconds it makes up about two thirds of the way.</summary>
    [DataValue(
        "How slowly the camera follows. In this many seconds it makes up about two thirds of the way. 0 stays exactly on the target.",
        Minimum = 0,
        Maximum = 60)]
    public required float SecondsBehind { get; init; }

    /// <summary>Gets the same as <see cref="SecondsBehind"/>, for the way up and down.</summary>
    [DataValue("The same for the way up and down. More keeps the picture calm when the target bounces.", Minimum = 0, Maximum = 60)]
    public required float SecondsBehindInHeight { get; init; }
}
