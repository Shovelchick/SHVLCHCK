using System.Numerics;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>
/// Plays a fight: it goes to the nearest enemy, swings when one is in reach, and rolls away from attacks. It sees only what a player can
/// see, and needs a moment to react.
/// </summary>
/// <param name="run">The run.</param>
/// <param name="box">The box of the hero.</param>
/// <param name="rolls">Whether it rolls away from attacks. Without that it only runs to them and swings.</param>
internal sealed class PracticedPlayer(AreaRun run, BoxSize box, bool rolls = true)
{
    /// <summary>A person needs about a quarter of a second to answer to something that they expect.</summary>
    private const int StepsToReact = 15;
    private const float DangerousSpitTiles = 1.6f;
    private const float SwingTiles = 1.6f;

    private readonly WayFinder way = new(run.Area.Map, box);
    private readonly Dictionary<int, int> stepsOfWarning = [];
    private int stepsUntilNextPress;

    /// <summary>Decides what to press in the next step.</summary>
    public HeroInput Choose()
    {
        stepsUntilNextPress = Math.Max(0, stepsUntilNextPress - 1);
        CountWarnings();
        Vector2 here = run.Hero.Box.Middle;

        if (rolls && stepsUntilNextPress == 0 && FindDanger(here) is Vector2 danger)
        {
            stepsUntilNextPress = 10;
            return new HeroInput(ChooseWayOut(here, danger), IsRollPressed: true);
        }

        Enemy? nearest = run.Enemies.All.Where(enemy => enemy.CanBeHit).MinBy(enemy => Vector2.Distance(enemy.Box.Middle, here));

        if (nearest is null)
        {
            return default;
        }

        Vector2 toEnemy = nearest.Box.Middle - here;

        if (toEnemy.Length() < SwingTiles && run.Area.IsSightFree(here, nearest.Box.Middle))
        {
            bool swings = stepsUntilNextPress == 0;
            stepsUntilNextPress = swings ? 6 : stepsUntilNextPress;
            return new HeroInput(toEnemy, IsSwingPressed: swings);
        }

        way.LeadTo(nearest.Box.Middle);
        return new HeroInput(way.FindNextFeet(run.Hero.Feet) is Vector2 next ? (next - run.Hero.Feet) * 10f : Vector2.Zero);
    }

    private void CountWarnings()
    {
        foreach (Enemy enemy in run.Enemies.All)
        {
            stepsOfWarning[enemy.Number] = enemy.IsAttackingSoonOrNow ? stepsOfWarning.GetValueOrDefault(enemy.Number) + 1 : 0;
        }
    }

    /// <summary>Finds the direction of an attack that is about to reach her.</summary>
    private Vector2? FindDanger(Vector2 here)
    {
        foreach (Enemy enemy in run.Enemies.All)
        {
            bool isSeen = stepsOfWarning[enemy.Number] > StepsToReact;
            Vector2 toHero = here - enemy.Box.Middle;

            if (enemy.Kind != EnemyKind.Toad && isSeen && enemy.StepsUntilAttack is null or < 5 && enemy.IsAttackingSoonOrNow
                && toHero.Length() < 5f && Vector2.Dot(Vector2.Normalize(toHero), enemy.Aim) > 0.7f)
            {
                return enemy.Aim;
            }
        }

        foreach (Spit spit in run.Spits.All)
        {
            Vector2 toHero = here - spit.Place;

            if (toHero.Length() < DangerousSpitTiles && Vector2.Dot(Vector2.Normalize(toHero), spit.Direction) > 0.6f)
            {
                return spit.Direction;
            }
        }

        return null;
    }

    /// <summary>Rolls to the side of an attack that has more room.</summary>
    private Vector2 ChooseWayOut(Vector2 here, Vector2 danger)
    {
        Vector2 aside = new(-danger.Y, danger.X);
        return run.Area.IsSightFree(here, here + (aside * 2f)) ? aside : -aside;
    }
}
