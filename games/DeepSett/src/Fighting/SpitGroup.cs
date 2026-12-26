using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>Something that a toad spat. It flies straight ahead.</summary>
/// <param name="Toad">The number of the toad.</param>
/// <param name="Place">Its middle on the ground, in tiles. The picture is higher.</param>
/// <param name="PreviousPlace">Where it was before the last step, for smooth drawing.</param>
/// <param name="Direction">Where it flies. It is one tile long.</param>
/// <param name="StepsLeft">How many steps it still flies.</param>
/// <param name="HasTouchedHero">Whether it has touched the hero. It does so only once, whether it hurt her or not.</param>
internal readonly record struct Spit(
    int Toad, Vector2 Place, Vector2 PreviousPlace, Vector2 Direction, int StepsLeft, bool HasTouchedHero);

/// <summary>Everything that toads have spat and that still flies.</summary>
/// <param name="rules">How it flies.</param>
/// <param name="area">The area. Whatever is higher than the ground stops it.</param>
/// <param name="times">How many steps make one second.</param>
/// <param name="events">Where to note what happens.</param>
internal sealed class SpitGroup(ToadRules rules, Area area, StepTimes times, FightEvents events)
{
    private readonly List<Spit> spits = [];

    public IReadOnlyList<Spit> All => spits;

    /// <summary>Gives the ground that it covers. It must touch the hero's box to hurt her.</summary>
    public GroundBox GetBox(in Spit spit)
    {
        return GroundBox.Around(spit.Place, rules.SpitSize);
    }

    public void Add(int toad, Vector2 place, Vector2 direction)
    {
        int steps = times.CountAtLeastOne(rules.TilesOfSpit / rules.TilesPerSecondOfSpit);
        spits.Add(new Spit(toad, place, place, direction, steps, HasTouchedHero: false));
    }

    /// <summary>Lets everything fly on, and removes what hits a wall or comes to its end.</summary>
    public void Step()
    {
        float tilesInOneStep = rules.TilesPerSecondOfSpit / times.StepsPerSecond;

        for (int index = spits.Count - 1; index >= 0; index--)
        {
            Spit spit = spits[index];
            spit = spit with
            {
                PreviousPlace = spit.Place,
                Place = spit.Place + (spit.Direction * tilesInOneStep),
                StepsLeft = spit.StepsLeft - 1,
            };
            spits[index] = spit;

            if (spit.StepsLeft < 0 || area.IsHighAnywhere(GetBox(spit)))
            {
                Remove(index, FightEventKind.SpitBurst);
            }
        }
    }

    /// <summary>Hurts the hero with whatever touches her.</summary>
    /// <returns>Whether something hurt her.</returns>
    public bool TouchHero(Hero hero)
    {
        bool isHurt = false;

        for (int index = spits.Count - 1; index >= 0; index--)
        {
            Spit spit = spits[index];

            if (spit.HasTouchedHero || !GetBox(spit).Grow(rules.Common.Attack.TilesOfReach).Overlaps(hero.Box))
            {
                continue;
            }

            if (hero.TakeAttack(spit.Direction, rules.Common.Attack.KnockBack) == AttackResult.Hurt)
            {
                isHurt = true;
                Remove(index, FightEventKind.SpitBurst);
            }
            else
            {
                spits[index] = spit with { HasTouchedHero = true };
            }
        }

        return isHurt;
    }

    /// <summary>Removes whatever the blade touches.</summary>
    public void SweepAway(in SwingArea blade)
    {
        for (int index = spits.Count - 1; index >= 0; index--)
        {
            if (blade.FindHit(GetBox(spits[index])) is not null)
            {
                Remove(index, FightEventKind.SpitSweptAway);
            }
        }
    }

    private void Remove(int index, FightEventKind how)
    {
        events.Add(how, spits[index].Place, spits[index].Toad);
        spits.RemoveAt(index);
    }
}
