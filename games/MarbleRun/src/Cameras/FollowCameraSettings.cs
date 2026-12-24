using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Cameras;

/// <summary>How a <see cref="FollowCamera"/> looks at something and follows it. It can be a data file, or a part of one.</summary>
internal sealed record FollowCameraSettings
{
    [DataValue("How steeply the camera looks down, in degrees. 90 looks straight down.", Minimum = 1, Maximum = 90)]
    public required float DegreesDown { get; init; }

    [DataValue(
        "How far the camera is turned around, in degrees. With 0 it looks at the far end. With 45 it stands to the right and looks "
            + "diagonally across the tiles.",
        Minimum = -180,
        Maximum = 180)]
    public required float DegreesAround { get; init; }

    [DataValue("How far away the camera is.", Minimum = 0.1, Maximum = 1000)]
    public required float Distance { get; init; }

    [DataValue("The angle between the bottom and the top of the picture, in degrees. More shows more, and makes depth look stronger.", Minimum = 1, Maximum = 170)]
    public required float DegreesOfView { get; init; }

    [DataValue(
        "How slowly the camera follows. In this many seconds it makes up about two thirds of the way. 0 stays exactly on the target.",
        Minimum = 0,
        Maximum = 60)]
    public required float SecondsBehind { get; init; }

    [DataValue("The same for the way up and down. More keeps the picture calm when the target bounces.", Minimum = 0, Maximum = 60)]
    public required float SecondsBehindInHeight { get; init; }
}
