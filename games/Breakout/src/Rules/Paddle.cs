using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>What the player moves.</summary>
internal sealed class Paddle(Field playingField, RulesFile rules)
{
    private float? targetX;

    /// <summary>The middle of the paddle.</summary>
    public float X { get; private set; }

    /// <summary>Where it was before the last step, for smooth drawing.</summary>
    public float PreviousX { get; private set; }

    public float Width => rules.PaddleWidth;

    public Box Box => new(
        X - (Width / 2f),
        playingField.PaddleY - (playingField.PaddleThickness / 2f),
        X + (Width / 2f),
        playingField.PaddleY + (playingField.PaddleThickness / 2f));

    /// <summary>Moves with the keys, or else toward the last place of the mouse.</summary>
    public void Step(PlayerMove move, float seconds)
    {
        PreviousX = X;

        if (move.Direction != 0f)
        {
            targetX = null;
            X = KeepInside(X + (Math.Clamp(move.Direction, -1f, 1f) * rules.PaddleSpeed * seconds));
            return;
        }

        targetX = move.TargetX ?? targetX;

        if (targetX is float target)
        {
            float farthest = rules.PaddleMouseSpeed * seconds;
            X = KeepInside(X + Math.Clamp(target - X, -farthest, farthest));
        }
    }

    private float KeepInside(float x)
    {
        return Math.Clamp(x, playingField.Left + (Width / 2f), playingField.Right - (Width / 2f));
    }
}
