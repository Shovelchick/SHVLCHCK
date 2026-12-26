using System.Numerics;

namespace Shvlchck.Physics;

/// <summary>
/// Moves balls over surfaces, lets them push each other, and notices when they enter an area. Call <see cref="Step"/> once in
/// each step of the game.
/// </summary>
/// <remarks>
/// The same surfaces, balls and steps always give the same result, as long as everything is added in the same order.<br/>
/// Everything happens in units and seconds.
/// </remarks>
public sealed class PhysicsWorld
{
    private readonly List<Ball> balls = [];
    private readonly List<Surface> surfaces = [];
    private readonly List<MovingSurface> movingSurfaces = [];
    private readonly List<Area> areas = [];
    private readonly List<AreaEvent> areaEvents = [];
    private readonly List<PreciseVector> placesBeforeMove = [];
    private readonly BallMover mover = new();

    /// <summary>
    /// Gets or sets how strongly everything falls, and in which direction. With (0, -20, 0), a ball that falls gets 20 units per
    /// second faster in each second.
    /// </summary>
    public required Vector3 Gravity
    {
        get;
        set
        {
            NumberCheck.ThrowIfNotFinite(value, nameof(Gravity));
            field = value;
        }
    }

    /// <summary>
    /// Gets or sets the slowest hit, in units per second, that makes a ball bounce. A slower ball stays on the surface, or it
    /// would never stop making tiny jumps.
    /// </summary>
    public float SlowestBounce
    {
        get;
        set
        {
            NumberCheck.ThrowIfBelowZero(value, nameof(SlowestBounce));
            field = value;
        }
    } = 1f;

    /// <summary>Gets or sets how much of its speed a ball keeps when it bounces off another one, from 0 to 1.</summary>
    public float BallBounciness
    {
        get;
        set
        {
            NumberCheck.ThrowIfNotShare(value, nameof(BallBounciness));
            field = value;
        }
    }

    /// <summary>Gets or sets how well balls grip each other. With 0, a ball never makes another one spin.</summary>
    public float BallFriction
    {
        get;
        set
        {
            NumberCheck.ThrowIfBelowZero(value, nameof(BallFriction));
            field = value;
        }
    }

    /// <summary>Gets all balls, in the order in which they were added.</summary>
    public IReadOnlyList<Ball> Balls => balls;

    /// <summary>
    /// Gets which balls entered or left an area in the last step, in order. A ball that was put into an area or out of it is
    /// listed after the next step.
    /// </summary>
    public IReadOnlyList<AreaEvent> AreaEvents => areaEvents;

    /// <summary>Adds a surface that never moves.</summary>
    /// <param name="surface">The surface. Other worlds can use it too.</param>
    public void Add(Surface surface)
    {
        ThrowIfAlreadyAdded(surfaces, surface);
        surfaces.Add(surface);
        mover.Add(surface);
    }

    /// <summary>Adds a surface that moves, such as a platform.</summary>
    /// <param name="surface">The surface. It belongs to one world only.</param>
    public void Add(MovingSurface surface)
    {
        ThrowIfAlreadyAdded(movingSurfaces, surface);
        movingSurfaces.Add(surface);
        mover.Add(surface);
    }

    /// <summary>Adds a ball.</summary>
    /// <param name="ball">The ball. It belongs to one world only.</param>
    public void Add(Ball ball)
    {
        ThrowIfAlreadyAdded(balls, ball);
        balls.Add(ball);
        placesBeforeMove.Add(PreciseVector.Zero);
        mover.Add(ball);
    }

    /// <summary>Adds an area that notices balls.</summary>
    /// <param name="area">The area. It belongs to one world only.</param>
    public void Add(Area area)
    {
        ThrowIfAlreadyAdded(areas, area);
        areas.Add(area);
    }

    /// <summary>Lets time pass.</summary>
    /// <param name="seconds">How much. Give the same time in every step, such as <c>StepTime.StepSeconds</c>.</param>
    public void Step(float seconds)
    {
        NumberCheck.ThrowIfNotAboveZero(seconds, nameof(seconds));
        BeginStep(seconds);
        PreciseVector gravity = PreciseVector.From(Gravity);
        int moveCount = mover.CountMoves(gravity, seconds);
        MoveRules rules = new(gravity, (double)seconds / moveCount, moveCount, SlowestBounce, BallFriction, BallBounciness);

        for (int move = 0; move < moveCount; move++)
        {
            RememberPlaces();
            mover.Move(rules);
            NoticeWays();
        }

        foreach (MovingSurface surface in movingSurfaces)
        {
            surface.FinishStep(moveCount);
        }
    }

    /// <summary>Something that is in the world twice would be moved twice in each step.</summary>
    private static void ThrowIfAlreadyAdded<T>(List<T> parts, T part)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(part);

        if (parts.Contains(part))
        {
            throw new ArgumentException($"This {typeof(T).Name} is already in the world. Add everything only once.", nameof(part));
        }
    }

    private void BeginStep(double seconds)
    {
        areaEvents.Clear();

        foreach (MovingSurface surface in movingSurfaces)
        {
            surface.BeginStep(seconds);
        }

        foreach (Ball ball in balls)
        {
            ball.BeginStep();

            foreach (Area area in areas)
            {
                area.NoticePlace(ball, areaEvents);
            }
        }
    }

    private void RememberPlaces()
    {
        for (int index = 0; index < balls.Count; index++)
        {
            placesBeforeMove[index] = balls[index].ExactPosition;
        }
    }

    private void NoticeWays()
    {
        for (int index = 0; index < balls.Count; index++)
        {
            foreach (Area area in areas)
            {
                area.NoticeWay(balls[index], placesBeforeMove[index], balls[index].ExactPosition, areaEvents);
            }
        }
    }
}
