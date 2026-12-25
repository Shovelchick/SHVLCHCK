using Shvlchck.Core;
using Shvlchck.Games.Spadework.Platforming;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>Reads <c>feel.json</c>, which has everything that changes how moving feels.</summary>
internal static class FeelFile
{
    public const string FileName = "feel.json";

    public static DataFormat<CharacterFeel> Format { get; } = new(
        "feel",
        version: 1,
        "Everything that changes how it feels to run and jump. Heights and distances are in tiles, and times in seconds.",
        SpadeworkJson.Default.CharacterFeel);

    public static CharacterFeel Read(GameData data, int stepsPerSecond)
    {
        CharacterFeel feel = data.Read(FileName, Format);
        return PlatformerCharacter.FindMistake(feel, stepsPerSecond) is string mistake ? throw DataMistake.In(FileName, mistake) : feel;
    }
}
