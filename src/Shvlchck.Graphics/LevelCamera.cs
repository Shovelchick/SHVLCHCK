using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>Follows a character through a flat level that is larger than the picture, and never shows what is beside the level.</summary>
/// <remarks>
/// Call <see cref="Follow"/> in each step, after the character has moved, and <see cref="GetCamera"/> when drawing. The lower left
/// corner of the level is at 0, 0 in the world, and Y points up.<br/>
/// The view waits while the character makes small moves or jumps, looks ahead to the side that the character runs to, and goes to
/// ground at another height softly. For a 3D game that looks from above, use <see cref="FollowCamera"/>.
/// </remarks>
public sealed class LevelCamera
{
    private readonly Camera camera;
    private readonly ScrollingCenter center;

    /// <summary>Creates a camera that already shows the character.</summary>
    /// <param name="settings">How the camera follows.</param>
    /// <param name="view">
    /// A flat camera with the <see cref="Camera.ViewHeight"/> and <see cref="Camera.MinimumViewWidth"/> that the game needs. The
    /// level camera points it at the right place from now on.
    /// </param>
    /// <param name="levelSize">The width and height of the level, such as the columns and rows of its tile map.</param>
    /// <param name="feet">Where the character is at first: the middle of its lower side.</param>
    /// <param name="stepsPerSecond">How many steps make one second, which is <c>stepsPerSecond</c> in <c>game.json</c>.</param>
    /// <exception cref="ArgumentException">Thrown when a value makes no sense. The message says what to do.</exception>
    public LevelCamera(LevelCameraSettings settings, Camera view, Vector2 levelSize, Vector2 feet, int stepsPerSecond)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(view);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stepsPerSecond);
        NumberCheck.ThrowIfNotFinite(feet, nameof(feet));
        ThrowIfWrong(settings);

        if (view.View != CameraView.Flat || view.Rotation != Quaternion.Identity)
        {
            throw new ArgumentException(
                "A level camera needs a flat view that is not turned. Leave out View and Rotation, or use a FollowCamera for 3D.",
                nameof(view));
        }

        if (!(float.IsFinite(levelSize.X) && float.IsFinite(levelSize.Y) && levelSize.X > 0f && levelSize.Y > 0f))
        {
            throw new ArgumentException($"The level is {levelSize} large, but both numbers must be above 0.", nameof(levelSize));
        }

        camera = view;
        center = new ScrollingCenter(settings, levelSize, feet, stepsPerSecond);
    }

    /// <summary>Gets the middle of the view after the last step.</summary>
    public Vector2 Center => center.Center;

    /// <summary>Follows the character for one step. Call it once in each step, after the character has moved.</summary>
    /// <param name="feet">Where the character is: the middle of its lower side.</param>
    /// <param name="screen">The size of the picture, such as <c>input.ScreenSize</c>.</param>
    /// <param name="isOnGround">
    /// Whether the character stands on something. In the air the view keeps its height, so that a jump does not shake it. In a game
    /// that is seen from above, leave it at true.
    /// </param>
    public void Follow(Vector2 feet, ScreenSize screen, bool isOnGround = true)
    {
        NumberCheck.ThrowIfNotFinite(feet, nameof(feet));
        center.Step(feet, isOnGround, camera.GetViewSize(screen));
    }

    /// <summary>Shows the character at once, such as after it started again somewhere else.</summary>
    /// <param name="feet">Where the character is: the middle of its lower side.</param>
    public void JumpTo(Vector2 feet)
    {
        NumberCheck.ThrowIfNotFinite(feet, nameof(feet));
        center.JumpTo(feet);
    }

    /// <summary>Gets the camera for drawing.</summary>
    /// <param name="blend">How far the drawn moment is between the last two steps, from <see cref="Frame.Blend"/>.</param>
    /// <param name="screen">The size of the picture, from <see cref="Frame.ScreenSize"/>.</param>
    /// <returns>The camera. It is the same one each time, so do not keep it for later.</returns>
    public Camera GetCamera(float blend, ScreenSize screen)
    {
        camera.Target = new Vector3(center.GetCenter(blend, camera.GetViewSize(screen)), 0f);
        return camera;
    }

    private static void ThrowIfWrong(LevelCameraSettings settings)
    {
        NumberCheck.ThrowIfNotFinite(settings.HeightAboveFeet, nameof(settings.HeightAboveFeet));
        NumberCheck.ThrowIfBelowZero(settings.SecondsBehind, nameof(settings.SecondsBehind));
        NumberCheck.ThrowIfBelowZero(settings.SecondsBehindInHeight, nameof(settings.SecondsBehindInHeight));
        NumberCheck.ThrowIfBelowZero(settings.EdgeSpace, nameof(settings.EdgeSpace));
        NumberCheck.ThrowIfBelowZero(settings.WaitingArea.Width, nameof(settings.WaitingArea.Width));
        NumberCheck.ThrowIfBelowZero(settings.WaitingArea.Up, nameof(settings.WaitingArea.Up));
        NumberCheck.ThrowIfBelowZero(settings.WaitingArea.Down, nameof(settings.WaitingArea.Down));
        NumberCheck.ThrowIfBelowZero(settings.LookAhead.Distance, nameof(settings.LookAhead.Distance));
        NumberCheck.ThrowIfBelowZero(settings.LookAhead.SecondsBehind, nameof(settings.LookAhead.SecondsBehind));
    }
}
