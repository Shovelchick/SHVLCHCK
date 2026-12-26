using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>The numbers that decide how a fight goes.</summary>
/// <param name="Walk">How the hero walks.</param>
/// <param name="Fight">How she fights.</param>
/// <param name="Enemies">How the enemies behave.</param>
internal sealed record RunRules(WalkFeel Walk, FightRules Fight, EnemyRules Enemies);

/// <summary>
/// The hero and the enemies in an area, from the start until she is beaten, and then again. It knows nothing about keys and pictures,
/// and the same random numbers and inputs always give the same run.
/// </summary>
internal sealed class AreaRun
{
    private readonly RunRules rules;
    private readonly RandomNumbers random;
    private readonly StepTimes times;
    private int stepsOfImpactLeft;

    /// <param name="area">The area.</param>
    /// <param name="rules">The numbers.</param>
    /// <param name="random">The random numbers of the game.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="feet">Where she begins, or null for the start of the area.</param>
    public AreaRun(Area area, RunRules rules, RandomNumbers random, int stepsPerSecond, Vector2? feet = null)
    {
        Area = area;
        this.rules = rules;
        this.random = random;
        times = new StepTimes(stepsPerSecond);
        Begin(feet ?? area.Start);
    }

    public Area Area { get; }

    public Hero Hero { get; private set; }

    public EnemyGroup Enemies { get; private set; }

    public SpitGroup Spits { get; private set; }

    /// <summary>Gets what happened. It goes on when the area starts again.</summary>
    public FightEvents Events { get; } = new();

    /// <summary>Gets how many times she was beaten.</summary>
    public int BeatenCount { get; private set; }

    /// <summary>Gets whether everything stood still in the last step, because a blow had landed.</summary>
    public bool StoodStill { get; private set; }

    /// <summary>Gets whether the area started again in the last step.</summary>
    public bool HasStartedAgain { get; private set; }

    /// <summary>Plays one step.</summary>
    public void Step(in HeroInput input)
    {
        Events.BeginStep();
        HasStartedAgain = false;
        StoodStill = stepsOfImpactLeft > 0;

        if (StoodStill)
        {
            stepsOfImpactLeft--;
            Hero.Remember(input);
            return;
        }

        if (Hero.IsBeatenForGood)
        {
            StartAgain();
            return;
        }

        Hero.Step(input);
        bool hasBlowLanded = UseBlade();
        Enemies.Step();
        Spits.Step();
        hasBlowLanded |= Enemies.TouchHero();
        hasBlowLanded |= Spits.TouchHero(Hero);

        if (hasBlowLanded)
        {
            stepsOfImpactLeft = times.Count(rules.Fight.SecondsOfImpact);
        }
    }

    private bool UseBlade()
    {
        if (!Hero.IsBladeHitting)
        {
            return false;
        }

        Spits.SweepAway(Hero.SwingArea);
        return Enemies.TakeBlows(Hero);
    }

    private void StartAgain()
    {
        BeatenCount++;
        HasStartedAgain = true;
        Begin(Area.Start);
        Events.Add(FightEventKind.StartedAgain, Hero.Feet);
    }

    [MemberNotNull(nameof(Hero), nameof(Enemies), nameof(Spits))]
    private void Begin(Vector2 feet)
    {
        stepsOfImpactLeft = 0;
        Hero = new Hero(Area.Map, rules.Walk, rules.Fight, feet, times, Events);
        Spits = new SpitGroup(rules.Enemies.Toad, Area, times, Events);
        Enemies = new EnemyGroup(rules.Enemies, new EnemySurroundings(Area, Hero, Spits, random, Events, times));
    }
}
