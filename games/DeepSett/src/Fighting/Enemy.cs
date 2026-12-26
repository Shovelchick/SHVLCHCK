using System.Numerics;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>
/// One enemy: it strolls around its home, notices the hero, follows her around walls, warns, attacks and rests. The kinds differ in
/// their numbers and in their attack.
/// </summary>
internal abstract class Enemy
{
    /// <summary>How much closer than it wants to wait she may come before it steps back, in tiles. Without it, it would tremble.</summary>
    private const float SlackOfWaiting = 0.75f;

    /// <summary>How much closer than it has to be it goes before it attacks, so that one step of hers does not matter.</summary>
    private const float ShareOfAttackDistance = 0.9f;

    /// <summary>It is at a place when it is as near as this, in tiles.</summary>
    private const float SmallDistance = 0.05f;

    private readonly CommonEnemyRules rules;
    private readonly WayFinder wayToHero;
    private readonly WayFinder wayHome;
    private readonly Vector2 homeFeet;

    private Push push;
    private int stepsLeft;
    private int stepsUntilAttack;
    private Vector2? strollGoal;

    /// <summary>Whether the attack has touched the hero. It does so only once, whether it hurt her or not.</summary>
    private bool hasTouchedHero;

    /// <summary>The last swing that hit it.</summary>
    private int lastSwingNumber;

    /// <param name="kind">What it is.</param>
    /// <param name="number">Its number in the area.</param>
    /// <param name="tile">The tile where it lives.</param>
    /// <param name="rules">The numbers of its kind.</param>
    /// <param name="wayToHero">The way to the hero, which all of its kind share.</param>
    /// <param name="surroundings">Where it is.</param>
    protected Enemy(
        EnemyKind kind,
        int number,
        (int Column, int Row) tile,
        CommonEnemyRules rules,
        WayFinder wayToHero,
        EnemySurroundings surroundings)
    {
        Kind = kind;
        Number = number;
        this.rules = rules;
        this.wayToHero = wayToHero;
        Surroundings = surroundings;
        homeFeet = wayToHero.GetFeetInTile(tile);
        Walker = new Walker(surroundings.Area.Map, rules.Walk, homeFeet, Times.StepsPerSecond);
        wayHome = new WayFinder(surroundings.Area.Map, rules.Walk.Box);
        wayHome.LeadTo(Box.Middle);
        HitsLeft = rules.MostHits;
        Aim = Facing.Down.GetDirection();
        stepsLeft = PickRest();
    }

    public EnemyKind Kind { get; }

    /// <summary>Gets its number in the area, which tells it apart in a report.</summary>
    public int Number { get; }

    public Walker Walker { get; }

    /// <summary>Gets the ground that it covers. The shovel must touch it to hit it.</summary>
    public GroundBox Box => GroundBox.At(Walker.Feet, rules.Walk.Box);

    public EnemyState State { get; private set; } = EnemyState.AtHome;

    /// <summary>Gets how many blows it can still take.</summary>
    public int HitsLeft { get; private set; }

    /// <summary>Gets where it looks. During a warning and an attack this is where the attack goes. It is one tile long.</summary>
    public Vector2 Aim { get; private set; }

    /// <summary>Gets how much of the warning is over, from 0 to 1. It is 0 when it does not warn.</summary>
    public float WarningProgress => State == EnemyState.Warning ? 1f - ((float)stepsLeft / StepsOfWarning) : 0f;

    /// <summary>Gets how much of the attack is over, from 0 to 1, or null when nobody can know when it ends. Only the pictures use it.</summary>
    public virtual float? AttackProgress => null;

    /// <summary>Gets how many steps are left until the attack, or null when it does not warn.</summary>
    public int? StepsUntilAttack => State == EnemyState.Warning ? stepsLeft : null;

    /// <summary>Gets how many steps ago the shovel hit it, or null when it never did.</summary>
    public int? StepsSinceHit { get; private set; }

    /// <summary>Gets how much of the time is over for which it is still there after it was beaten, from 0 to 1.</summary>
    public float BeatenProgress { get; private set; }

    /// <summary>Gets whether it is beaten and no longer there.</summary>
    public bool IsGone { get; private set; }

    public bool CanBeHit => State != EnemyState.Beaten;

    /// <summary>Gets whether it counts as one of those who attack.</summary>
    public bool IsAttackingSoonOrNow => State is EnemyState.Warning or EnemyState.Attacking;

    /// <summary>Gets whether others can push it aside. Whoever attacks must do what its warning showed.</summary>
    public bool MakesRoom => State is not (EnemyState.Warning or EnemyState.Attacking or EnemyState.Beaten);

    protected EnemySurroundings Surroundings { get; }

    protected StepTimes Times => Surroundings.Times;

    /// <summary>Gets which step of the attack this is. The first one is 1.</summary>
    protected int StepOfAttack { get; private set; }

    /// <summary>Gets whether its body hurts the hero while it attacks.</summary>
    protected abstract bool HurtsWithBody { get; }

    protected AttackRules AttackRules => rules.Attack;

    private int StepsOfWarning => Times.CountAtLeastOne(rules.Attack.SecondsOfWarning);

    /// <summary>Lives for one step.</summary>
    /// <param name="stepsUntilGone">How long somebody who is beaten is still there.</param>
    public void Step(int stepsUntilGone)
    {
        stepsUntilAttack = Math.Max(0, stepsUntilAttack - 1);
        stepsLeft = Math.Max(0, stepsLeft - 1);
        StepsSinceHit++;

        switch (State)
        {
            case EnemyState.AtHome:
                StrollAround();
                NoticeHero();
                break;

            case EnemyState.GoingHome:
                GoHome();
                NoticeHero();
                break;

            case EnemyState.Following:
                Follow();
                break;

            case EnemyState.Warning:
                Warn();
                break;

            case EnemyState.Attacking:
                GoOnAttacking();
                break;

            case EnemyState.Resting:
                Stand();
                FollowWhenOver();
                break;

            case EnemyState.Dazed:
                Walker.Glide(push.GetVelocity(StepsSinceHit ?? int.MaxValue));
                FollowWhenOver();
                break;

            case EnemyState.Beaten:
                Walker.Glide(push.GetVelocity(StepsSinceHit ?? int.MaxValue));
                BeatenProgress = stepsUntilGone == 0 ? 1f : 1f - ((float)stepsLeft / stepsUntilGone);
                IsGone = stepsLeft == 0;
                break;
        }
    }

    /// <summary>Takes a blow of the shovel. One swing hits it only once.</summary>
    /// <param name="swingNumber">The number of the swing.</param>
    /// <param name="direction">Where the blow pushes it. It is one tile long.</param>
    /// <param name="stepsUntilGone">How long somebody who is beaten is still there.</param>
    /// <returns>Whether the blow hit it.</returns>
    public bool TakeBlow(int swingNumber, Vector2 direction, int stepsUntilGone)
    {
        if (!CanBeHit || swingNumber == lastSwingNumber)
        {
            return false;
        }

        lastSwingNumber = swingNumber;
        HitsLeft--;
        StepsSinceHit = 0;

        if (HitsLeft <= 0)
        {
            push = Push.Of(rules.Hurt.KnockBack, direction, Times);
            Change(EnemyState.Beaten, stepsUntilGone);
            Note(FightEventKind.EnemyBeaten);
            return true;
        }

        if (rules.Hurt.StopsAttack || !IsAttackingSoonOrNow)
        {
            // After it ran into a wall, a hit must not wake it up.
            int stepsStillDazed = State == EnemyState.Dazed ? stepsLeft : 0;
            push = Push.Of(rules.Hurt.KnockBack, direction, Times);
            Change(EnemyState.Dazed, Math.Max(stepsStillDazed, Times.Count(rules.Hurt.SecondsDazed)));
        }

        Note(FightEventKind.EnemyHit);
        return true;
    }

    /// <summary>Hurts the hero when its attack touches her.</summary>
    /// <returns>What happened to her.</returns>
    public AttackResult TouchHero()
    {
        if (State != EnemyState.Attacking || !HurtsWithBody || hasTouchedHero
            || !Box.Grow(rules.Attack.TilesOfReach).Overlaps(Surroundings.Hero.Box))
        {
            return AttackResult.Nothing;
        }

        hasTouchedHero = true;
        Vector2 away = Ground.GetDirection(GetWayToHero(), otherwise: Aim);
        AttackResult result = Surroundings.Hero.TakeAttack(Ground.GetDirection(Aim + away, otherwise: Aim), rules.Attack.KnockBack);

        if (result == AttackResult.Hurt)
        {
            Rest();
        }

        return result;
    }

    /// <summary>Says whether an attack from here could reach the hero.</summary>
    protected abstract bool CanAttackReach();

    /// <summary>Does the first step of an attack.</summary>
    protected abstract void BeginAttack();

    /// <summary>Goes on with an attack.</summary>
    protected abstract void StepAttack();

    /// <summary>Stands still for a moment, because the attack is over.</summary>
    protected void Rest()
    {
        PickNextAttack();
        Change(EnemyState.Resting, Times.Count(rules.Attack.SecondsAfterAttack));
    }

    /// <summary>Can do nothing for a while, because it ran into a wall.</summary>
    protected void DazeByWall(float seconds)
    {
        PickNextAttack();
        push = default;
        Change(EnemyState.Dazed, Times.Count(seconds));
        Note(FightEventKind.EnemyRanIntoWall);
    }

    protected bool IsStraightWayToHeroFree()
    {
        return wayToHero.IsStraightWayFree(Walker.Feet, wayToHero.GoalFeet);
    }

    protected void Note(FightEventKind kind)
    {
        Surroundings.Events.Add(kind, Walker.Feet, Number);
    }

    private void Change(EnemyState state, int steps)
    {
        State = state;
        stepsLeft = steps;
    }

    private Vector2 GetWayToHero()
    {
        return Surroundings.Hero.Box.Middle - Box.Middle;
    }

    private void Stand()
    {
        Walker.StepWithoutTurning(Vector2.Zero, speedShare: 0f);
    }

    /// <summary>Goes to a place that can be reached in a straight line, and looks there.</summary>
    private void GoStraightTo(Vector2 feet, bool isSlow)
    {
        Aim = Ground.GetDirection(feet - Walker.Feet, otherwise: Aim);
        Walker.StepTo(feet, isSlow);
    }

    private bool IsAt(Vector2 feet)
    {
        return Ground.GetLength(feet - Walker.Feet) < SmallDistance;
    }

    private int PickRest()
    {
        return Times.Pick(rules.Stroll.SecondsOfRest, Surroundings.Random);
    }

    private void PickNextAttack()
    {
        stepsUntilAttack = Times.Count(rules.Attack.SecondsAfterAttack) + Times.Pick(rules.Attack.SecondsUntilNext, Surroundings.Random);
    }

    private void StrollAround()
    {
        if (strollGoal is Vector2 goal)
        {
            Vector2 before = Walker.Feet;
            GoStraightTo(goal, isSlow: true);

            // Another enemy can stand in the way.
            if (IsAt(goal) || Walker.Feet == before)
            {
                strollGoal = null;
                stepsLeft = PickRest();
            }

            return;
        }

        Stand();

        if (stepsLeft == 0)
        {
            strollGoal = PickStrollGoal();
            stepsLeft = PickRest();
        }
    }

    /// <summary>Picks a place around its home, or none when a wall is on the way there.</summary>
    private Vector2? PickStrollGoal()
    {
        Vector2 aside = new(Surroundings.Random.NextFloat(-1f, 1f), Surroundings.Random.NextFloat(-1f, 1f));
        Vector2 goal = homeFeet + (aside * rules.Stroll.Tiles);
        return wayHome.IsStraightWayFree(Walker.Feet, goal) ? goal : null;
    }

    private void NoticeHero()
    {
        if (Surroundings.Hero.Action != HeroAction.Beaten
            && Ground.GetLength(GetWayToHero()) <= rules.NoticesWithinTiles
            && Surroundings.Area.IsSightFree(Box.Middle, Surroundings.Hero.Box.Middle))
        {
            strollGoal = null;
            stepsUntilAttack = Math.Max(stepsUntilAttack, Times.Count(rules.Attack.SecondsUntilNext.Least));
            Change(EnemyState.Following, 0);
            Note(FightEventKind.EnemyNoticed);
        }
    }

    private void GoHome()
    {
        if (IsAt(homeFeet) || wayHome.FindNextFeet(Walker.Feet) is not Vector2 next)
        {
            Change(EnemyState.AtHome, PickRest());
            return;
        }

        GoStraightTo(next, isSlow: false);
    }

    private void Follow()
    {
        float distance = Ground.GetLength(GetWayToHero());

        if (Surroundings.Hero.Action == HeroAction.Beaten || distance > rules.GivesUpBeyondTiles)
        {
            Change(EnemyState.GoingHome, 0);
            Note(FightEventKind.EnemyGaveUp);
            return;
        }

        wayToHero.LeadTo(Surroundings.Hero.Box.Middle);
        bool wantsToAttack = stepsUntilAttack == 0 && Surroundings.IsAttackAllowed;

        if (wantsToAttack && distance <= rules.Attack.StartsWithinTiles && CanAttackReach())
        {
            Aim = Ground.GetDirection(GetWayToHero(), otherwise: Aim);
            Change(EnemyState.Warning, StepsOfWarning);
            Note(FightEventKind.EnemyWarned);
            Stand();
            return;
        }

        KeepDistance(distance, wantsToAttack ? rules.Attack.StartsWithinTiles * ShareOfAttackDistance : rules.WaitsAtTiles);
    }

    private void KeepDistance(float distance, float wanted)
    {
        if ((distance > wanted || !CanAttackReach()) && wayToHero.FindNextFeet(Walker.Feet) is Vector2 next && !IsAt(next))
        {
            GoStraightTo(next, isSlow: false);
        }
        else if (distance < rules.WaitsAtTiles - SlackOfWaiting)
        {
            StepBack();
        }
        else
        {
            Stand();
        }

        // It keeps looking at her, also when it goes around a wall or steps back.
        Aim = Ground.GetDirection(GetWayToHero(), otherwise: Aim);
    }

    private void StepBack()
    {
        Walker.Step(-Ground.GetDirection(GetWayToHero(), otherwise: Aim));
    }

    private void Warn()
    {
        if (Surroundings.Hero.Action == HeroAction.Beaten)
        {
            Change(EnemyState.Following, 0);
            return;
        }

        Stand();

        if (stepsLeft >= Times.Count(rules.Attack.SecondsWithoutAiming))
        {
            Aim = Ground.GetDirection(GetWayToHero(), otherwise: Aim);
        }

        if (stepsLeft == 0)
        {
            Change(EnemyState.Attacking, 0);
            StepOfAttack = 1;
            hasTouchedHero = false;
            Note(FightEventKind.EnemyAttacked);
            BeginAttack();
        }
    }

    private void GoOnAttacking()
    {
        StepOfAttack++;
        StepAttack();
    }

    private void FollowWhenOver()
    {
        if (stepsLeft == 0)
        {
            Change(EnemyState.Following, 0);
        }
    }
}
