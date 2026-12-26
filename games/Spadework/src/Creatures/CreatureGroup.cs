using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>All creatures of a level.</summary>
internal sealed class CreatureGroup
{
    private readonly Creature[] creatures;

    /// <param name="places">Where they are at first.</param>
    /// <param name="rules">How they move.</param>
    /// <param name="map">The map.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public CreatureGroup(IEnumerable<CreaturePlace> places, CreatureRules rules, TileMap map, int stepsPerSecond)
    {
        creatures = [.. places.Select(place => Create(place, rules, map, stepsPerSecond))];
    }

    /// <summary>Gets all of them, also those that are gone, so that each one keeps its number.</summary>
    public IReadOnlyList<Creature> All => creatures;

    /// <summary>Gets how many the hero jumped on.</summary>
    public int SquashedCount { get; private set; }

    public void Step()
    {
        foreach (Creature creature in creatures)
        {
            if (!creature.IsGone)
            {
                creature.Step();
            }
        }
    }

    public void Squash(Creature creature)
    {
        creature.Squash();
        SquashedCount++;
    }

    private static Creature Create(CreaturePlace place, CreatureRules rules, TileMap map, int stepsPerSecond)
    {
        return place.Kind switch
        {
            CreatureKind.Beetle => new Beetle(rules, map, place.Feet, stepsPerSecond),
            CreatureKind.Frog => new Frog(rules, map, place.Feet, stepsPerSecond),
            CreatureKind.Bee => new Bee(rules, map, place.Feet, stepsPerSecond),
            _ => throw new ArgumentOutOfRangeException(nameof(place), place.Kind, "There is no such creature."),
        };
    }
}
