using System.Numerics;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The hero: she walks, swings her shovel, rolls, and can be hurt and beaten. It knows nothing about keys and pictures.</summary>
internal sealed class Hero
{
    private readonly FightRules rules;
    private readonly BoxSize boxSize;
    private readonly FightEvents events;
    private readonly StepTimes times;

    private int actionCount;

    /// <summary>Which step of the action this is. The first one is 1.</summary>
    private int stepOfAction;

    /// <summary>The way of a roll, or of being knocked back.</summary>
    private Push push;

    private int stepsUntilRoll;

    /// <summary>For how many steps a press of a button still counts.</summary>
    private int swingRememberedFor;
    private int rollRememberedFor;

    /// <param name="map">The map. It must be closed on all sides.</param>
    /// <param name="walk">How she walks.</param>
    /// <param name="rules">How she fights.</param>
    /// <param name="feet">Where her feet are at first.</param>
    /// <param name="times">How many steps make one second.</param>
    /// <param name="events">Where to note what happens.</param>
    public Hero(TileMap map, WalkFeel walk, FightRules rules, Vector2 feet, StepTimes times, FightEvents events)
    {
        this.rules = rules;
        this.times = times;
        this.events = events;
        boxSize = walk.Box;
        Walker = new Walker(map, walk, feet, times.StepsPerSecond);
        HitsLeft = rules.MostHits;
    }

    /// <summary>Gets where she is, how fast she goes and to which side she looks.</summary>
    public Walker Walker { get; }

    public Vector2 Feet => Walker.Feet;

    /// <summary>Gets the ground that she covers. An attack must touch it to hurt her.</summary>
    public GroundBox Box => GroundBox.At(Walker.Feet, boxSize);

    public HeroAction Action { get; private set; }

    /// <summary>Gets how many hits she can still take.</summary>
    public int HitsLeft { get; private set; }

    /// <summary>Gets for how many steps nothing can hurt her again after a hit. She blinks meanwhile.</summary>
    public int SafeStepsLeft { get; private set; }

    /// <summary>Gets whether she is in the part of a roll in which nothing hurts.</summary>
    public bool IsDodging => Action == HeroAction.Roll && stepOfAction <= times.Count(rules.Roll.SecondsSafe);

    public bool CanBeHurt => SafeStepsLeft == 0 && !IsDodging && Action != HeroAction.Beaten;

    /// <summary>Gets the number of the last swing. An enemy keeps it, so that no swing hits the same one twice.</summary>
    public int SwingNumber { get; private set; }

    /// <summary>Gets the ground that a swing hits from where she stands now.</summary>
    public SwingArea SwingArea => new(Box.Middle, Walker.Facing.GetDirection(), rules.Swing.TilesOfReach, rules.Swing.TilesBehind);

    /// <summary>Gets whether the blade hits in this step.</summary>
    public bool IsBladeHitting => Action == HeroAction.Swing && Moment.Part == ActionPart.Main;

    /// <summary>Gets whether she has been lying on the ground long enough, so that the area can start again.</summary>
    public bool IsBeatenForGood => Action == HeroAction.Beaten && stepOfAction > times.CountAtLeastOne(rules.SecondsBeaten);

    /// <summary>Gets where she is in her action.</summary>
    public ActionMoment Moment
    {
        get
        {
            return Action switch
            {
                HeroAction.Swing => GetSwingMoment(),
                HeroAction.Roll => CreateMoment(ActionPart.Main, stepOfAction, push.Steps),
                HeroAction.Hurt => CreateMoment(ActionPart.Main, stepOfAction, StepsWithoutControl),
                HeroAction.Beaten => CreateMoment(ActionPart.Main, stepOfAction, times.CountAtLeastOne(rules.SecondsBeaten)),
                _ => new ActionMoment(HeroAction.Walk, actionCount, ActionPart.Main, 0f),
            };
        }
    }

    private int StepsBeforeHit => times.Count(rules.Swing.SecondsBeforeHit);

    private int StepsOfHit => times.CountAtLeastOne(rules.Swing.SecondsOfHit);

    private int StepsAfterHit => times.Count(rules.Swing.SecondsAfterHit);

    private int StepsWithoutControl => times.CountAtLeastOne(rules.Hurt.SecondsWithoutControl);

    /// <summary>Notes which buttons went down, so that a press that comes a little too early still counts.</summary>
    public void Remember(in HeroInput input)
    {
        // The press counts in this step too, even when nothing is remembered.
        int steps = times.Count(rules.SecondsRemembered) + 1;
        swingRememberedFor = input.IsSwingPressed ? steps : swingRememberedFor;
        rollRememberedFor = input.IsRollPressed ? steps : rollRememberedFor;
    }

    /// <summary>Does what the player wants for one step, as far as she can.</summary>
    public void Step(in HeroInput input)
    {
        Remember(input);
        CountOn();
        BeginWhatIsWanted(input.Steering);
        Move(input);
        swingRememberedFor = Math.Max(0, swingRememberedFor - 1);
        rollRememberedFor = Math.Max(0, rollRememberedFor - 1);
    }

    /// <summary>Takes an attack that touches her.</summary>
    /// <param name="direction">Where it pushes her. It is one tile long.</param>
    /// <param name="knockBack">How far it pushes her.</param>
    public AttackResult TakeAttack(Vector2 direction, KnockBackRules knockBack)
    {
        if (IsDodging)
        {
            events.Add(FightEventKind.AttackDodged, Feet);
            return AttackResult.Dodged;
        }

        if (!CanBeHurt)
        {
            return AttackResult.Nothing;
        }

        HitsLeft--;
        bool isLastHit = HitsLeft <= 0;
        push = Push.Of(knockBack, direction, times);
        SafeStepsLeft = times.Count(rules.Hurt.SecondsSafe);
        Begin(isLastHit ? HeroAction.Beaten : HeroAction.Hurt);
        events.Add(isLastHit ? FightEventKind.HeroBeaten : FightEventKind.HeroHurt, Feet);

        // The push begins with the next step, because this one is over.
        stepOfAction = 0;
        return AttackResult.Hurt;
    }

    private void Begin(HeroAction action)
    {
        Action = action;
        stepOfAction = 1;
        actionCount++;
        swingRememberedFor = 0;
        rollRememberedFor = 0;
    }

    private void CountOn()
    {
        SafeStepsLeft = Math.Max(0, SafeStepsLeft - 1);
        stepsUntilRoll = Math.Max(0, stepsUntilRoll - 1);
        stepOfAction++;

        if (Action is not (HeroAction.Walk or HeroAction.Beaten) && stepOfAction > CountStepsOfAction())
        {
            EndAction();
        }
    }

    private int CountStepsOfAction()
    {
        return Action switch
        {
            HeroAction.Swing => StepsBeforeHit + StepsOfHit + StepsAfterHit,
            HeroAction.Roll => push.Steps,
            _ => StepsWithoutControl,
        };
    }

    private void EndAction()
    {
        if (Action == HeroAction.Roll)
        {
            stepsUntilRoll = times.Count(rules.Roll.SecondsUntilNext);
        }

        Action = HeroAction.Walk;
    }

    /// <summary>Begins to roll or to swing. A roll also stops a swing, because the player wants to get away.</summary>
    private void BeginWhatIsWanted(Vector2 steering)
    {
        bool canRoll = Action is HeroAction.Walk or HeroAction.Swing && stepsUntilRoll == 0;

        if (rollRememberedFor > 0 && canRoll)
        {
            BeginRoll(steering);
        }
        else if (swingRememberedFor > 0 && Action == HeroAction.Walk)
        {
            Walker.TurnTo(steering);
            SwingNumber++;
            Begin(HeroAction.Swing);
            events.Add(FightEventKind.SwingStarted, Feet);
        }
    }

    private void BeginRoll(Vector2 steering)
    {
        Vector2 direction = Ground.GetDirection(steering, otherwise: Walker.Facing.GetDirection());
        Walker.TurnTo(direction);
        push = Push.Over(
            direction, rules.Roll.Tiles, times.CountAtLeastOne(rules.Roll.Seconds), rules.Roll.EndSpeedShare, times.StepsPerSecond);
        Begin(HeroAction.Roll);
        events.Add(FightEventKind.RollStarted, Feet);
    }

    private void Move(in HeroInput input)
    {
        switch (Action)
        {
            case HeroAction.Walk:
                Walker.Step(input.Steering, input.IsSlow);
                break;

            case HeroAction.Swing:
                Walker.StepWithoutTurning(input.Steering, rules.Swing.SpeedShare);
                break;

            default:
                Walker.Glide(push.GetVelocity(stepOfAction), helpsAroundCorners: Action == HeroAction.Roll);
                break;
        }
    }

    private ActionMoment GetSwingMoment()
    {
        if (stepOfAction <= StepsBeforeHit)
        {
            return CreateMoment(ActionPart.Before, stepOfAction, StepsBeforeHit);
        }

        int stepOfHit = stepOfAction - StepsBeforeHit;
        return stepOfHit <= StepsOfHit
            ? CreateMoment(ActionPart.Main, stepOfHit, StepsOfHit)
            : CreateMoment(ActionPart.After, stepOfHit - StepsOfHit, StepsAfterHit);
    }

    /// <param name="part">The part of the action.</param>
    /// <param name="step">Which step of the part this is. The first one is 1.</param>
    /// <param name="steps">How many steps the part has.</param>
    private ActionMoment CreateMoment(ActionPart part, int step, int steps)
    {
        return new ActionMoment(Action, actionCount, part, Math.Clamp((step - 1f) / steps, 0f, 1f));
    }
}
