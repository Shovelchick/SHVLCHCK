using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>Moves balls over fixed surfaces. Call <see cref="Step"/> once in each step of the game.</summary>
/// <remarks>
/// The same surfaces, balls and steps always give the same result.<br/>
/// Everything happens in units and seconds. The surfaces never move yet.
/// </remarks>
internal sealed class PhysicsWorld
{
    private readonly List<Surface> surfaces = [];
    private readonly List<Ball> balls = [];
    private readonly BallMover mover = new();

    /// <summary>Gets or sets how strongly everything falls, and in which direction.</summary>
    public Vector3 Gravity { get; set; }

    /// <summary>
    /// Gets or sets the slowest hit, in units per second, that makes a ball bounce. A slower ball stays on the surface, or it
    /// would never stop making tiny jumps.
    /// </summary>
    public float SlowestBounce { get; set; } = 1f;

    public IReadOnlyList<Ball> Balls => balls;

    public void Add(Surface surface)
    {
        ArgumentNullException.ThrowIfNull(surface);
        surfaces.Add(surface);
    }

    public void Add(Ball ball)
    {
        ArgumentNullException.ThrowIfNull(ball);
        balls.Add(ball);
    }

    /// <summary>Lets time pass.</summary>
    /// <param name="seconds">How much. Give the same time in every step, such as <c>StepTime.StepSeconds</c>.</param>
    public void Step(float seconds)
    {
        if (!(seconds > 0f && float.IsFinite(seconds)))
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "The time must be an ordinary number above 0.");
        }

        PreciseVector gravity = PreciseVector.From(Gravity);
        int moveCount = 0;

        foreach (Ball ball in balls)
        {
            ball.BeginStep();
            moveCount = Math.Max(moveCount, BallMover.CountMoves(ball, gravity, seconds));
        }

        // All balls make their small moves together, so that later they can also meet between two steps.
        for (int move = 0; move < moveCount; move++)
        {
            foreach (Ball ball in balls)
            {
                mover.Move(ball, surfaces, gravity, (double)seconds / moveCount, SlowestBounce);
            }
        }
    }
}
