using Shvlchck.Core;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>rules.json</c>.</summary>
internal static class RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<PlayRules> Format { get; } = new(
        "rules",
        version: 1,
        "Digging, being hurt, jumping on creatures and touching things. How she runs and jumps is in feel.json, and the creatures are in "
            + "creatures.json.",
        SpadeworkJson.Default.PlayRules);

    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static PlayRules Read(GameData data)
    {
        return data.Read(FileName, Format);
    }
}
