using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>One brick in a level.</summary>
internal sealed class Brick(BrickType type, Box box)
{
    public BrickType Type { get; } = type;

    public Box Box { get; } = box;

    public int HitsLeft { get; private set; } = type.Hits;

    public bool IsBroken => HitsLeft == 0;

    public void Hit()
    {
        HitsLeft--;
    }
}
