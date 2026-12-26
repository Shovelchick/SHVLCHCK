using System.Numerics;

namespace Shvlchck.Games.Starter;

/// <summary>
/// The rules of one round: the player steers a thing around a field until the time is up. It needs no window, and never
/// draws. Put the rules of your own game here.
/// </summary>
internal sealed class Match(RulesFile rules)
{
    /// <summary>The middle of the thing. The middle of the field is 0,0.</summary>
    public Vector2 Position { get; private set; }

    /// <summary>Where it was before the last step, for smooth drawing.</summary>
    public Vector2 PreviousPosition { get; private set; }

    public float SecondsLeft { get; private set; } = rules.SecondsPerRound;

    /// <summary>How often the thing has run into an edge of the field.</summary>
    public int Bumps { get; private set; }

    /// <summary>True when it ran into an edge in the last step.</summary>
    public bool HasBumped { get; private set; }

    public bool IsOver => SecondsLeft <= 0f;

    /// <summary>How far from the middle of the field the middle of the thing can be.</summary>
    private Vector2 Farthest => (new Vector2(rules.FieldWidth, rules.FieldHeight) - new Vector2(rules.PlayerSize)) / 2f;

    /// <summary>Plays one step. After the round nothing moves any more.</summary>
    /// <param name="direction">Where the player steers. Each part is from -1 to 1, and Y points up.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(Vector2 direction, float seconds)
    {
        HasBumped = false;

        // This must happen in every step. Without it, a thing that stands still would tremble in the picture.
        PreviousPosition = Position;

        if (IsOver)
        {
            return;
        }

        Move(direction, seconds);
        SecondsLeft = MathF.Max(SecondsLeft - seconds, 0f);
    }

    private void Move(Vector2 direction, float seconds)
    {
        // Two keys at once would be faster than one.
        Vector2 steering = direction.Length() > 1f ? Vector2.Normalize(direction) : direction;
        (bool wasAtSide, bool wasAtTopOrBottom) = FindTouchedEdges();

        Position = Vector2.Clamp(Position + (steering * rules.PlayerSpeed * seconds), -Farthest, Farthest);

        // Only reaching an edge is a bump, not sliding along it.
        (bool isAtSide, bool isAtTopOrBottom) = FindTouchedEdges();
        HasBumped = (isAtSide && !wasAtSide) || (isAtTopOrBottom && !wasAtTopOrBottom);

        if (HasBumped)
        {
            Bumps++;
        }
    }

    private (bool Side, bool TopOrBottom) FindTouchedEdges()
    {
        return (MathF.Abs(Position.X) >= Farthest.X, MathF.Abs(Position.Y) >= Farthest.Y);
    }
}
