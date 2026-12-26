using System.Numerics;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// Moves the pictures of everything in an area but the hero. The villagers, the bird and the water are only to look at, so they are here
/// and not in the rules.
/// </summary>
internal sealed class AreaAnimator
{
    /// <summary>The place of an animator is the number of its enemy, less one.</summary>
    private readonly EnemyAnimator[] enemies;
    private readonly float waterPicturesPerStep;
    private int steps;

    /// <param name="run">The area with its enemies.</param>
    /// <param name="figures">The animations.</param>
    /// <param name="look">When they show which movement.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public AreaAnimator(AreaRun run, FigureFiles figures, LookFile look, int stepsPerSecond)
    {
        enemies = [.. run.Enemies.All
            .OrderBy(enemy => enemy.Number)
            .Select(enemy => new EnemyAnimator(figures.Enemies[enemy.Kind], enemy, look.Enemies.Get(enemy.Kind).SecondsToTurnAround, stepsPerSecond))];
        Villagers = [.. run.Area.Map.Marks
            .Where(mark => figures.Villagers.ContainsKey(mark.Name))
            .Select(mark => new VillagerAnimator(
                mark.Name, FindGround(mark, look.Villagers.FeetUp), figures.Villagers[mark.Name], look.Villagers, stepsPerSecond))];
        Honeyguides = [.. run.Area.Map.Marks
            .Where(mark => mark.Name == AreaMark.Honeyguide)
            .Select(mark => new HoneyguideAnimator(FindGround(mark, tilesUp: 0.5f), figures.Honeyguide!, look.Honeyguide, stepsPerSecond))];
        waterPicturesPerStep = look.WaterPicturesPerSecond / stepsPerSecond;
    }

    public IReadOnlyList<VillagerAnimator> Villagers { get; }

    public IReadOnlyList<HoneyguideAnimator> Honeyguides { get; }

    /// <summary>Gets which picture of moving water shows. It counts on, so take what is left after dividing by the number of pictures.</summary>
    public int WaterPicture => (int)(steps * waterPicturesPerStep);

    public EnemyAnimator Get(Enemy enemy)
    {
        return enemies[enemy.Number - 1];
    }

    /// <summary>Follows a step of the run.</summary>
    public void Step(AreaRun run)
    {
        steps++;

        for (int index = 0; index < run.Enemies.All.Count; index++)
        {
            Get(run.Enemies.All[index]).Step(run.Enemies.All[index]);
        }

        for (int index = 0; index < Villagers.Count; index++)
        {
            Villagers[index].Step(run.Hero.Feet);
        }

        for (int index = 0; index < Honeyguides.Count; index++)
        {
            Honeyguides[index].Step(run.Hero.Feet);
        }
    }

    private static Vector2 FindGround(TileMark mark, float tilesUp)
    {
        return mark.BottomCenter + new Vector2(0f, tilesUp);
    }
}
