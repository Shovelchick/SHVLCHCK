using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Physics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>A ball on a floor with a slope at its right end and a moving platform at its left end.</summary>
internal sealed class BallWorld
{
    private const float PushStrength = 12f;
    private const float SecondsPerWay = 3f;
    private const float LowestPlace = -5f;

    private static readonly Vector3 Start = new(0f, 2f, 0f);
    private static readonly SurfaceMaterial Wood = new() { Friction = 0.7f, RollingResistance = 0.02f, Bounciness = 0.3f };

    // The middle of the platform. Its top is as high as the floor, and there is no gap between the two at the near end.
    private static readonly Vector3 PlatformNearEnd = new(-12f, -0.25f, 0f);
    private static readonly Vector3 PlatformFarEnd = new(-18f, -0.25f, 0f);

    private readonly PhysicsWorld world = new() { Gravity = new Vector3(0f, -20f, 0f) };
    private readonly Area goal = new(new Vector3(9f, 2f, -5f), new Vector3(10f, 5f, 5f));
    private float platformTime;

    public BallWorld()
    {
        world.Add(CreateSurface(GroundShape));
        world.Add(Platform);
        world.Add(Ball);
        world.Add(goal);
        Ball.PlaceAt(Start);
    }

    // Two triangles for the floor and two for the slope. They share the corners 1 and 2, so they are connected.
    public static MeshData GroundShape { get; } = new(
        [
            CreateCorner(-10f, 0f, 5f), CreateCorner(4f, 0f, 5f), CreateCorner(4f, 0f, -5f), CreateCorner(-10f, 0f, -5f),
            CreateCorner(10f, 2f, 5f), CreateCorner(10f, 2f, -5f),
        ],
        [0, 1, 2, 0, 2, 3, 1, 4, 5, 1, 5, 2]);

    public static MeshData PlatformShape { get; } = MeshData.CreateBox(new Vector3(4f, 0.5f, 4f));

    public Ball Ball { get; } = new(radius: 0.5f, highestSpeed: 30f);

    public MovingSurface Platform { get; } = new(CreateSurface(PlatformShape), PlatformNearEnd);

    public int GoalCount { get; private set; }

    /// <param name="direction">Where the player pushes on the ground. Its length is from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(Vector3 direction, float seconds)
    {
        Ball.Push = direction * PushStrength;
        Platform.NextPosition = GetPlatformPlace(platformTime + seconds);

        world.Step(seconds);

        // The platform waits while it would crush the ball. Its timetable has to wait too.
        platformTime += seconds * Platform.MovedShare;

        foreach (AreaEvent areaEvent in world.AreaEvents)
        {
            if (areaEvent.Area == goal && areaEvent.IsEntry)
            {
                GoalCount++;
            }
        }

        if (Ball.Position.Y < LowestPlace)
        {
            Ball.PlaceAt(Start);
        }
    }

    // The same shape is drawn and touched, so the two always fit together.
    private static Surface CreateSurface(MeshData shape)
    {
        SurfaceBuilder builder = new();

        for (int index = 0; index < shape.Indices.Length; index += 3)
        {
            builder.AddTriangle(
                shape.Vertices[shape.Indices[index]].Position,
                shape.Vertices[shape.Indices[index + 1]].Position,
                shape.Vertices[shape.Indices[index + 2]].Position,
                Wood);
        }

        return builder.Build();
    }

    // It goes to and fro, and starts and stops gently. The ball slides on a platform that starts with a jerk.
    private static Vector3 GetPlatformPlace(float time)
    {
        float evenShare = MathF.Abs((time / SecondsPerWay % 2f) - 1f);
        float gentleShare = evenShare * evenShare * (3f - (2f * evenShare));
        return Vector3.Lerp(PlatformFarEnd, PlatformNearEnd, gentleShare);
    }

    private static MeshVertex CreateCorner(float x, float y, float z)
    {
        return new MeshVertex(new Vector3(x, y, z), Vector2.Zero, Color.White);
    }
}
