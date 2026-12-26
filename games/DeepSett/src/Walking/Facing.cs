using System.Numerics;

namespace Shvlchck.Games.DeepSett.Walking;

/// <summary>The side that somebody is seen from. Someone who walks up shows the back.</summary>
internal enum Facing
{
    Down,
    Up,
    Left,
    Right,
}

internal static class FacingDirections
{
    /// <summary>Gives the way over the ground to a side, one tile long. Y points up.</summary>
    public static Vector2 GetDirection(this Facing facing)
    {
        return facing switch
        {
            Facing.Up => new Vector2(0f, 1f),
            Facing.Left => new Vector2(-1f, 0f),
            Facing.Right => new Vector2(1f, 0f),
            _ => new Vector2(0f, -1f),
        };
    }
}
