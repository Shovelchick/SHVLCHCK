using System.Numerics;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.Games.MarbleRun;

/// <summary>The marble on its way through a course. It knows nothing about keys, cameras or pictures.</summary>
internal sealed class CourseRun
{
    /// <summary>A wall pushes the marble sideways. Only something that also pushes it up a little counts as ground.</summary>
    private const float LeastUpwardPush = 0.1f;

    private readonly FeelFile feel;
    private readonly PhysicsWorld world;
    private readonly Vector3 start;
    private readonly float lowestPlace;

    public CourseRun(Course course, FeelFile feel)
    {
        this.feel = feel;
        start = course.Start + new Vector3(0f, feel.MarbleRadius, 0f);
        lowestPlace = course.LowestHeight - feel.FallDepth;
        world = new PhysicsWorld { Gravity = new Vector3(0f, -feel.Gravity, 0f), SlowestBounce = feel.SlowestBounce };
        world.Add(CreateSurface(course, feel));
        Marble = new Ball(feel.MarbleRadius, feel.HighestSpeed);
        world.Add(Marble);
        ReturnToStart();
    }

    public Ball Marble { get; }

    /// <summary>Gets how often the marble has fallen off the course.</summary>
    public int FallCount { get; private set; }

    /// <summary>Gets whether the marble was on the ground in the last step.</summary>
    public bool TouchesGround { get; private set; }

    /// <summary>Lets the marble roll on for one step.</summary>
    /// <param name="direction">Where the player pushes on the ground. Its length is from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    /// <returns>Whether the marble fell off the course, and is back at the start.</returns>
    public bool Step(Vector3 direction, float seconds)
    {
        Marble.Push = MarblePush.Create(direction, Marble.Velocity, TouchesGround, feel);
        world.Step(seconds);
        TouchesGround = IsOnGround();

        if (Marble.Position.Y >= lowestPlace)
        {
            return false;
        }

        FallCount++;
        ReturnToStart();
        return true;
    }

    /// <summary>Puts the marble back where it began. It lies still there.</summary>
    public void ReturnToStart()
    {
        Marble.Place(start);
        TouchesGround = false;
    }

    private bool IsOnGround()
    {
        for (int index = 0; index < Marble.Contacts.Count; index++)
        {
            if (Marble.Contacts[index].Normal.Y >= LeastUpwardPush)
            {
                return true;
            }
        }

        return false;
    }

    private static Surface CreateSurface(Course course, FeelFile feel)
    {
        SurfaceBuilder builder = new();

        foreach (CourseFace face in course.Faces)
        {
            builder.AddTriangle(face.First, face.Second, face.Third, face.Part == CoursePart.Wall ? feel.Walls : feel.Ground);
        }

        return builder.Build();
    }
}
