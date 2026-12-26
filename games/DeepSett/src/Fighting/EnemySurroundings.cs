using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>What an enemy can see and do something to.</summary>
/// <param name="area">The area.</param>
/// <param name="hero">The hero.</param>
/// <param name="spits">What toads have spat.</param>
/// <param name="random">The random numbers of the game.</param>
/// <param name="events">Where to note what happens.</param>
/// <param name="times">How many steps make one second.</param>
internal sealed class EnemySurroundings(
    Area area, Hero hero, SpitGroup spits, RandomNumbers random, FightEvents events, StepTimes times)
{
    public Area Area { get; } = area;

    public Hero Hero { get; } = hero;

    public SpitGroup Spits { get; } = spits;

    public RandomNumbers Random { get; } = random;

    public FightEvents Events { get; } = events;

    public StepTimes Times { get; } = times;

    /// <summary>Gets or sets whether one more enemy may begin to attack.</summary>
    public bool IsAttackAllowed { get; set; }
}
