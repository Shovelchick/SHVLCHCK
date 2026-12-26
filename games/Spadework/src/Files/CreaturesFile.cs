using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Creatures;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>creatures.json</c>, with the animations that it names.</summary>
/// <param name="Rules">How the creatures move.</param>
/// <param name="Sheets">The animations of each kind and their picture.</param>
internal sealed record CreaturesFile(CreatureRules Rules, IReadOnlyDictionary<CreatureKind, AnimationSheet> Sheets)
{
    public const string FileName = "creatures.json";

    public static DataFormat<CreatureRules> Format { get; } = new(
        "creatures",
        version: 1,
        "The creatures: how large they are, how they move and which animations they have. Where they are is in each level.",
        SpadeworkJson.Default.CreatureRules);

    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static CreaturesFile Read(GameData data)
    {
        CreatureRules rules = data.Read(FileName, Format);
        CheckWidth("beetle", rules.Beetle);
        CheckWidth("frog", rules.Frog);
        CheckWidth("bee", rules.Bee);

        return new CreaturesFile(
            rules,
            new Dictionary<CreatureKind, AnimationSheet>
            {
                [CreatureKind.Beetle] = ReadSheet(data, rules.Beetle, CreatureKind.Beetle),
                [CreatureKind.Frog] = ReadSheet(data, rules.Frog, CreatureKind.Frog),
                [CreatureKind.Bee] = ReadSheet(data, rules.Bee, CreatureKind.Bee),
            });
    }

    private static void CheckWidth(string name, CreatureKindRules rules)
    {
        if (rules.Size.TilesWide > 1f)
        {
            throw DataMistake.In(
                FileName, $"The {name} is {rules.Size.TilesWide} tiles wide, but a creature can be at most 1 tile wide. Correct 'tilesWide'.");
        }
    }

    private static AnimationSheet ReadSheet(GameData data, CreatureKindRules rules, CreatureKind kind)
    {
        return AnimationSheet.Load(data, rules.Animations, CreatureAnimator.GetAnimationNames(kind));
    }
}
