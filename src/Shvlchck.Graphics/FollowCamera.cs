using System.Numerics;

namespace Shvlchck.Graphics;

/// <summary>Looks at something from above and follows it smoothly.</summary>
/// <remarks>
/// Call <see cref="Follow"/> in each step, and <see cref="GetCamera"/> when drawing. <see cref="UpOnScreen"/> and
/// <see cref="RightOnScreen"/> turn what the player presses into a direction on the ground, so that up is always up on the screen.
/// </remarks>
public sealed class FollowCamera
{
    private readonly FollowCameraSettings settings;
    private readonly Camera camera;
    private Vector3 previousTarget;

    /// <summary>Creates a camera that already looks at its target.</summary>
    /// <param name="settings">How the camera looks and follows.</param>
    /// <param name="target">What it looks at in the beginning.</param>
    public FollowCamera(FollowCameraSettings settings, Vector3 target)
    {
        ArgumentNullException.ThrowIfNull(settings);
        NumberCheck.ThrowIfBelowZero(settings.SecondsBehind, nameof(settings.SecondsBehind));
        NumberCheck.ThrowIfBelowZero(settings.SecondsBehindInHeight, nameof(settings.SecondsBehindInHeight));
        this.settings = settings;
        float fieldOfView = float.DegreesToRadians(settings.DegreesOfView);
        camera = new Camera
        {
            View = CameraView.Perspective,
            FieldOfView = fieldOfView,
            ViewHeight = 2f * settings.Distance * MathF.Tan(fieldOfView / 2f),
            Rotation = Quaternion.CreateFromYawPitchRoll(
                float.DegreesToRadians(settings.DegreesAround), float.DegreesToRadians(-settings.DegreesDown), 0f),
        };

        // Calculated with more digits than are kept, so that the last digit is the same on every computer.
        (double sine, double cosine) = Math.SinCos(double.DegreesToRadians(settings.DegreesAround));
        RightOnScreen = new Vector3((float)cosine, 0f, (float)-sine);
        UpOnScreen = new Vector3((float)-sine, 0f, (float)-cosine);
        JumpTo(target);
    }

    /// <summary>Gets the direction on the ground that goes straight up on the screen. Its length is 1.</summary>
    public Vector3 UpOnScreen { get; }

    /// <summary>Gets the direction on the ground that goes straight to the right on the screen. Its length is 1.</summary>
    public Vector3 RightOnScreen { get; }

    /// <summary>Gets the point in the middle of the picture.</summary>
    public Vector3 Target { get; private set; }

    /// <summary>Moves the camera a part of the way to where something is now. Call it once in each step.</summary>
    /// <param name="place">Where it is.</param>
    /// <param name="seconds">How much time has passed.</param>
    public void Follow(Vector3 place, float seconds)
    {
        NumberCheck.ThrowIfNotFinite(place, nameof(place));
        NumberCheck.ThrowIfNotAboveZero(seconds, nameof(seconds));
        previousTarget = Target;
        Vector3 way = place - Target;
        float level = GetShare(settings.SecondsBehind, seconds);
        float upright = GetShare(settings.SecondsBehindInHeight, seconds);
        Target += way * new Vector3(level, upright, level);
    }

    /// <summary>Looks at a place right away, without moving there.</summary>
    /// <param name="place">What to look at.</param>
    public void JumpTo(Vector3 place)
    {
        NumberCheck.ThrowIfNotFinite(place, nameof(place));
        Target = place;
        previousTarget = place;
    }

    /// <summary>Gets the camera for drawing.</summary>
    /// <param name="blend">How far the drawn moment is between the last two steps, from <see cref="Frame.Blend"/>.</param>
    public Camera GetCamera(float blend)
    {
        camera.Target = Vector3.Lerp(previousTarget, Target, blend);
        return camera;
    }

    private static float GetShare(float secondsBehind, float seconds)
    {
        return seconds / (secondsBehind + seconds);
    }
}
