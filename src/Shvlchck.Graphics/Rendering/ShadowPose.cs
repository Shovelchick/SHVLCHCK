using System.Numerics;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Which part of the world the shadow map shows, as seen from the light.</summary>
/// <remarks>
/// The map covers a ball around the camera's target. A ball looks the same from every side, so turning the camera changes
/// nothing. When the target moves, the map moves by whole pixels only. Each point of the world therefore stays at the same place
/// inside its pixel, and the edges of the shadows stand still.
/// </remarks>
internal readonly struct ShadowPose
{
    /// <summary>How many view heights shadows reach when the game does not choose a distance.</summary>
    private const float ViewHeightsByDefault = 2f;

    /// <summary>When the light is closer to vertical than this, "up" on the map is another direction.</summary>
    private const float SteepestSlope = 0.99f;

    /// <param name="light">The light.</param>
    /// <param name="camera">The camera of the picture.</param>
    /// <param name="mapSize">The width and height of the shadow map in pixels.</param>
    public ShadowPose(in LightPose light, in CameraPose camera, int mapSize)
    {
        Direction = light.Direction;
        float distance = light.ShadowDistance ?? (camera.ViewHeight * ViewHeightsByDefault);
        PixelSize = 2f * distance / mapSize;

        Vector3 almostUp = MathF.Abs(Direction.Y) < SteepestSlope ? Vector3.UnitY : Vector3.UnitZ;
        Vector3 right = Vector3.Normalize(Vector3.Cross(Direction, almostUp));
        Vector3 up = Vector3.Cross(right, Direction);

        WorldToShadow = CreateMatrix(
            right / distance,
            up / distance,
            Direction / distance,
            new Vector3(
                RoundToPixel(Vector3.Dot(camera.Target, right)),
                RoundToPixel(Vector3.Dot(camera.Target, up)),
                RoundToPixel(Vector3.Dot(camera.Target, Direction))) / distance);
    }

    /// <summary>The way that the light travels.</summary>
    public Vector3 Direction { get; }

    /// <summary>How much of the world one pixel of the map covers.</summary>
    public float PixelSize { get; }

    /// <summary>
    /// Places the world on the map, for multiplying with a row vector on the left. The ball is from -1 to 1 wide and high. Its
    /// depth runs from 1 close to the light to 0 far away, as for a camera.
    /// </summary>
    public Matrix4x4 WorldToShadow { get; }

    private static Matrix4x4 CreateMatrix(Vector3 right, Vector3 up, Vector3 forward, Vector3 center)
    {
        return new Matrix4x4(
            right.X, up.X, -forward.X / 2f, 0f,
            right.Y, up.Y, -forward.Y / 2f, 0f,
            right.Z, up.Z, -forward.Z / 2f, 0f,
            -center.X, -center.Y, (center.Z + 1f) / 2f, 1f);
    }

    private float RoundToPixel(float distance)
    {
        return MathF.Round(distance / PixelSize) * PixelSize;
    }
}
