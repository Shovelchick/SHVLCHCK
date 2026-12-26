using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics;

/// <summary>Decides which part of the world a frame shows. Use it with <see cref="Frame.UseCamera"/>.</summary>
/// <remarks>
/// The camera looks at <see cref="Target"/>, along the negative Z direction unless it is turned. Switching the view keeps
/// everything at the target the same size.
/// </remarks>
public sealed class Camera
{
    /// <summary>Gets or sets whether far things look smaller. A new camera is flat.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the value is not one of the views.
    /// </exception>
    public CameraView View
    {
        get;
        set
        {
            if (value is not (CameraView.Flat or CameraView.Perspective))
            {
                throw new ArgumentOutOfRangeException(nameof(View), value, "The view must be Flat or Perspective.");
            }

            field = value;
        }
    }

    /// <summary>Gets or sets the point in the middle of the picture.</summary>
    /// <exception cref="ArgumentException">
    /// Thrown when a part of the position is not an ordinary number.
    /// </exception>
    public Vector3 Target
    {
        get;
        set
        {
            NumberCheck.ThrowIfNotFinite(value, nameof(Target));
            field = value;
        }
    }

    /// <summary>Gets or sets how much of the world fits between the bottom and the top of the picture at the target.</summary>
    /// <remarks>
    /// The width follows from the shape of the window. Set <see cref="MinimumViewWidth"/> too when a certain width must always
    /// be visible. A flat view shows things up to 100 times this far in front of the target and behind it. A perspective view has
    /// no limit in the distance.<br/>
    /// In a game that is drawn as pixel art, a flat view shows as much as fits with a whole enlargement. That is at least nine
    /// tenths of this height, and often more. <see cref="GetViewSize"/> gives the real size.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the height is not an ordinary number above 0.
    /// </exception>
    public float ViewHeight
    {
        get;
        set
        {
            NumberCheck.ThrowIfNotAboveZero(value, nameof(ViewHeight));
            field = value;
        }
    } = 10f;

    /// <summary>Gets or sets the width of the world at the target that is always visible, or null for no such width.</summary>
    /// <remarks>
    /// In a window that is too narrow for it, the camera shows more height than <see cref="ViewHeight"/>. Set both to the size
    /// of a field, and the whole field is visible in a window of any shape.
    /// With pixel art, leave a margin around the field, because up to a tenth of the width can be cut off.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the width is not an ordinary number above 0.
    /// </exception>
    public float? MinimumViewWidth
    {
        get;
        set
        {
            if (value is float width)
            {
                NumberCheck.ThrowIfNotAboveZero(width, nameof(MinimumViewWidth));
            }

            field = value;
        }
    }

    /// <summary>Gets or sets how the camera is turned around its target.</summary>
    /// <exception cref="ArgumentException">
    /// Thrown when the value is not a rotation, such as when all its parts are 0.
    /// </exception>
    public Quaternion Rotation
    {
        get;
        set
        {
            NumberCheck.ThrowIfNotRotation(value, nameof(Rotation));
            field = Quaternion.Normalize(value);
        }
    } = Quaternion.Identity;

    /// <summary>Gets or sets the angle between the bottom and the top of a perspective view, in radians.</summary>
    /// <remarks>A larger angle makes depth look stronger. The camera moves closer to the target to make up for it.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the angle is not above 0 and below pi.
    /// </exception>
    public float FieldOfView
    {
        get;
        set
        {
            if (!(value > 0f && value < MathF.PI))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(FieldOfView), value, "The angle must be above 0 and below pi. It is in radians, not degrees.");
            }

            field = value;
        }
    } = MathF.PI / 4f;

    /// <summary>Finds where a point of the world is on the screen.</summary>
    /// <param name="position">The point in the world.</param>
    /// <param name="screen">The size of the picture, such as <see cref="Frame.ScreenSize"/>.</param>
    /// <returns>
    /// The distance in pixels from the top left corner of the picture, or null when the point is behind the camera. The
    /// result can be outside the picture.
    /// </returns>
    public Vector2? WorldToScreen(Vector3 position, ScreenSize screen)
    {
        ThrowIfEmpty(screen);
        Vector4 clip = Vector4.Transform(position, new CameraPose(this, screen).GetWorldToClip(screen.AspectRatio));

        if (clip.W <= 0f)
        {
            return null;
        }

        return new Vector2(
            ((clip.X / clip.W) + 1f) / 2f * screen.Width,
            (1f - (clip.Y / clip.W)) / 2f * screen.Height);
    }

    /// <summary>Finds which point of the world is at a place on the screen, such as under the mouse.</summary>
    /// <remarks>Many points are behind each other on the screen, so the result is the one with the given Z.</remarks>
    /// <param name="position">The distance in pixels from the top left corner of the picture.</param>
    /// <param name="screen">The size of the picture, such as <see cref="Frame.ScreenSize"/>.</param>
    /// <param name="z">The Z of the point to find. A sprite has the same Z everywhere.</param>
    /// <returns>The point, or null when nothing with that Z is at that place on the screen.</returns>
    public Vector3? ScreenToWorld(Vector2 position, ScreenSize screen, float z = 0f)
    {
        ThrowIfEmpty(screen);

        // From -1 to 1, with Y pointing up.
        Vector2 fromCenter = new(
            (position.X / screen.Width * 2f) - 1f,
            1f - (position.Y / screen.Height * 2f));

        return new CameraPose(this, screen).FindPointAtZ(fromCenter, screen.AspectRatio, z);
    }

    /// <summary>Finds how much of the world fits on the picture at the target, for example to draw only what is visible.</summary>
    /// <remarks>
    /// It depends on the shape of the window. For pixel art it also depends on the size, because only whole enlargements are
    /// possible.
    /// </remarks>
    /// <param name="screen">The size of the picture, such as <see cref="Frame.ScreenSize"/>.</param>
    /// <returns>The width and height in units of the world, measured along the picture when the camera is turned.</returns>
    public Vector2 GetViewSize(ScreenSize screen)
    {
        ThrowIfEmpty(screen);
        float height = new CameraPose(this, screen).ViewHeight;
        return new Vector2(height * screen.AspectRatio, height);
    }

    private static void ThrowIfEmpty(ScreenSize screen)
    {
        if (screen.Width < 1 || screen.Height < 1)
        {
            throw new ArgumentException(
                $"The screen is {screen.Width} by {screen.Height} pixels, but both numbers must be at least 1.",
                nameof(screen));
        }
    }
}
