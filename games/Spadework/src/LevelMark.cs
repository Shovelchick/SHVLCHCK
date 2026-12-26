using Shvlchck.Games.Spadework.Creatures;

namespace Shvlchck.Games.Spadework;

/// <summary>The marks that the legend of a level can give to its tiles. The names of platforms come from the level itself.</summary>
internal static class LevelMark
{
    /// <summary>Where the hero is at first.</summary>
    public const string Start = "start";

    /// <summary>Earth that a shovel can dig.</summary>
    public const string LooseEarth = "loose-earth";

    /// <summary>Loose earth with a seed in it.</summary>
    public const string BuriedSeed = "buried-seed";

    /// <summary>Loose earth with the golden egg in it.</summary>
    public const string BuriedGoldenEgg = "buried-golden-egg";

    public const string Seed = "seed";

    public const string GoldenEgg = "golden-egg";

    public const string Spikes = "spikes";

    /// <summary>Where the hero comes back to after she touched it.</summary>
    public const string Checkpoint = "checkpoint";

    /// <summary>Where the level ends.</summary>
    public const string Exit = "exit";

    /// <summary>Gets the marks of solid tiles.</summary>
    public static IReadOnlyList<string> OfLooseEarth { get; } = [LooseEarth, BuriedSeed, BuriedGoldenEgg];

    /// <summary>Gets the creatures, by their mark.</summary>
    public static IReadOnlyDictionary<string, CreatureKind> Creatures { get; } =
        Enum.GetValues<CreatureKind>().ToDictionary(kind => kind.ToString().ToLowerInvariant());

    /// <summary>Gets the marks of empty tiles.</summary>
    public static IReadOnlyList<string> OfEmptyTiles { get; } =
        [Start, Seed, GoldenEgg, Spikes, Checkpoint, Exit, .. Creatures.Keys];

    /// <summary>Gets the marks of things that stand on hard ground, because nobody may dig it away under them.</summary>
    public static IReadOnlyList<string> OnHardGround { get; } = [Spikes, Checkpoint, Exit];
}
