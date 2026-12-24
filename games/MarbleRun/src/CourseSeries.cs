using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun;

/// <summary>The courses of the game in their order, and the attempt at one of them.</summary>
internal sealed class CourseSeries
{
    private readonly IReadOnlyList<Course> courses;
    private readonly FeelFile feel;
    private readonly RulesFile rules;

    /// <param name="courses">The courses in order. There must be at least one.</param>
    /// <param name="feel">The numbers of how it feels to roll.</param>
    /// <param name="rules">The rules.</param>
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

    public IReadOnlyList<Course> Courses => courses;

    public CourseAttempt Attempt { get; private set; }

    /// <summary>Gets whether no other course follows.</summary>
    public bool IsLast => Index == Count - 1;

    /// <summary>Begins an attempt at a course.</summary>
    /// <param name="index">The number of the course, counted from 0.</param>
    public void Start(int index)
    {
        Attempt = CreateAttempt(index);
        Index = index;
    }

    private CourseAttempt CreateAttempt(int index)
    {
        return new CourseAttempt(courses[index], feel, rules.ZoneHeight);
    }
}
