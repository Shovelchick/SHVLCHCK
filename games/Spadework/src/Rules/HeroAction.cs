namespace Shvlchck.Games.Spadework.Rules;

/// <summary>What the hero does while the player cannot steer her.</summary>
internal enum HeroAction
{
    /// <summary>The player steers her.</summary>
    None,

    /// <summary>She swings the shovel at what is in front of her.</summary>
    DigInFront,

    /// <summary>She swings the shovel at what is below her.</summary>
    DigBelow,

    /// <summary>Something hurt her and throws her back.</summary>
    Hurt,
}
