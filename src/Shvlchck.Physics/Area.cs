using System.Numerics;

namespace Shvlchck.Physics;

/// <summary>
/// A box in the world that notices when a ball enters or leaves it. It pushes nothing. A ball is inside when its center is.
/// <see cref="PhysicsWorld.AreaEvents"/> has what happened in the last step.
/// </summary>
public sealed class Area
{
    private readonly Bounds bounds;
    private readonly List<Ball> ballsInside = [];

    /// <summary>Creates an area between two corners.</summary>
    /// <param name="corner">One corner of the box. Its sides are parallel to the axes of the world.</param>
    /// <param name="oppositeCorner">The corner that is farthest from the first one.</param>
    public Area(Vector3 corner, Vector3 oppositeCorner)
    {
        PreciseVector first = NumberCheck.ToExact(corner, nameof(corner));
        PreciseVector second = NumberCheck.ToExact(oppositeCorner, nameof(oppositeCorner));
        bounds = new Bounds(PreciseVector.Minimum(first, second), PreciseVector.Maximum(first, second));
    }

    /// <summary>Gets the balls that are inside after the last step, in the order in which they came.</summary>
    public IReadOnlyList<Ball> BallsInside => ballsInside;

    /// <summary>Notices a ball that was put somewhere else between two steps. It did not pass what lies between.</summary>
    internal void NoticePlace(Ball ball, List<AreaEvent> events)
    {
        bool isInside = bounds.Contains(ball.ExactPosition);

        if (isInside != ballsInside.Contains(ball))
        {
            Report(ball, isInside, events);
        }
    }

    /// <summary>Notices a ball that moved in a straight line, also when it went in and out again on its way.</summary>
    internal void NoticeWay(Ball ball, PreciseVector start, PreciseVector end, List<AreaEvent> events)
    {
        bool wasInside = bounds.Contains(start);
        bool isInside = bounds.Contains(end);

        if (wasInside != isInside)
        {
            Report(ball, isInside, events);
        }
        else if (!isInside && bounds.IsCrossedBy(start, end))
        {
            Report(ball, isEntry: true, events);
            Report(ball, isEntry: false, events);
        }
    }

    private void Report(Ball ball, bool isEntry, List<AreaEvent> events)
    {
        if (isEntry)
        {
            ballsInside.Add(ball);
        }
        else
        {
            ballsInside.Remove(ball);
        }

        events.Add(new AreaEvent(this, ball, isEntry));
    }
}

/// <summary>A ball entered or left an area.</summary>
/// <param name="Area">The area.</param>
/// <param name="Ball">The ball.</param>
/// <param name="IsEntry">Whether it entered. If not, it left.</param>
public readonly record struct AreaEvent(Area Area, Ball Ball, bool IsEntry);
