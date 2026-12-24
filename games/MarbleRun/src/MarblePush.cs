using System.Numerics;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun;

/// <summary>Turns what the player presses into the push that the marble gets.</summary>
internal static class MarblePush
{
    /// <summary>A push against the movement is up to this many times stronger, because the player then wants to brake.</summary>
    private const float StrongestBrake = 2f;

    /// <summary>Works out the push for the next step.</summary>
    /// <param name="direction">Where the player pushes on the ground. Its length is from 0 to 1.</param>
    /// <param name="velocity">How the marble moves now, as seen from the ground under it.</param>
    /// <param name="touchesGround">Whether the marble is on the ground.</param>
    /// <param name="feel">The numbers from the data file.</param>
    public static Vector3 Create(Vector3 direction, Vector3 velocity, bool touchesGround, FeelFile feel)
    {
        float length = direction.Length();

        if (length == 0f)
        {
            return Vector3.Zero;
        }

        float speedAlongPush = Vector3.Dot(velocity, direction) / length;
        float share = Math.Clamp(1f - (speedAlongPush / feel.FastestPushedSpeed), 0f, StrongestBrake);
        return direction * (feel.Push * share * (touchesGround ? 1f : feel.PushInAir));
    }
}
