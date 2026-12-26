using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>An angle of the shovel that swings around the wanted one, because the shovel is heavy.</summary>
/// <param name="part">How it swings.</param>
/// <param name="angle">The angle at the start, in degrees.</param>
internal sealed class SwingingAngle(ShovelPart part, float angle)
{
    private const int MovesPerPicture = 6;

    private float turnSpeed;

    /// <summary>Gets the angle, in degrees.</summary>
    public float Angle { get; private set; } = angle;

    /// <summary>Gives it a sudden push.</summary>
    /// <param name="degreesPerSecond">How much faster it turns from now on.</param>
    public void Push(float degreesPerSecond)
    {
        turnSpeed += degreesPerSecond;
    }

    /// <summary>Moves on by one picture.</summary>
    /// <param name="wantedAngle">The angle that the pose gives it.</param>
    /// <param name="seconds">How long the picture is shown.</param>
    public void Move(float wantedAngle, float seconds)
    {
        float strength = MathF.Tau * part.SwingsPerSecond;
        float moveSeconds = seconds / MovesPerPicture;

        for (int move = 0; move < MovesPerPicture; move++)
        {
            float push = ((wantedAngle - Angle) * strength * strength) - (turnSpeed * 2f * part.SwingDamping * strength);
            turnSpeed += push * moveSeconds;
            Angle += turnSpeed * moveSeconds;
        }
    }
}
