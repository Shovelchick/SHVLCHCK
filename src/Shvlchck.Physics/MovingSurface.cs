using System.Numerics;

namespace Shvlchck.Physics;

/// <summary>
/// A surface that moves without turning, such as a platform. It carries the balls that lie on it and pushes those in its way.
/// Set <see cref="NextPosition"/> before each step to say where it goes.
/// </summary>
/// <remarks>
/// Balls cannot stop it, with one exception: it waits while it would squeeze a ball that has no way out. It then does not get
/// as far as it should, and <see cref="MovedShare"/> says how far it got.<br/>
/// Other surfaces never stop it. It moves right through them.
/// </remarks>
public sealed class MovingSurface
{
    private PreciseVector target;
    private PreciseVector plannedVelocity;
    private PreciseVector velocityBefore;
    private int movesMade;
    private int movesPlanned = 1;

    /// <summary>Creates a surface that stands still until <see cref="NextPosition"/> is set.</summary>
    /// <param name="shape">The shape. The middle of the world becomes the position of the surface.</param>
    /// <param name="position">Where the surface is in the beginning.</param>
    public MovingSurface(Surface shape, Vector3 position)
    {
        ArgumentNullException.ThrowIfNull(shape);
        Shape = shape;
        PlaceAt(position);
    }

    /// <summary>Gets the shape. The same one can be used by several moving surfaces.</summary>
    public Surface Shape { get; }

    /// <summary>Gets where the surface is. <see cref="PlaceAt"/> puts it somewhere else at once.</summary>
    public Vector3 Position => ExactPosition.ToVector3();

    /// <summary>Gets where the surface was before the last step, for smooth drawing.</summary>
    public Vector3 PreviousPosition { get; private set; }

    /// <summary>
    /// Gets or sets where the surface is at the end of the next step. It moves there evenly, in a straight line and within this one
    /// step, however far it is, so give it a place a little farther along in each step. If it is not set, the surface stays where
    /// it is. Use <see cref="PlaceAt"/> for a jump.
    /// </summary>
    public Vector3 NextPosition
    {
        get => target.ToVector3();
        set => target = NumberCheck.ToExact(value, nameof(NextPosition));
    }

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

    /// <summary>Puts the surface somewhere else, without taking anything along. It is drawn there right away.</summary>
    /// <param name="position">Where the middle of its shape is.</param>
    public void PlaceAt(Vector3 position)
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
