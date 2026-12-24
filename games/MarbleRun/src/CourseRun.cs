using System.Numerics;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.Games.MarbleRun;

/// <summary>
/// The marble on its way through a course, with everything that moves there. It knows nothing about keys, cameras or pictures.
/// </summary>
internal sealed class CourseRun
{
    /// <summary>A wall pushes the marble sideways. Only something that also pushes it up a little counts as ground.</summary>
    private const float LeastUpwardPush = 0.1f;

    /// <summary>A marble whose lowest point is this close above a pit has fallen into it. It may bounce a little there.</summary>
    private const float PitReach = 0.5f;

    private readonly FeelFile feel;
    private readonly PhysicsWorld world;
    private readonly Vector3 start;
    private readonly float lowestPlace;
    private readonly float? pitHeight;
    private readonly RunningPlatform[] platforms;
    private readonly Vector3[] loosePlaces;
    private readonly Ball[] looseMarbles;

    /// <summary>Where the center of the marble is put after a fall.</summary>
    private Vector3 returnPlace;

    /// <summary>How the ground under the marble moves. It is 0 unless the marble is on a platform.</summary>
    private Vector3 groundVelocity;

    public CourseRun(Course course, FeelFile feel)
    {
        this.feel = feel;
        start = course.Start + new Vector3(0f, feel.MarbleRadius, 0f);
        lowestPlace = course.LowestHeight - feel.FallDepth;
        pitHeight = course.PitHeight;
        world = new PhysicsWorld
        {
            Gravity = new Vector3(0f, -feel.Gravity, 0f),
            SlowestBounce = feel.SlowestBounce,
            BallBounciness = feel.MarbleBounciness,
            BallFriction = feel.MarbleFriction,
        };
        world.Add(CreateSurface(course.Faces, feel));

        foreach (Bumper bumper in course.Bumpers)
        {
            world.Add(CreateSurface(bumper.Faces, feel, bumper.Kick));
        }

        platforms = [.. course.Platforms.Select(platform => new RunningPlatform(platform.Path, CreateSurface(platform.Faces, feel)))];
        Platforms = [.. platforms.Select(platform => platform.Surface)];

        foreach (MovingSurface platform in Platforms)
        {
            world.Add(platform);
        }

        Marble = new Ball(feel.MarbleRadius, feel.HighestSpeed);
        world.Add(Marble);
        loosePlaces = [.. course.LooseMarbles.Select(marble => marble.Place)];
        looseMarbles = [.. course.LooseMarbles.Select(marble => new Ball(marble.Radius, feel.HighestSpeed))];

        foreach (Ball marble in looseMarbles)
        {
            world.Add(marble);
        }

        Restart();
    }

    /// <summary>Gets the marble that the player steers.</summary>
    public Ball Marble { get; }

    /// <summary>Gets the marbles that nobody steers, in the order of the course's file.</summary>
    public IReadOnlyList<Ball> LooseMarbles => looseMarbles;

    /// <summary>Gets the platforms in the order of the course's file. The middle of the top is their position.</summary>
    public IReadOnlyList<MovingSurface> Platforms { get; }

    /// <summary>Gets which balls entered or left an area in the last step.</summary>
    public IReadOnlyList<AreaEvent> AreaEvents => world.AreaEvents;

    /// <summary>Gets how often the marble has fallen off the course since the last restart.</summary>
    public int FallCount { get; private set; }

    /// <summary>Gets whether the marble was on the ground, or on something that lies on it, in the last step.</summary>
    public bool TouchesGround { get; private set; }

    /// <summary>
    /// Gets how fast the marble rolled on what is under it in the last step, or 0 when it was in the air. A marble that rides on a
    /// platform does not roll.
    /// </summary>
    public float RollingSpeed => TouchesGround ? (Marble.Velocity - groundVelocity).Length() : 0f;

    /// <summary>Adds a box that notices the marbles.</summary>
    public void Add(Area area)
    {
        world.Add(area);
    }

    /// <summary>Makes another place the one that the marble returns to after a fall.</summary>
    /// <param name="placeOnGround">The place on the ground.</param>
    public void ReturnTo(Vector3 placeOnGround)
    {
        returnPlace = placeOnGround + new Vector3(0f, feel.MarbleRadius, 0f);
    }

    /// <summary>Lets everything move on for one step.</summary>
    /// <param name="direction">Where the player pushes on the ground. Its length is from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    /// <returns>Whether the marble fell off the course, and was put back.</returns>
    public bool Step(Vector3 direction, float seconds)
    {
        foreach (RunningPlatform platform in platforms)
        {
            platform.BeginStep(seconds);
        }

        Marble.Push = MarblePush.Create(direction, Marble.Velocity - groundVelocity, TouchesGround, feel);
        world.Step(seconds);

        foreach (RunningPlatform platform in platforms)
        {
            platform.FinishStep(seconds);
        }

        LookAtGround();
        ReturnFallenLooseMarbles();

        if (!HasFallen(Marble))
        {
            return false;
        }

        FallCount++;
        ReturnMarble();
        return true;
    }

    /// <summary>Puts everything back to where it began: the marble, the loose marbles and the platforms.</summary>
    public void Restart()
    {
        foreach (RunningPlatform platform in platforms)
        {
            platform.Restart();
        }

        for (int index = 0; index < looseMarbles.Length; index++)
        {
            looseMarbles[index].Place(loosePlaces[index]);
        }

        FallCount = 0;
        returnPlace = start;
        ReturnMarble();
    }

    /// <summary>Puts only the marble back. It lies still there, and everything else goes on.</summary>
    private void ReturnMarble()
    {
        for (int index = 0; index < looseMarbles.Length; index++)
        {
            // One that was pushed onto the start would be in the way.
            if (Overlaps(looseMarbles[index], returnPlace, Marble.Radius))
            {
                looseMarbles[index].Place(loosePlaces[index]);
            }
        }

        Marble.Place(returnPlace);
        TouchesGround = false;
        groundVelocity = Vector3.Zero;
    }

    /// <summary>A loose marble that fell off the course falls on until its place is free.</summary>
    private void ReturnFallenLooseMarbles()
    {
        for (int index = 0; index < looseMarbles.Length; index++)
        {
            if (HasFallen(looseMarbles[index]) && IsFree(loosePlaces[index], looseMarbles[index].Radius))
            {
                looseMarbles[index].Place(loosePlaces[index]);
            }
        }
    }

    private bool HasFallen(Ball ball)
    {
        return ball.Position.Y < lowestPlace || ball.Position.Y - ball.Radius < pitHeight + PitReach;
    }

    private bool IsFree(Vector3 place, float radius)
    {
        for (int index = 0; index < world.Balls.Count; index++)
        {
            if (Overlaps(world.Balls[index], place, radius))
            {
                return false;
            }
        }

        return true;
    }

    private static bool Overlaps(Ball ball, Vector3 place, float radius)
    {
        return Vector3.Distance(ball.Position, place) < ball.Radius + radius;
    }

    private void LookAtGround()
    {
        TouchesGround = false;
        groundVelocity = Vector3.Zero;

        for (int index = 0; index < Marble.Contacts.Count; index++)
        {
            Contact contact = Marble.Contacts[index];

            if (contact.Normal.Y >= LeastUpwardPush)
            {
                TouchesGround = true;
                groundVelocity = contact.MovingSurface?.Velocity ?? Vector3.Zero;
            }
        }
    }

    private static Surface CreateSurface(IReadOnlyList<CourseFace> faces, FeelFile feel, float kick = 0f)
    {
        SurfaceBuilder builder = new();

        foreach (CourseFace face in faces)
        {
            builder.AddTriangle(face.First, face.Second, face.Third, GetMaterial(face.Part, feel));
        }

        return builder.Build(kick);
    }

    private static SurfaceMaterial GetMaterial(CoursePart part, FeelFile feel)
    {
        return part switch
        {
            CoursePart.Wall => feel.Walls,
            CoursePart.Platform => feel.Platforms,
            CoursePart.Bumper => feel.Bumpers,
            CoursePart.Pit => feel.Ground,
            _ => feel.Ground,
        };
    }
}
