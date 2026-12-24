using System.Globalization;
using System.Numerics;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>A place that the automatic player steers to, or waits at.</summary>
/// <param name="X">How far to the right, in units.</param>
/// <param name="Z">How far to the near end, in units.</param>
internal sealed record Waypoint(float X, float Z)
{
    /// <summary>How fast the player rolls there.</summary>
    public float Speed { get; init; } = 7f;

    /// <summary>Whether it comes to rest there, instead of only passing by.</summary>
    public bool Stops { get; init; }

    /// <summary>The number of a platform to wait for, before rolling there.</summary>
    public int? Platform { get; init; }

    /// <summary>Where that platform has to arrive.</summary>
    public Vector3 Arrival { get; init; }

    /// <summary>The middle of a tile of 2 by 2 units.</summary>
    public static Waypoint Tile(float column, float row, float speed = 7f)
    {
        return new Waypoint((column * 2f) + 1f, (row * 2f) + 1f) { Speed = speed };
    }

    /// <summary>A place where the player comes to rest.</summary>
    public static Waypoint Stop(float x, float z)
    {
        return new Waypoint(x, z) { Stops = true, Speed = 5f };
    }

    /// <summary>Waits until a platform arrives at a place, and then rolls to where it is.</summary>
    public Waypoint After(int platform, float x, float y, float z)
    {
        return this with { Platform = platform, Arrival = new Vector3(x, y, z) };
    }
}

/// <summary>
/// Plays the game like a person who knows the way: it looks at the game after each step, and then plays a script of one step
/// that pushes toward the next place. It does not know how the game works inside.
/// </summary>
internal sealed class AutomaticPlayer(HeadlessGame<MarbleRunGame> game)
{
    /// <summary>A place that is not reached in this many steps is one that the player cannot get to.</summary>
    private const int StepsForOnePlace = 1500;

    /// <summary>A platform is at a place when it is this close to it.</summary>
    private const float Arrived = 0.02f;

    private CourseAttempt Attempt => game.Game.Series.Attempt;

    private Ball Marble => game.Game.Run.Marble;

    /// <summary>Rolls to one place after the other, until the course is finished. A fall or the end of the time fails the test.</summary>
    public void Play(IReadOnlyList<Waypoint> route)
    {
        int course = game.Game.Series.Index;

        for (int index = 0; index < route.Count; index++)
        {
            Waypoint waypoint = route[index];

            if (waypoint.Platform is int platform)
            {
                // First until it is away, so that the whole time that it waits is still to come.
                StepUntil(GetBrakingPush, () => !IsPlatformAt(platform, waypoint.Arrival), $"waiting before waypoint {index}");
                StepUntil(GetBrakingPush, () => IsPlatformAt(platform, waypoint.Arrival), $"waiting for waypoint {index}");
            }

            StepUntil(() => GetPush(waypoint), () => IsReached(waypoint), $"rolling to waypoint {index} at {waypoint.X}, {waypoint.Z}");

            if (Attempt.State == AttemptState.Finished)
            {
                Assert.Equal(course, game.Game.Series.Index);
                return;
            }
        }

        Assert.Fail($"Course {course + 1} is not finished at the end of the route. The marble is at {Marble.Position}.");
    }

    private void StepUntil(Func<Vector3> getPush, Func<bool> isDone, string what)
    {
        for (int step = 0; step < StepsForOnePlace; step++)
        {
            if (Attempt.State == AttemptState.Finished || isDone())
            {
                return;
            }

            game.Play(CreateInstruction(getPush()));
            Assert.True(
                game.Game.Run.FallCount == 0,
                $"The marble fell while {what}. It was put back to {Marble.Position} after {GetSecondsUsed():0.0} seconds.");
            Assert.True(Attempt.State != AttemptState.Lost, $"The time ran out while {what}. The marble is at {Marble.Position}.");
        }

        Assert.Fail($"Gave up {what}. The marble is at {Marble.Position}.");
    }

    public double GetSecondsUsed()
    {
        return Attempt.Course.Seconds - Attempt.SecondsLeft;
    }

    private bool IsPlatformAt(int platform, Vector3 place)
    {
        return Vector3.Distance(game.Game.Run.Platforms[platform].Position, place) < Arrived;
    }

    private bool IsReached(Waypoint waypoint)
    {
        float distance = Vector2.Distance(new Vector2(Marble.Position.X, Marble.Position.Z), new Vector2(waypoint.X, waypoint.Z));
        return waypoint.Stops
            ? distance < 0.35f && (Marble.Velocity - GetGroundVelocity()).Length() < 0.7f
            : distance < 1f;
    }

    /// <summary>Where to push, to get to the wanted speed toward a place.</summary>
    private Vector3 GetPush(Waypoint waypoint)
    {
        Vector3 way = new(waypoint.X - Marble.Position.X, 0f, waypoint.Z - Marble.Position.Z);
        float distance = way.Length();
        float speed = waypoint.Stops ? Math.Min(waypoint.Speed, distance * 2.5f) : waypoint.Speed;
        Vector3 wantedVelocity = distance > 0.001f ? way / distance * speed : Vector3.Zero;
        Vector3 change = wantedVelocity - ((Marble.Velocity - GetGroundVelocity()) with { Y = 0f });
        return change / Math.Max(change.Length(), 1f);
    }

    /// <summary>Where to push to stay where the marble is, on the ground or on a platform that carries it away.</summary>
    private Vector3 GetBrakingPush()
    {
        Vector3 change = -((Marble.Velocity - GetGroundVelocity()) with { Y = 0f });
        return change / Math.Max(change.Length(), 1f);
    }

    /// <summary>On a platform, the player steers by how the marble moves on it.</summary>
    private Vector3 GetGroundVelocity()
    {
        foreach (Contact contact in Marble.Contacts)
        {
            if (contact.MovingSurface is MovingSurface platform)
            {
                return platform.Velocity;
            }
        }

        return Vector3.Zero;
    }

    /// <summary>Writes one line of a script, with a strength for each direction on the screen.</summary>
    private string CreateInstruction(Vector3 push)
    {
        float right = Vector3.Dot(push, game.Game.Camera.Right);
        float up = Vector3.Dot(push, game.Game.Camera.Up);
        List<string> actions = [];
        Add(actions, right > 0f ? "push-right" : "push-left", MathF.Abs(right));
        Add(actions, up > 0f ? "push-up" : "push-down", MathF.Abs(up));
        return actions.Count == 0 ? "wait 1 step" : $"hold {string.Join(" and ", actions)} for 1 step";
    }

    private static void Add(List<string> actions, string action, float strength)
    {
        if (strength >= 0.01f)
        {
            actions.Add(string.Create(CultureInfo.InvariantCulture, $"{action} at {Math.Min(strength, 1f):0.00}"));
        }
    }
}
