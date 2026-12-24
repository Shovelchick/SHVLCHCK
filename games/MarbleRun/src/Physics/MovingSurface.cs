using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>
/// A surface that moves without turning, such as a platform. It carries the balls that lie on it and pushes those in its way.
/// Say in each step where it goes with <see cref="MoveTo"/>.
/// </summary>
/// <remarks>
/// Balls cannot stop it, with one exception: it waits while it would squeeze a ball that has no way out. It then does not get
/// as far as it should, and <see cref="MovedShare"/> says how far it got.<br/>
/// Other surfaces never stop it. It moves right through them.
/// </remarks>
internal sealed class MovingSurface
{
    private PreciseVector target;
    private PreciseVector plannedVelocity;
    private PreciseVector velocityBefore;
    private int movesMade;
    private int movesPlanned = 1;

    /// <param name="shape">The shape. The middle of the world becomes the position of the surface.</param>
    /// <param name="position">Where the surface is in the beginning.</param>
    public MovingSurface(Surface shape, Vector3 position)
    {
        ArgumentNullException.ThrowIfNull(shape);
        Shape = shape;
        Place(position);
    }

    public Surface Shape { get; }

    public Vector3 Position => ExactPosition.ToVector3();

    /// <summary>Gets where the surface was before the last step, for smooth drawing.</summary>
    public Vector3 PreviousPosition { get; private set; }

    /// <summary>Gets where the surface moves, and how far in one second. It is 0 while the surface waits for a ball.</summary>
    public Vector3 Velocity => ExactVelocity.ToVector3();

    /// <summary>
    /// Gets how much of its way the surface went in the last step, from 0 to 1. It is below 1 only when the surface had to wait
    /// for a ball. Let its timetable wait too, or it has to hurry afterwards.
    /// </summary>
    public float MovedShare => (float)movesMade / movesPlanned;

    internal PreciseVector ExactPosition { get; private set; }

    /// <summary>The velocity in the small move that is being worked out, or in the last one.</summary>
    internal PreciseVector ExactVelocity { get; private set; }

    /// <summary>How much the velocity differs from the one in the small move before.</summary>
    internal PreciseVector VelocityChange => ExactVelocity - velocityBefore;

    internal double PlannedSpeed => plannedVelocity.Length;

    /// <summary>Moves the surface in the next step, evenly and in a straight line. Without this it stays where it is.</summary>
    /// <param name="position">Where it is at the end of the step. Use <see cref="Place"/> for a jump.</param>
    public void MoveTo(Vector3 position)
    {
        target = NumberCheck.ToExact(position, nameof(position));
    }

    /// <summary>Puts the surface somewhere else, without taking anything along. It is drawn there right away.</summary>
    public void Place(Vector3 position)
    {
        target = NumberCheck.ToExact(position, nameof(position));
        ExactPosition = target;
        ExactVelocity = PreciseVector.Zero;
        plannedVelocity = PreciseVector.Zero;
        PreviousPosition = Position;
    }

    internal void BeginStep(double seconds)
    {
        PreviousPosition = Position;
        plannedVelocity = (target - ExactPosition) / seconds;
        movesMade = 0;
    }

    internal void BeginMove()
    {
        velocityBefore = ExactVelocity;
        ExactVelocity = plannedVelocity;
    }

    /// <summary>Lets the surface stand still in this small move.</summary>
    internal void Wait()
    {
        ExactVelocity = PreciseVector.Zero;
    }

    internal void FinishMove(double seconds)
    {
        ExactPosition += ExactVelocity * seconds;
        movesMade += ExactVelocity == plannedVelocity ? 1 : 0;
    }

    internal void FinishStep(int moveCount)
    {
        movesPlanned = moveCount;

        if (movesMade == moveCount)
        {
            // Many small moves add up to almost the same place. This is exactly the right one.
            ExactPosition = target;
        }

        target = ExactPosition;
    }
}
