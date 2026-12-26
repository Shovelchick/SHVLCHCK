using Shvlchck.Core;
using Shvlchck.Games.Spadework.Hero;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>hero.json</c>, with the animations that it names.</summary>
/// <param name="Rules">When which animation shows.</param>
/// <param name="Sheet">The animations and their picture.</param>
internal sealed record HeroFile(HeroRules Rules, AnimationsFile Sheet)
{
    public const string FileName = "hero.json";

    public static DataFormat<HeroRules> Format { get; } = new(
        "hero",
        version: 1,
        "Which animations the hero has, and when each one shows. How she moves is in feel.json, and nothing here changes it.",
        SpadeworkJson.Default.HeroRules);

    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static HeroFile Read(GameData data)
    {
        HeroRules rules = data.Read(FileName, Format);
        AnimationsFile sheet = AnimationsFile.Read(data, rules.Animations);

        return HeroAnimation.FindMistake(sheet.Animations) is string mistake
            ? throw DataMistake.In(rules.Animations, mistake)
            : new HeroFile(rules, sheet);
    }
}
