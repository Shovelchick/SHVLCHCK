using System.Numerics;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>All enemies of an area, and what they do to each other.</summary>
internal sealed class EnemyGroup
{
    private readonly EnemyRules rules;
    private readonly EnemySurroundings surroundings;
    private readonly List<Enemy> enemies = [];
    private readonly int stepsUntilGone;

    /// <param name="rules">How they behave.</param>
    /// <param name="surroundings">Where they are.</param>
    public EnemyGroup(EnemyRules rules, EnemySurroundings surroundings)
    {
        this.rules = rules;
        this.surroundings = surroundings;
        stepsUntilGone = surroundings.Times.Count(rules.SecondsUntilGone);

        WayFinder ratWay = new(surroundings.Area.Map, rules.Rat.Common.Walk.Box);
        WayFinder boarWay = new(surroundings.Area.Map, rules.Boar.Common.Walk.Box);
        WayFinder toadWay = new(surroundings.Area.Map, rules.Toad.Common.Walk.Box);

        foreach ((EnemyKind kind, (int Column, int Row) tile) in surroundings.Area.Enemies)
        {
            int number = enemies.Count + 1;
            enemies.Add(kind switch
            {
                EnemyKind.Rat => new Rat(number, tile, rules.Rat, ratWay, surroundings),
                EnemyKind.Boar => new Boar(number, tile, rules.Boar, boarWay, surroundings),
                _ => new Toad(number, tile, rules.Toad, toadWay, surroundings),
            });
        }
    }

    /// <summary>Gets all that are still there, also those who were just beaten.</summary>
    public IReadOnlyList<Enemy> All => enemies;

    /// <summary>Gets whether somebody follows the hero or attacks her.</summary>
    public bool IsAnyoneAfterHero
    {
        get
        {
            for (int index = 0; index < enemies.Count; index++)
            {
                if (enemies[index].State is not (EnemyState.AtHome or EnemyState.GoingHome or EnemyState.Beaten))
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Lets all of them live for one step.</summary>
    public void Step()
    {
        for (int index = 0; index < enemies.Count; index++)
        {
            surroundings.IsAttackAllowed = CountAttackers() < rules.MostAttackersAtOnce;
            enemies[index].Step(stepsUntilGone);
        }

        enemies.RemoveAll(static enemy => enemy.IsGone);
        MakeRoom();
    }

    /// <summary>Hits everybody whom the blade touches, unless a wall is between.</summary>
    /// <returns>Whether it hit somebody.</returns>
    public bool TakeBlows(Hero hero)
    {
        SwingArea blade = hero.SwingArea;
        bool hasHit = false;

        for (int index = 0; index < enemies.Count; index++)
        {
            Enemy enemy = enemies[index];

            if (blade.FindHit(enemy.Box) is Vector2 place && surroundings.Area.IsSightFree(blade.Middle, place))
            {
                Vector2 direction = Ground.GetDirection(enemy.Box.Middle - blade.Middle, otherwise: blade.Ahead);
                hasHit |= enemy.TakeBlow(hero.SwingNumber, direction, stepsUntilGone);
            }
        }

        return hasHit;
    }

    /// <summary>Hurts the hero with every attack that touches her.</summary>
    /// <returns>Whether something hurt her.</returns>
    public bool TouchHero()
    {
        bool isHurt = false;

        for (int index = 0; index < enemies.Count; index++)
        {
            isHurt |= enemies[index].TouchHero() == AttackResult.Hurt;
        }

        return isHurt;
    }

    private int CountAttackers()
    {
        int count = 0;

        for (int index = 0; index < enemies.Count; index++)
        {
            count += enemies[index].IsAttackingSoonOrNow ? 1 : 0;
        }

        return count;
    }

    /// <summary>Moves those who stand in each other or in the hero apart. She never has to make room, so nobody can hold her.</summary>
    private void MakeRoom()
    {
        float mostTiles = rules.TilesPerSecondToMakeRoom / surroundings.Times.StepsPerSecond;

        for (int index = 0; index < enemies.Count; index++)
        {
            MakeRoom(enemies[index], surroundings.Hero.Box, mostTiles);

            for (int other = 0; other < enemies.Count; other++)
            {
                if (other != index && enemies[other].State != EnemyState.Beaten)
                {
                    MakeRoom(enemies[index], enemies[other].Box, mostTiles);
                }
            }
        }
    }

    private static void MakeRoom(Enemy enemy, in GroundBox other, float mostTiles)
    {
        if (!enemy.MakesRoom || !enemy.Box.Overlaps(other))
        {
            return;
        }

        // Two in the same place go to different sides, because their numbers are different.
        Vector2 toOneSide = new(enemy.Number % 2 == 0 ? 1f : -1f, 0f);
        enemy.Walker.MakeRoom(Ground.GetDirection(enemy.Box.Middle - other.Middle, otherwise: toOneSide) * mostTiles);
    }
}
