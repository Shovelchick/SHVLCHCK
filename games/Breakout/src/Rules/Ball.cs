using System.Numerics;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>The ball.</summary>
internal sealed class Ball
{
    /// <summary>The middle of the ball.</summary>
    public Vector2 Position { get; set; }

    /// <summary>Where it was before the last step, for smooth drawing.</summary>
    public Vector2 PreviousPosition { get; private set; }

    /// <summary>Where it goes, with a length of 1.</summary>
    /// <remarks>Walls and bricks only change its signs. The ball can therefore never end up moving almost level forever.</remarks>
    public Vector2 Direction { get; private set; } = Vector2.UnitY;

    public float Speed { get; set; }

    public void BeginStep()
    {
        PreviousPosition = Position;
    }

    /// <summary>Puts the ball somewhere else, without drawing a movement to there.</summary>
    public void Place(Vector2 position)
    {
        Position = position;
        PreviousPosition = position;
    }

    /// <summary>Sends the ball upward.</summary>
    /// <param name="slope">How far it moves sideways while it moves up by 1. Below 0 is to the left.</param>
    public void SendUp(float slope)
    {
        // Written out, because a square root and a division give the same result on every computer.
        float length = MathF.Sqrt((slope * slope) + 1f);
        Direction = new Vector2(slope / length, 1f / length);
    }

    public void Turn(Bounce bounce)
    {
        Direction = bounce == Bounce.Sideways
            ? new Vector2(-Direction.X, Direction.Y)
            : new Vector2(Direction.X, -Direction.Y);
    }
}
