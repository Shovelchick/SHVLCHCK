using System.Numerics;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.Games.MarbleRun;

/// <summary>How far an attempt at a course has come.</summary>
internal enum AttemptState
{
    /// <summary>The player has not pushed yet, so the clock does not run.</summary>
    Ready,

    /// <summary>The clock runs.</summary>
    Running,

    /// <summary>The marble reached the finish.</summary>
    Finished,

    /// <summary>The time ran out.</summary>
    Lost,
}

/// <summary>Something that happens at one moment of an attempt.</summary>
internal enum AttemptEvent
{
    /// <summary>The marble fell off the course.</summary>
    Fall,

    /// <summary>The marble reached a new checkpoint.</summary>
    Checkpoint,

    /// <summary>The clock on the screen shows one second less.</summary>
    NewSecond,

    /// <summary>The marble reached the finish.</summary>
    Finish,

    /// <summary>The time ran out.</summary>
    Lose,
}

/// <summary>
/// One attempt at a course: the clock, the checkpoints and the finish around a <see cref="CourseRun"/>. It knows nothing about
/// keys, cameras or pictures.
/// </summary>
internal sealed class CourseAttempt
{
    /// <summary>How far below the ground a zone begins, so that a marble that lies on it is surely inside.</summary>
    private const float ZoneDepth = 0.1f;

    private readonly List<AttemptEvent> events = [];
    private readonly Area finish;
    private readonly Area[] checkpoints;

    /// <param name="course">The course.</param>
    /// <param name="feel">The numbers of how it feels to roll.</param>
    /// <param name="zoneHeight">How far above a checkpoint or the finish a marble still counts.</param>
    public CourseAttempt(Course course, FeelFile feel, float zoneHeight)
    {
        Course = course;
        Run = new CourseRun(course, feel);
        finish = CreateArea(course.Finish, zoneHeight);
        checkpoints = [.. course.Checkpoints.Select(checkpoint => CreateArea(checkpoint, zoneHeight))];
        Run.Add(finish);

        foreach (Area checkpoint in checkpoints)
        {
            Run.Add(checkpoint);
        }

        Restart();
    }

    public Course Course { get; }

    /// <summary>Gets the marble and everything that moves on the course.</summary>
    public CourseRun Run { get; }

    public AttemptState State { get; private set; }

    /// <summary>Gets whether the clock has stopped for good, because the course is finished or lost.</summary>
    public bool IsOver => State is AttemptState.Finished or AttemptState.Lost;

    /// <summary>Gets how much time the player has left. It is exact to a small part of a step.</summary>
    public double SecondsLeft { get; private set; }

    /// <summary>Gets what happened in the last step.</summary>
    public IReadOnlyList<AttemptEvent> Events => events;

    /// <summary>Gets how long the clock has run.</summary>
    public double SecondsUsed => Course.Seconds - SecondsLeft;

    /// <summary>Gets how many checkpoints count: the number of the farthest one that the marble reached.</summary>
    public int CheckpointsReached { get; private set; }

    /// <summary>Gets how long ago the marble reached a new checkpoint, or null when it has reached none.</summary>
    public double? SecondsSinceCheckpoint { get; private set; }

    /// <summary>Gets where the marble returns to after a fall: the last checkpoint, or the start. The place is on the ground.</summary>
    public Vector3 ReturnPlace =>
        CheckpointsReached == 0 ? Course.Start : Course.Checkpoints[CheckpointsReached - 1].Middle;

    /// <summary>Begins the course again, with all the time and no checkpoints.</summary>
    public void Restart()
    {
        Run.Restart();
        events.Clear();
        State = AttemptState.Ready;
        SecondsLeft = Course.Seconds;
        CheckpointsReached = 0;
        SecondsSinceCheckpoint = null;
    }

    /// <summary>Lets everything move on for one step.</summary>
    /// <param name="direction">Where the player pushes on the ground. Its length is from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    /// <returns>Whether the marble fell off the course, and was put back.</returns>
    public bool Step(Vector3 direction, float seconds)
    {
        events.Clear();

        if (State == AttemptState.Ready && direction != Vector3.Zero)
        {
            State = AttemptState.Running;
        }

        bool hasFallen = Run.Step(IsOver ? GetBrakingDirection() : direction, seconds);
        SecondsSinceCheckpoint += seconds;

        if (hasFallen)
        {
            events.Add(AttemptEvent.Fall);
        }

        if (!IsOver)
        {
            NoticeZones();
        }

        if (State == AttemptState.Running)
        {
            CountDown(seconds);
        }

        return hasFallen;
    }

    /// <summary>After the end, the marble no longer listens to the player and comes to a stop.</summary>
    private Vector3 GetBrakingDirection()
    {
        Vector3 against = -(Run.Marble.Velocity with { Y = 0f });
        return against / Math.Max(against.Length(), 1f);
    }

    private void CountDown(float seconds)
    {
        int secondsOnScreenBefore = ScreenText.CountSecondsLeft(SecondsLeft);
        SecondsLeft -= seconds;

        // Adding up many steps leaves a tiny rest, which must not give one step more.
        if (SecondsLeft < seconds / 1000d)
        {
            SecondsLeft = 0d;
            State = AttemptState.Lost;
            events.Add(AttemptEvent.Lose);
        }
        else if (ScreenText.CountSecondsLeft(SecondsLeft) < secondsOnScreenBefore)
        {
            events.Add(AttemptEvent.NewSecond);
        }
    }

    private void NoticeZones()
    {
        for (int index = 0; index < Run.AreaEvents.Count; index++)
        {
            AreaEvent areaEvent = Run.AreaEvents[index];

            if (!areaEvent.IsEntry || areaEvent.Ball != Run.Marble)
            {
                continue;
            }

            if (areaEvent.Area == finish)
            {
                State = AttemptState.Finished;
                events.Add(AttemptEvent.Finish);
                return;
            }

            ReachCheckpoint(Array.IndexOf(checkpoints, areaEvent.Area) + 1);
        }
    }

    /// <summary>Only a checkpoint that is farther than the last one counts, so that rolling back never costs progress.</summary>
    private void ReachCheckpoint(int number)
    {
        if (number <= CheckpointsReached)
        {
            return;
        }

        CheckpointsReached = number;
        SecondsSinceCheckpoint = 0d;
        events.Add(AttemptEvent.Checkpoint);
        Run.ReturnTo(ReturnPlace);
    }

    private static Area CreateArea(Zone zone, float height)
    {
        return new Area(zone.FarLeft - new Vector3(0f, ZoneDepth, 0f), zone.NearRight + new Vector3(0f, height, 0f));
    }
}
