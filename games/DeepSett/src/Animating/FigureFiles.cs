using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// The animations of everybody in an area but the hero. The pictures are large, so whoever is not there is not read.
/// </summary>
/// <param name="Enemies">The enemies, by their kind.</param>
/// <param name="Villagers">The villagers, by the mark of their tile.</param>
/// <param name="Honeyguide">The bird, or null when it is not there.</param>
internal sealed record FigureFiles(
    IReadOnlyDictionary<EnemyKind, FigureAnimations> Enemies,
    IReadOnlyDictionary<string, FigureAnimations> Villagers,
    FigureAnimations? Honeyguide)
{
    /// <param name="data">The game's data.</param>
    /// <param name="look">Which files to read.</param>
    /// <param name="marks">The marks in the area, which say who is there.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static FigureFiles Load(GameData data, LookFile look, IReadOnlySet<string> marks)
    {
        return new FigureFiles(
            AreaMark.Enemies.Where(enemy => marks.Contains(enemy.Key)).ToDictionary(
                enemy => enemy.Value,
                enemy => FigureAnimations.Load(data, look.Enemies.Get(enemy.Value).Animations, FigureMotion.OfEnemies, SeenSide.All)),
            look.Villagers.Animations.Where(villager => marks.Contains(villager.Key)).ToDictionary(
                villager => villager.Key,
                villager => FigureAnimations.Load(data, villager.Value, FigureMotion.OfVillagers, SeenSide.Main)),
            marks.Contains(AreaMark.Honeyguide)
                ? FigureAnimations.Load(data, look.Honeyguide.Animations, FigureMotion.OfHoneyguide, SeenSide.All)
                : null);
    }
}
