using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>A solid ball. Add it to a <see cref="PhysicsWorld"/>, which moves it.</summary>
internal sealed class Ball
{
    private readonly List<Contact> contacts = [];

    /// <summary>Creates a ball that lies still at the middle of the world.</summary>
    /// <param name="radius">The distance from the center to the surface.</param>
    /// <param name="highestSpeed">
    /// The ball never gets faster than this, in units per second. A higher limit does no harm, but a very fast ball takes more
    /// time to calculate.
    /// </param>
    public Ball(float radius, float highestSpeed)
    {
        ThrowIfNotAboveZero(radius, nameof(radius));
        ThrowIfNotAboveZero(highestSpeed, nameof(highestSpeed));
        Radius = radius;
        HighestSpeed = highestSpeed;
    }

    public float Radius { get; }

    public float HighestSpeed { get; }

    /// <summary>Gets where the center is. <see cref="Place"/> puts the ball somewhere else.</summary>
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
        set => ExactVelocity = ToExact(value, nameof(Velocity));
    }

    /// <summary>
    /// Gets or sets how the ball spins. The direction is the axis, and the length is the angle in one second, in radians. Seen
    /// from the tip of the axis, the ball turns counterclockwise.
    /// </summary>
    public Vector3 Spin
    {
        get => ExactSpin.ToVector3();
        set => ExactSpin = ToExact(value, nameof(Spin));
    }

    /// <summary>
    /// Gets or sets how strongly something pushes the ball, such as the player. It works like gravity in this direction, and
    /// goes on until it is changed.
    /// </summary>
    public Vector3 Push
    {
        get => ExactPush.ToVector3();
        set => ExactPush = ToExact(value, nameof(Push));
    }

    /// <summary>Gets every push that surfaces gave the ball in the last step, in order.</summary>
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

    /// <summary>Puts the ball somewhere else, where it lies still. It is drawn there right away, and does not fly there.</summary>
    /// <param name="position">Where the center is. Leave some space to every surface.</param>
    public void Place(Vector3 position)
    {
        ExactPosition = ToExact(position, nameof(position));
        ExactVelocity = PreciseVector.Zero;
        ExactSpin = PreciseVector.Zero;
        ExactRotation = PreciseRotation.None;
        contacts.Clear();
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

    private static PreciseVector ToExact(Vector3 value, string name)
    {
        if (!(float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z)))
        {
            throw new ArgumentException($"{name} is {value}, but every part must be an ordinary number.", name);
        }

        return PreciseVector.From(value);
    }

    private static void ThrowIfNotAboveZero(float value, string name)
    {
        if (!(value > 0f && float.IsFinite(value)))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be an ordinary number above 0.");
        }
    }
}
