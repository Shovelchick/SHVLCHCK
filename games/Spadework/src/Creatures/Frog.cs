using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>Sits, crouches and hops. It tries every hop in its mind first, so it never hops into a wall or a pit.</summary>
internal sealed class Frog : Creature
{
    private readonly FrogRules rules;
    private readonly float hopSpeedUp;
    private readonly float hopDistancePerStep;
    private readonly int stepsSitting;
    private readonly int stepsCrouching;

    /// <summary>What hops in its mind. One for all hops makes no garbage.</summary>
    private readonly TileBox imagined;

    private int hopsInThisDirection;
    private bool hopsForward;

    /// <inheritdoc cref="Creature(CreatureKind, CreatureRules, CreatureKindRules, TileMap, Vector2, int)"/>
    public Frog(CreatureRules rules, TileMap map, Vector2 feet, int stepsPerSecond)
        : base(CreatureKind.Frog, rules, rules.Frog, map, feet, stepsPerSecond)
    {
        this.rules = rules.Frog;
        imagined = new TileBox(map, this.rules.Size.TilesWide, this.rules.Size.TilesHigh, feet);
        hopSpeedUp = MathF.Sqrt(2f * rules.Falling.TilesPerSecondSquared * this.rules.HopTilesHigh);
        float hopSeconds = 2f * hopSpeedUp / rules.Falling.TilesPerSecondSquared;
        hopDistancePerStep = this.rules.HopTilesFar / hopSeconds / stepsPerSecond;
        stepsSitting = CountSteps(this.rules.SecondsSitting);
        stepsCrouching = CountSteps(this.rules.SecondsCrouching);
        Begin(CreatureAction.Sit);
    }

    protected override void Live()
    {
        if (Action is CreatureAction.Rise or CreatureAction.Fall)
        {
            Hop();
        }
        else if (!RiseOrFall(Box))
        {
            // The earth below it is gone.
            hopsForward = false;
            Begin(CreatureAction.Fall);
        }
        else if (Action == CreatureAction.Turn)
        {
            if (GoOnTurning())
            {
                Begin(CreatureAction.Crouch);
            }
        }
        else if (Action == CreatureAction.Crouch)
        {
            if (StepsInAction >= stepsCrouching)
            {
                TakeOff();
            }
        }
        else if (StepsInAction >= stepsSitting)
        {
            ChooseDirection();
        }
    }

    private void ChooseDirection()
    {
        bool wantsToTurn = hopsInThisDirection >= rules.HopsOneWay || !CanHop(Direction);

        if (wantsToTurn && CanHop(-Direction))
        {
            hopsInThisDirection = 0;
            Begin(CreatureAction.Turn);
        }
        else
        {
            Begin(CreatureAction.Crouch);
        }
    }

    private void TakeOff()
    {
        // Without room on either side it hops on the spot.
        hopsForward = CanHop(Direction);
        hopsInThisDirection++;
        SpeedUp = hopSpeedUp;
        Begin(CreatureAction.Rise);
    }

    private void Hop()
    {
        if (hopsForward)
        {
            Box.MoveSideways(Direction * hopDistancePerStep, staysOnGround: false);
        }

        if (RiseOrFall(Box))
        {
            Begin(CreatureAction.Land);
        }
        else if (Action == CreatureAction.Rise && SpeedUp <= 0f)
        {
            Begin(CreatureAction.Fall);
        }
    }

    /// <summary>Tries a hop without moving the frog.</summary>
    private bool CanHop(int direction)
    {
        imagined.Place(Feet);
        float lowest = Feet.Y - rules.HopTilesHigh;
        float realSpeed = SpeedUp;
        SpeedUp = hopSpeedUp;
        bool canGoOn = true;
        bool isDown = false;

        while (canGoOn && !isDown)
        {
            canGoOn = imagined.MoveSideways(direction * hopDistancePerStep, staysOnGround: false);
            isDown = RiseOrFall(imagined);
            canGoOn &= imagined.BottomCenter.Y >= lowest;
        }

        SpeedUp = realSpeed;
        return canGoOn;
    }
}
