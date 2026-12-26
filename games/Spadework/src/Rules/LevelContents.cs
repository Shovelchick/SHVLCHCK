using System.Numerics;
using Shvlchck.Games.Spadework.Creatures;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>Everything in a level that is not ground, as it is at the start. Each place is the middle of the lower side, in tiles.</summary>
internal sealed record LevelContents
{
    /// <summary>Gets the seeds. One in loose earth can be collected after the earth is dug away.</summary>
    public IReadOnlyList<Vector2> Seeds { get; init; } = [];

    /// <summary>Gets the golden egg, or null when the level has none.</summary>
    public Vector2? GoldenEgg { get; init; }

    public IReadOnlyList<Vector2> Spikes { get; init; } = [];

    /// <summary>Gets the checkpoints from the left to the right.</summary>
    public IReadOnlyList<Vector2> Checkpoints { get; init; } = [];

    /// <summary>Gets the exit, or null when the level never ends.</summary>
    public Vector2? Exit { get; init; }

    public IReadOnlyList<PlatformRoute> Platforms { get; init; } = [];

    public IReadOnlyList<CreaturePlace> Creatures { get; init; } = [];
}
