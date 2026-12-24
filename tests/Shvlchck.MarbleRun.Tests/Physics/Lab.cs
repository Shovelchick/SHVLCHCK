using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>One ball on a surface, with the numbers that most tests use.</summary>
internal sealed class Lab
{
    public const float StepSeconds = 1f / 60f;
    public const float Radius = 0.5f;
    public const float Gravity = 20f;
    public const float HighestSpeed = 40f;

    /// <summary>How hard a solid ball is to spin, for a mass and a radius of 1.</summary>
    private const float Inertia = 2f / 5f;

    public Lab(Surface surface, Vector3 position, float radius = Radius, float highestSpeed = HighestSpeed)
    {
        World = new PhysicsWorld { Gravity = new Vector3(0f, -Gravity, 0f) };
        World.Add(surface);
        Ball = new Ball(radius, highestSpeed);
        Ball.Place(position);
        World.Add(Ball);
    }

    public PhysicsWorld World { get; }

    public Ball Ball { get; }

    /// <summary>The energy of height, movement and spin together, for a mass of 1.</summary>
    public float Energy =>
        (Gravity * Ball.Position.Y) + (0.5f * (Ball.Velocity.LengthSquared() + (Inertia * Ball.Radius * Ball.Radius * Ball.Spin.LengthSquared())));

    /// <summary>Lets the ball move with the spin that belongs to rolling on a surface.</summary>
    public void Roll(Vector3 velocity, Vector3 normal)
    {
        Ball.Velocity = velocity;
        Ball.Spin = Vector3.Cross(normal, velocity) / Ball.Radius;
    }

    public void Run(int steps, Action? afterStep = null)
    {
        for (int step = 0; step < steps; step++)
        {
            World.Step(StepSeconds);
            afterStep?.Invoke();
        }
    }
}
