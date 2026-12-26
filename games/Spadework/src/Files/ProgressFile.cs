using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>progress.json</c>, which is kept for the player.</summary>
internal sealed record ProgressFile
{
    public const string FileName = "progress.json";

    public static DataFormat<ProgressFile> Format { get; } = new(
        "progress", version: 1, "How far a player has come.", SpadeworkJson.Default.ProgressFile);

    [DataValue("The levels that were finished, by the name of each level's file.")]
    public required IReadOnlyDictionary<string, FinishedLevel> Levels { get; init; }
}

/// <summary>The best of all times that a level was finished.</summary>
internal sealed record FinishedLevel
{
    [DataValue("The most seeds that the player had at the exit.", Minimum = 0)]
    public required int MostSeeds { get; init; }

    [DataValue("Whether the player ever reached the exit with the golden egg.")]
    public required bool HasGoldenEgg { get; init; }
}
