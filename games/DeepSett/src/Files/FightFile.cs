using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Reads <c>fight.json</c>, which has everything that changes how the hero fights.</summary>
internal static class FightFile
{
    public const string FileName = "fight.json";

    public static DataFormat<FightRules> Format { get; } = new(
        "fight",
        version: 1,
        "How the hero fights: her swing, her roll and what happens when something hits her. Distances are in tiles, and times in seconds.",
        DeepSettJson.Default.FightRules);
}
