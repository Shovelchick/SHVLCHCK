using System.Numerics;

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
    private readonly float viewHeight;
    private readonly Quaternion rotation;
    private readonly Vector3 forward;

    /// <summary>Where a perspective camera is. For a flat view, distances are measured from the target.</summary>
    private readonly Vector3 origin;

    /// <summary>The distance to the target of a perspective camera.</summary>
    private readonly float targetDistance;

    /// <param name="camera">The camera.</param>
    /// <param name="aspectRatio">How many times wider than high the picture is. It decides how much height is visible.</param>
    public CameraPose(Camera camera, float aspectRatio)
    {
        isFlat = camera.View == CameraView.Flat;
        viewHeight = FindViewHeight(camera, aspectRatio);
        rotation = camera.Rotation;
        forward = Vector3.Transform(-Vector3.UnitZ, rotation);
        targetDistance = viewHeight / 2f / MathF.Tan(camera.FieldOfView / 2f);
        origin = isFlat ? camera.Target : camera.Target - (forward * targetDistance);
    }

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
        return MakeSortable(Vector3.Dot(position - origin, forward));
    }

    /// <summary>Gives how far along the middle of the view a sprite's plane is.</summary>
    /// <remarks>
    /// Sprites are parallel, so this order is right for whole sprites even when the camera is tilted. Sprites with the
    /// same Z get exactly the same distance.
    /// </remarks>
    public float GetSpriteDistance(Vector3 center)
    {
        if (MathF.Abs(forward.Z) < SmallestSlope)
        {
            return GetDistance(center);
        }

        return MakeSortable((center.Z - origin.Z) / forward.Z);
    }

    /// <summary>Follows the view from a place on the picture to the point with the given Z.</summary>
    /// <param name="fromCenter">The place on the picture, from -1 to 1 with Y pointing up.</param>
    /// <param name="aspectRatio">How many times wider than high the picture is.</param>
    /// <param name="z">The Z of the point to find.</param>
    /// <returns>The point, or null when the view never gets there.</returns>
    public Vector3? FindPointAtZ(Vector2 fromCenter, float aspectRatio, float z)
    {
        Vector3 offset = Vector3.Transform(
            new Vector3(fromCenter.X * aspectRatio, fromCenter.Y, 0f) * viewHeight / 2f, rotation);

        Vector3 start = isFlat ? origin + offset : origin;
        Vector3 direction = isFlat ? forward : (forward * targetDistance) + offset;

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

    /// <summary>A flat view shows both sides of its target. A perspective view has two sides that never overlap.</summary>
    private float MakeSortable(float distance)
    {
        // Adding 0 turns -0 into 0, because the two would sort differently.
        return (isFlat ? distance : MathF.Abs(distance)) + 0f;
    }

    private Matrix4x4 GetFlatProjection(float aspectRatio)
    {
        float reach = FlatReach * viewHeight;

        return new Matrix4x4(
            2f / (viewHeight * aspectRatio), 0f, 0f, 0f,
            0f, 2f / viewHeight, 0f, 0f,
            0f, 0f, 0.5f / reach, 0f,
            0f, 0f, 0.5f, 1f);
    }

    private Matrix4x4 GetPerspectiveProjection(float aspectRatio)
    {
        float scale = targetDistance / (viewHeight / 2f);

        // The depth is nearest / distance, so it reaches 0 only infinitely far away.
        return new Matrix4x4(
            scale / aspectRatio, 0f, 0f, 0f,
            0f, scale, 0f, 0f,
            0f, 0f, 0f, -1f,
            0f, 0f, targetDistance * NearestPart, 0f);
    }
}
