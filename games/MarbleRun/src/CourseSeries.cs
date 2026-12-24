using System.Numerics;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun;

/// <summary>What happened in a step of a <see cref="CourseSeries"/> that the picture has to know about.</summary>
internal enum SeriesEvent
{
    None,

    /// <summary>The marble was put somewhere else, so the camera has to jump there.</summary>
    MarbleReturned,

    /// <summary>Another attempt at another course began, so its picture has to be made.</summary>
    NewCourse,
}

/// <summary>The courses of the game, one after the other. It knows nothing about keys, cameras or pictures.</summary>
internal sealed class CourseSeries
{
    private readonly IReadOnlyList<Course> courses;
    private readonly FeelFile feel;
    private readonly RulesFile rules;
    private double secondsSinceFinish;

    /// <param name="courses">The courses in order. There must be at least one.</param>
    /// <param name="feel">The numbers of how it feels to roll.</param>
    /// <param name="rules">How the courses follow each other.</param>
    public CourseSeries(IReadOnlyList<Course> courses, FeelFile feel, RulesFile rules)
    {
        this.courses = courses;
        this.feel = feel;
        this.rules = rules;
        Attempt = CreateAttempt(0);
    }

    /// <summary>Gets the number of the course that is played, counted from 0.</summary>
    public int Index { get; private set; }

    public int Count => courses.Count;

    public CourseAttempt Attempt { get; private set; }

    /// <summary>Gets whether the last course is finished.</summary>
    public bool IsAllFinished => Attempt.State == AttemptState.Finished && Index == Count - 1;

    /// <summary>Gets how long it takes until the next course starts by itself, or null when none is about to.</summary>
    public double? SecondsUntilNextCourse =>
        Attempt.State == AttemptState.Finished && !IsAllFinished
            ? Math.Max(rules.SecondsBeforeNextCourse - secondsSinceFinish, 0d)
            : null;

    /// <summary>Begins the course again that is played now.</summary>
    public void Restart()
    {
        Attempt.Restart();
        secondsSinceFinish = 0d;
    }

    /// <summary>Lets everything move on for one step.</summary>
    /// <param name="direction">Where the player pushes on the ground. Its length is from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    /// <param name="goesOn">
    /// Whether the player pressed to go on: to the next course after a finish, from the beginning after the last one, or to try
    /// again after the time ran out. At other times it does nothing.
    /// </param>
    public SeriesEvent Step(Vector3 direction, float seconds, bool goesOn)
    {
        if (goesOn && Attempt.State == AttemptState.Lost)
        {
            Restart();
            return SeriesEvent.MarbleReturned;
        }

        if (Attempt.State == AttemptState.Finished)
        {
            secondsSinceFinish += seconds;

            if (goesOn || (!IsAllFinished && secondsSinceFinish >= rules.SecondsBeforeNextCourse))
            {
                Start((Index + 1) % Count);
                return SeriesEvent.NewCourse;
            }
        }

        return Attempt.Step(direction, seconds) ? SeriesEvent.MarbleReturned : SeriesEvent.None;
    }

    private void Start(int index)
    {
        Index = index;
        Attempt = CreateAttempt(index);
        secondsSinceFinish = 0d;
    }

    private CourseAttempt CreateAttempt(int index)
    {
        return new CourseAttempt(courses[index], feel, rules.ZoneHeight);
    }
}
