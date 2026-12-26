using System.Numerics;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>Something that lives in a level. Touching it hurts, and jumping on it removes it.</summary>
internal abstract class Creature
{
    private readonly CreatureRules rules;
    private readonly TouchSize size;
    private readonly int stepsToTurn;
    private readonly int stepsSquashed;

    /// <param name="kind">What it is.</param>
    /// <param name="rules">How all creatures move.</param>
    /// <param name="ownRules">How this kind moves.</param>
    /// <param name="map">The map.</param>
    /// <param name="feet">Where it is at first.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    protected Creature(
        CreatureKind kind, CreatureRules rules, CreatureKindRules ownRules, TileMap map, Vector2 feet, int stepsPerSecond)
    {
        this.rules = rules;
        size = ownRules.Size;
        Kind = kind;
        StepsPerSecond = stepsPerSecond;
        Box = new TileBox(map, size.TilesWide, size.TilesHigh, feet);
        PreviousFeet = feet;
        stepsToTurn = CountSteps(ownRules.SecondsToTurn);
        stepsSquashed = CountSteps(rules.SecondsSquashed);
    }

    public CreatureKind Kind { get; }

    /// <summary>Gets the middle of its lower side, in tiles.</summary>
    public Vector2 Feet => Box.BottomCenter;

    /// <summary>Gets where that was before the last step, for smooth drawing.</summary>
    public Vector2 PreviousFeet { get; private set; }

    /// <summary>Gets how far the last step went to the side, in tiles.</summary>
    public float WalkedDistance => Feet.X - PreviousFeet.X;

    /// <summary>Gets which way it looks. At first every creature looks to the left, where the hero usually comes from.</summary>
    public bool FacesRight { get; protected set; }

    public CreatureAction Action { get; private set; }

    /// <summary>Gets whether it still does harm.</summary>
    public bool IsAlive => Action != CreatureAction.Squashed;

    /// <summary>Gets whether nothing is left to see of it.</summary>
    public bool IsGone { get; private set; }

    /// <summary>Gets where it can be touched.</summary>
    public TouchArea Area => TouchArea.At(Feet, size);

    protected TileBox Box { get; }

    protected int StepsPerSecond { get; }

    /// <summary>Gets how many steps ago the action began.</summary>
    protected int StepsInAction { get; private set; }

    /// <summary>Gets how fast it moves up, in tiles per second. Below 0 it falls.</summary>
    protected float SpeedUp { get; set; }

    /// <summary>Gets -1 for the left and 1 for the right.</summary>
    protected int Direction => FacesRight ? 1 : -1;

    /// <summary>Goes on by one step.</summary>
    public void Step()
    {
        PreviousFeet = Feet;
        StepsInAction++;

        if (IsAlive)
        {
            Live();
        }
        else
        {
            RiseOrFall(Box);
        }

        bool isOutOfLevel = Feet.Y < -size.TilesHigh;
        IsGone |= isOutOfLevel || (!IsAlive && StepsInAction >= stepsSquashed);
    }

    /// <summary>Ends its life, because the hero jumped on it.</summary>
    public void Squash()
    {
        SpeedUp = 0f;
        Begin(CreatureAction.Squashed);
    }

    /// <summary>Does what this kind of creature does in a step.</summary>
    protected abstract void Live();

    protected void Begin(CreatureAction action)
    {
        Action = action;
        StepsInAction = 0;
    }

    /// <summary>Goes on with turning around. In the middle of it, the creature begins to look the other way.</summary>
    /// <returns>Whether it is done.</returns>
    protected bool GoOnTurning()
    {
        if (StepsInAction == Math.Max(1, stepsToTurn / 2))
        {
            FacesRight = !FacesRight;
        }

        return StepsInAction >= Math.Max(1, stepsToTurn);
    }

    protected int CountSteps(float seconds)
    {
        return (int)MathF.Round(seconds * StepsPerSecond);
    }

    /// <summary>Moves a box up or down with the speed that the creature has, and changes the speed as falling does.</summary>
    /// <returns>Whether the box came down on the ground, or stood there already.</returns>
    protected bool RiseOrFall(TileBox box)
    {
        float distance = SpeedUp / StepsPerSecond;
        SpeedUp = Math.Max(SpeedUp - (rules.Falling.TilesPerSecondSquared / StepsPerSecond), -rules.Falling.MostTilesPerSecond);

        if (distance > 0f)
        {
            SpeedUp = box.MoveUp(distance) ? SpeedUp : 0f;
            return false;
        }

        if (box.IsOnGround || !box.MoveDown(-distance))
        {
            SpeedUp = 0f;
            return true;
        }

        return false;
    }
}
