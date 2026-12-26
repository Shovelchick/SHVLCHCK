using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Rendering;

/// <summary>What a camera sees at one moment, with the math that drawing and picking share.</summary>
/// <remarks>
/// Depth runs backward, from 1 close to the camera to 0 far away. Floating-point numbers are most exact near 0, so this
/// spreads the exactness evenly over the distance.
/// </remarks>
internal readonly struct CameraPose
{
    /// <summary>The nearest visible distance, as a part of the distance to the target.</summary>
    private const float NearestPart = 0.01f;

    /// <summary>How many view heights a flat view reaches in front of the target and behind it.</summary>
    private const float FlatReach = 100f;

    /// <summary>Below this, a view is so close to edge-on that sprites have no useful distance.</summary>
    private const float SmallestSlope = 0.0001f;

    private readonly bool isFlat;
    private readonly Quaternion rotation;

    /// <summary>Where a perspective camera is. For a flat view, distances are measured from the target.</summary>
    private readonly Vector3 origin;

    /// <summary>The distance to the target of a perspective camera.</summary>
    private readonly float targetDistance;

    /// <param name="camera">The camera.</param>
    /// <param name="aspectRatio">How many times wider than high the picture is. It decides how much height is visible.</param>
    public CameraPose(Camera camera, float aspectRatio)
    {
        isFlat = camera.View == CameraView.Flat;
        ViewHeight = FindViewHeight(camera, aspectRatio);
        Target = camera.Target;
        rotation = camera.Rotation;
        Forward = Vector3.Transform(-Vector3.UnitZ, rotation);
        targetDistance = ViewHeight / 2f / MathF.Tan(camera.FieldOfView / 2f);
        origin = isFlat ? camera.Target : camera.Target - (Forward * targetDistance);
    }

    /// <param name="camera">The camera.</param>
    /// <param name="screen">The size of the picture. It also says whether a flat view is drawn as pixel art.</param>
    public CameraPose(Camera camera, ScreenSize screen)
        : this(camera, screen.AspectRatio)
    {
        Grid = PixelArtGrid.TryCreate(camera, screen, ViewHeight);

        if (Grid is PixelArtGrid grid)
        {
            ViewHeight = grid.ViewHeight;
            Target = grid.Target;
            origin = grid.Target;
        }
    }

    /// <summary>What puts the view and its sprites on whole pixels, or null when the view is not drawn as pixel art.</summary>
    public PixelArtGrid? Grid { get; }

    /// <summary>The point in the middle of the picture.</summary>
    public Vector3 Target { get; }

    /// <summary>How much of the world fits between the bottom and the top of the picture at the target.</summary>
    public float ViewHeight { get; }

    /// <summary>The way that the camera looks, with a length of 1.</summary>
    public Vector3 Forward { get; }

    /// <summary>The direction in the world that points right on the picture.</summary>
    public Vector3 Right => Vector3.Transform(Vector3.UnitX, rotation);

    /// <summary>The direction in the world that points up on the picture.</summary>
    public Vector3 Up => Vector3.Transform(Vector3.UnitY, rotation);

    /// <summary>Gives the matrix that places the world on the picture, for multiplying with a row vector on the left.</summary>
    /// <param name="aspectRatio">
    /// The shape of the picture. While the player resizes the window, it can differ a little from the one that the pose was made
    /// for.
    /// </param>
    public Matrix4x4 GetWorldToClip(float aspectRatio)
    {
        Matrix4x4 worldToCamera =
            Matrix4x4.CreateTranslation(-origin) * Matrix4x4.CreateFromQuaternion(Quaternion.Conjugate(rotation));

        return worldToCamera * (isFlat ? GetFlatProjection(aspectRatio) : GetPerspectiveProjection(aspectRatio));
    }

    /// <summary>Gives how far away a point is, measured straight along the view.</summary>
    public float GetDistance(Vector3 position)
    {
        return MakeSortable(Vector3.Dot(position - origin, Forward));
    }

    /// <summary>Gives how far along the middle of the view a sprite's plane is.</summary>
    /// <remarks>
    /// Sprites that face the same way are parallel, so this order is right for whole sprites even when the camera is tilted.
    /// Sprites that face the front and have the same Z get exactly the same distance.
    /// </remarks>
    public float GetSpriteDistance(Vector3 center, SpriteFacing facing)
    {
        return facing switch
        {
            SpriteFacing.Camera => GetDistance(center),
            SpriteFacing.Upright => GetUprightDistance(center),
            _ => GetFrontDistance(center),
        };
    }

    /// <summary>Follows the view from a place on the picture to the point with the given Z.</summary>
    /// <param name="fromCenter">The place on the picture, from -1 to 1 with Y pointing up.</param>
    /// <param name="aspectRatio">How many times wider than high the picture is.</param>
    /// <param name="z">The Z of the point to find.</param>
    /// <returns>The point, or null when the view never gets there.</returns>
    public Vector3? FindPointAtZ(Vector2 fromCenter, float aspectRatio, float z)
    {
        Vector3 offset = Vector3.Transform(
            new Vector3(fromCenter.X * aspectRatio, fromCenter.Y, 0f) * ViewHeight / 2f, rotation);

        Vector3 start = isFlat ? origin + offset : origin;
        Vector3 direction = isFlat ? Forward : (Forward * targetDistance) + offset;

        if (MathF.Abs(direction.Z) < SmallestSlope * direction.Length())
        {
            return null;
        }

        float steps = (z - start.Z) / direction.Z;

        if (!isFlat && steps <= 0f)
        {
            return null;
        }

        return (start + (direction * steps)) with { Z = z };
    }

    /// <summary>A narrow picture needs more height, so that the smallest width still fits.</summary>
    private static float FindViewHeight(Camera camera, float aspectRatio)
    {
        return camera.MinimumViewWidth is float width
            ? MathF.Max(camera.ViewHeight, width / aspectRatio)
            : camera.ViewHeight;
    }

    /// <summary>A sprite that faces the front fills a plane with one Z.</summary>
    private float GetFrontDistance(Vector3 center)
    {
        if (MathF.Abs(Forward.Z) < SmallestSlope)
        {
            return GetDistance(center);
        }

        return MakeSortable((center.Z - origin.Z) / Forward.Z);
    }

    /// <summary>An upright sprite fills a vertical plane, which is straight across the horizontal part of the view.</summary>
    private float GetUprightDistance(Vector3 center)
    {
        Vector2 horizontalForward = new(Forward.X, Forward.Z);
        float slope = horizontalForward.LengthSquared();

        if (slope < SmallestSlope)
        {
            return GetDistance(center);
        }

        Vector3 offset = center - origin;
        return MakeSortable(Vector2.Dot(new Vector2(offset.X, offset.Z), horizontalForward) / slope);
    }

    /// <summary>A flat view shows both sides of its target. A perspective view has two sides that never overlap.</summary>
    private float MakeSortable(float distance)
    {
        // Adding 0 turns -0 into 0, because the two would sort differently.
        return (isFlat ? distance : MathF.Abs(distance)) + 0f;
    }

    private Matrix4x4 GetFlatProjection(float aspectRatio)
    {
        float reach = FlatReach * ViewHeight;

        return new Matrix4x4(
            2f / (ViewHeight * aspectRatio), 0f, 0f, 0f,
            0f, 2f / ViewHeight, 0f, 0f,
            0f, 0f, 0.5f / reach, 0f,
            0f, 0f, 0.5f, 1f);
    }

    private Matrix4x4 GetPerspectiveProjection(float aspectRatio)
    {
        float scale = targetDistance / (ViewHeight / 2f);

        // The depth is nearest / distance, so it reaches 0 only infinitely far away.
        return new Matrix4x4(
            scale / aspectRatio, 0f, 0f, 0f,
            0f, scale, 0f, 0f,
            0f, 0f, 0f, -1f,
            0f, 0f, targetDistance * NearestPart, 0f);
    }
}
