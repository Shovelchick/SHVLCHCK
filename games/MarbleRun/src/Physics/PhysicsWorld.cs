using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>
/// Moves balls over surfaces, lets them push each other, and notices when they enter an area. Call <see cref="Step"/> once in
/// each step of the game.
/// </summary>
/// <remarks>
/// The same surfaces, balls and steps always give the same result, as long as everything is added in the same order.<br/>
/// Everything happens in units and seconds.
/// </remarks>
internal sealed class PhysicsWorld
{
    private readonly List<Ball> balls = [];
    private readonly List<MovingSurface> movingSurfaces = [];
    private readonly List<Area> areas = [];
    private readonly List<AreaEvent> areaEvents = [];
    private readonly List<PreciseVector> placesBeforeMove = [];
    private readonly BallMover mover = new();

    /// <summary>Gets or sets how strongly everything falls, and in which direction.</summary>
    public Vector3 Gravity { get; set; }

    /// <summary>
    /// Gets or sets the slowest hit, in units per second, that makes a ball bounce. A slower ball stays on the surface, or it
    /// would never stop making tiny jumps.
    /// </summary>
    public float SlowestBounce { get; set; } = 1f;

    /// <summary>Gets or sets how much of its speed a ball keeps when it bounces off another one, from 0 to 1.</summary>
    public float BallBounciness { get; set; }

    /// <summary>Gets or sets how well balls grip each other. With 0, a ball never makes another one spin.</summary>
    public float BallFriction { get; set; }

    public IReadOnlyList<Ball> Balls => balls;

    /// <summary>
    /// Gets which balls entered or left an area in the last step, in order. A ball that was put into an area or out of it is
    /// listed after the next step.
    /// </summary>
    public IReadOnlyList<AreaEvent> AreaEvents => areaEvents;

    /// <summary>Adds a surface that never moves.</summary>
    public void Add(Surface surface)
    {
        ArgumentNullException.ThrowIfNull(surface);
        mover.Add(surface);
    }

    public void Add(MovingSurface surface)
    {
        ArgumentNullException.ThrowIfNull(surface);
        movingSurfaces.Add(surface);
        mover.Add(surface);
    }

    public void Add(Ball ball)
    {
        ArgumentNullException.ThrowIfNull(ball);
        balls.Add(ball);
        placesBeforeMove.Add(PreciseVector.Zero);
        mover.Add(ball);
    }

    public void Add(Area area)
    {
        ArgumentNullException.ThrowIfNull(area);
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
