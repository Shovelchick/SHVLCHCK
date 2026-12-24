using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.Games.MarbleRun;

/// <summary>A platform that follows its timetable.</summary>
internal sealed class RunningPlatform
{
    private readonly PlatformPath path;
    private float time;

    public RunningPlatform(PlatformPath path, Surface shape)
    {
        this.path = path;
        Surface = new MovingSurface(shape, path.Start);
    }

    public MovingSurface Surface { get; }

    /// <summary>Puts it back to its first stop, as if the course had just begun.</summary>
    public void Restart()
    {
        time = 0f;
        Surface.Place(path.Start);
    }

    /// <summary>Tells the physics where the platform goes in the next step.</summary>
    public void BeginStep(float seconds)
    {
        Surface.MoveTo(path.GetPlace(path.Advance(time, seconds)));
    }

    /// <summary>When the platform had to wait for a marble, its timetable waits too. Otherwise it would hurry afterwards.</summary>
    public void FinishStep(float seconds)
    {
        time = path.Advance(time, seconds * Surface.MovedShare);
    }
}
