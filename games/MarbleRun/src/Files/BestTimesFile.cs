using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>best-times.json</c>, which is kept for the player.</summary>
internal sealed record BestTimesFile
{
    public const string FileName = "best-times.json";

    public static DataFormat<BestTimesFile> Format { get; } = new(
        "best-times", version: 1, "The best times of a player.", MarbleRunJson.Default.BestTimesFile);

    [DataValue("The shortest time for each course that was finished, in seconds, by the name of the course's file.", Minimum = 0)]
    public required IReadOnlyDictionary<string, double> Seconds { get; init; }
}
