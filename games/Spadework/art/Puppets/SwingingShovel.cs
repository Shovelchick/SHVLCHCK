using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>Lets the shovel swing around the hand, because it is heavy.</summary>
/// <param name="part">How it swings.</param>
/// <param name="angle">Its angle at the start, in degrees.</param>
/// <param name="hand">The place of the hand at the start.</param>
internal sealed class SwingingShovel(ShovelPart part, float angle, Vector2 hand)
{
    private const int MovesPerPicture = 6;

    private float turnSpeed;
    private float handSpeedUp;

    /// <summary>Gets the angle, in degrees.</summary>
    public float Angle { get; private set; } = angle;

    /// <summary>Moves on by one picture.</summary>
    /// <param name="wantedAngle">The angle that the pose gives it.</param>
    /// <param name="newHand">Where the hand is now.</param>
    /// <param name="seconds">How long the picture is shown.</param>
    public void Move(float wantedAngle, Vector2 newHand, float seconds)
    {
        float newHandSpeedUp = (newHand.Y - hand.Y) / seconds;

        // The blade stays where it is when the hand is pulled up, so it turns down around the hand.
        turnSpeed -= (newHandSpeedUp - handSpeedUp) * part.Weight * Skeleton.Cos(Angle);
        handSpeedUp = newHandSpeedUp;
        hand = newHand;

        float strength = MathF.Tau * part.SwingsPerSecond;
        float moveSeconds = seconds / MovesPerPicture;

        for (int move = 0; move < MovesPerPicture; move++)
        {
            float push = ((wantedAngle - Angle) * strength * strength) - (turnSpeed * 2f * part.SwingDamping * strength);
            turnSpeed += push * moveSeconds;
            Angle += turnSpeed * moveSeconds;
        }
    }

    /// <summary>Turns left and right around, for a picture that is mirrored from now on.</summary>
    public void Mirror()
    {
        Angle = 180f - Angle;
        turnSpeed = -turnSpeed;
        hand.X = -hand.X;
    }
}
