using System.Numerics;

namespace Shvlchck.Physics;

/// <summary>A solid ball. Add it to a <see cref="PhysicsWorld"/>, which moves it.</summary>
public sealed class Ball
{
    private readonly List<Contact> contacts = [];
    private readonly List<Touch> touches = [];

    /// <summary>
    /// Creates a ball that lies still at the middle of the world. All balls are made of the same stuff, so one with twice the
    /// radius is eight times as heavy.
    /// </summary>
    /// <param name="radius">The distance from the center to the surface.</param>
    /// <param name="highestSpeed">
    /// The ball never gets faster than this, in units per second. A higher limit does no harm, but a very fast ball takes more
    /// time to calculate.
    /// </param>
    public Ball(float radius, float highestSpeed)
    {
        NumberCheck.ThrowIfNotAboveZero(radius, nameof(radius));
        NumberCheck.ThrowIfNotAboveZero(highestSpeed, nameof(highestSpeed));
        Radius = radius;
        HighestSpeed = highestSpeed;
    }

    /// <summary>Gets the distance from the center to the surface.</summary>
    public float Radius { get; }

    /// <summary>Gets the speed, in units per second, that the ball never exceeds.</summary>
    public float HighestSpeed { get; }

    /// <summary>Gets where the center is. <see cref="PlaceAt"/> puts the ball somewhere else.</summary>
    public Vector3 Position => ExactPosition.ToVector3();

    /// <summary>Gets where the center was before the last step, for smooth drawing.</summary>
    public Vector3 PreviousPosition { get; private set; }

    /// <summary>Gets how the ball is turned.</summary>
    public Quaternion Rotation => ExactRotation.ToQuaternion();

    /// <summary>Gets how the ball was turned before the last step, for smooth drawing.</summary>
    public Quaternion PreviousRotation { get; private set; } = Quaternion.Identity;

    /// <summary>Gets or sets where the ball moves, and how far in one second.</summary>
    public Vector3 Velocity
    {
        get => ExactVelocity.ToVector3();
        set => ExactVelocity = NumberCheck.ToExact(value, nameof(Velocity));
    }

    /// <summary>
    /// Gets or sets how the ball spins. The direction is the axis, and the length is the angle in one second, in radians. Seen
    /// from the tip of the axis, the ball turns counterclockwise.
    /// </summary>
    public Vector3 Spin
    {
        get => ExactSpin.ToVector3();
        set => ExactSpin = NumberCheck.ToExact(value, nameof(Spin));
    }

    /// <summary>
    /// Gets or sets how strongly something pushes the ball, such as the player. It works like gravity in this direction: it makes
    /// the ball this much faster in one second, and goes on until it is changed. For a single shove, change
    /// <see cref="Velocity"/> instead.
    /// </summary>
    public Vector3 Push
    {
        get => ExactPush.ToVector3();
        set => ExactPush = NumberCheck.ToExact(value, nameof(Push));
    }

    /// <summary>Gets every push that surfaces and other balls gave the ball in the last step, in order.</summary>
    /// <remarks>
    /// A step consists of several small moves, so a floor that the ball rolls on is in the list more than once. The list is
    /// empty while the ball flies.
    /// </remarks>
    public IReadOnlyList<Contact> Contacts => contacts;

    internal PreciseVector ExactPosition { get; set; }

    internal PreciseVector ExactVelocity { get; set; }

    internal PreciseVector ExactSpin { get; set; }

    internal PreciseRotation ExactRotation { get; set; } = PreciseRotation.None;

    internal PreciseVector ExactPush { get; private set; }

    /// <summary>What lies on what is decided by the last small move alone, so these are only the surfaces of that one.</summary>
    internal List<Touch> Touches => touches;

    /// <summary>One divided by the mass. Only the relation between two balls matters, so the unit does not.</summary>
    internal double InverseMass => 1.0 / ((double)Radius * Radius * Radius);

    /// <summary>Puts the ball somewhere else, where it lies still. It is drawn there right away, and does not fly there.</summary>
    /// <param name="position">Where the center is. Leave some space to every surface.</param>
    public void PlaceAt(Vector3 position)
    {
        ExactPosition = NumberCheck.ToExact(position, nameof(position));
        ExactVelocity = PreciseVector.Zero;
        ExactSpin = PreciseVector.Zero;
        ExactRotation = PreciseRotation.None;
        contacts.Clear();
        touches.Clear();
        RememberPlace();
    }

    /// <summary>Starts a step.</summary>
    internal void BeginStep()
    {
        contacts.Clear();
        RememberPlace();
    }

    internal void AddContact(in Contact contact)
    {
        contacts.Add(contact);
    }

    private void RememberPlace()
    {
        PreviousPosition = Position;
        PreviousRotation = Rotation;
    }
}

/// <summary>A surface that pressed against a ball in one small move.</summary>
/// <param name="Normal">The direction from the surface to the ball.</param>
/// <param name="Strength">How much it changed the speed of the ball in this direction.</param>
/// <param name="Friction">How well the ball grips it.</param>
/// <param name="MovingSurface">What moves the surface, or null when it is a fixed one.</param>
internal readonly record struct Touch(PreciseVector Normal, double Strength, double Friction, MovingSurface? MovingSurface);
