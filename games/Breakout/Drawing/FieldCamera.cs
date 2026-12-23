using Shvlchck.Core;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Shows the whole field, whatever shape the window has.</summary>
internal sealed class FieldCamera(Field playingField)
{
    private readonly Camera camera = new();

    /// <summary>Gives the camera for a picture of this size. The next call changes the same camera.</summary>
    public Camera Fit(ScreenSize screenSize)
    {
        camera.ViewHeight = MathF.Max(playingField.ViewHeight, playingField.ViewWidth / screenSize.AspectRatio);
        return camera;
    }
}
