using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Reads <c>enemies.json</c>, which has everything that changes how the enemies behave.</summary>
internal static class EnemiesFile
{
    public const string FileName = "enemies.json";

    public static DataFormat<EnemyRules> Format { get; } = new(
        "enemies",
        version: 1,
        "How the enemies move, warn and attack. Where they live is in each area. Distances are in tiles, and times in seconds.",
        DeepSettJson.Default.EnemyRules);

    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static EnemyRules Read(GameData data)
    {
        EnemyRules rules = data.Read(FileName, Format);
        string[] mistakes = [.. FindMistakes("rat", rules.Rat.Common), .. FindMistakes("boar", rules.Boar.Common), .. FindMistakes("toad", rules.Toad.Common)];
        return mistakes.Length == 0 ? rules : throw DataMistake.In(FileName, mistakes);
    }

    private static IEnumerable<string> FindMistakes(string name, CommonEnemyRules rules)
    {
        if (rules.GivesUpBeyondTiles <= rules.NoticesWithinTiles)
        {
            yield return $"The {name} gives up beyond {rules.GivesUpBeyondTiles} tiles, but notices her within {rules.NoticesWithinTiles}. It would "
                + "change its mind all the time. Make 'givesUpBeyondTiles' larger.";
        }

        if (rules.Walk.Box.TilesWide > WayFinder.LargestBox || rules.Walk.Box.TilesHigh > WayFinder.LargestBox)
        {
            yield return $"The box of the {name} is larger than {WayFinder.LargestBox} tiles, so it can get stuck in gaps of one tile. Make 'box' smaller.";
        }

        if (rules.Stroll.SecondsOfRest.Most < rules.Stroll.SecondsOfRest.Least)
        {
            yield return $"The {name} has a 'secondsOfRest' whose 'most' is below its 'least'. Swap them.";
        }

        if (rules.Attack.SecondsUntilNext.Most < rules.Attack.SecondsUntilNext.Least)
        {
            yield return $"The {name} has a 'secondsUntilNext' whose 'most' is below its 'least'. Swap them.";
        }
    }
}
