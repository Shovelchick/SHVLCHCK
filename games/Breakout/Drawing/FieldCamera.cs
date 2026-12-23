using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Shows the whole field, whatever shape the window has.</summary>
internal sealed class FieldCamera
{
    /// <summary>From below the paddle to above the score.</summary>
    private const float SmallestHeight = 18f;

    /// <summary>From wall to wall, with a small margin.</summary>
    private const float SmallestWidth = 28f;

    private readonly Camera camera = new();

    /// <summary>Gives the camera for a picture of this size. The next call changes the same camera.</summary>
    public Camera Fit(ScreenSize screenSize)
    {
        camera.ViewHeight = MathF.Max(SmallestHeight, SmallestWidth / screenSize.AspectRatio);
        return camera;
    }
}
