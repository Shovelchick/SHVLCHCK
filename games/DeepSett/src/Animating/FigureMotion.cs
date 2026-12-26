namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>The movements of the enemies, the villagers and the honeyguide. Each animation is named after one of them and a side.</summary>
internal static class FigureMotion
{
    public const string Stand = "stand";
    public const string Walk = "walk";

    /// <summary>Getting ready for an attack.</summary>
    public const string Warn = "warn";
    public const string Attack = "attack";

    /// <summary>Coming to rest after an attack.</summary>
    public const string Rest = "rest";
    public const string Dazed = "dazed";

    /// <summary>Falling over, and going away.</summary>
    public const string Beaten = "beaten";

    public const string Talk = "talk";

    /// <summary>Sitting on the ground.</summary>
    public const string Perch = "perch";
    public const string Fly = "fly";

    /// <summary>Gets the movements that every enemy has.</summary>
    public static IReadOnlyList<string> OfEnemies { get; } = [Stand, Walk, Warn, Attack, Rest, Dazed, Beaten];

    /// <summary>Gets the movements that every villager has.</summary>
    public static IReadOnlyList<string> OfVillagers { get; } = [Stand, Talk];

    /// <summary>Gets the movements of the honeyguide.</summary>
    public static IReadOnlyList<string> OfHoneyguide { get; } = [Perch, Fly];
}
