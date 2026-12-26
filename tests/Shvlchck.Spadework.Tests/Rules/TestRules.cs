using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Spadework.Tests.Platforming;

namespace Shvlchck.Spadework.Tests.Rules;

/// <summary>Numbers for tests, so that tuning the real ones does not break them.</summary>
internal static class TestRules
{
    public const int StepsUntilHit = 12;
    public const int StepsAfterHit = 6;
    public const int StepsSafe = 60;
    public const int StepsWithoutControl = 18;

    public static PlayRules Play { get; } = new()
    {
        Digging = new DiggingRules
        {
            SecondsUntilHitInFront = 0.2f,
            SecondsUntilHitBelow = 0.2f,
            SecondsAfterHit = 0.1f,
            ReachTiles = 0.85f,
            DownToDigBelow = 0.6f,
        },
        Hits = new HitRules
        {
            MostHits = 3,
            SecondsSafe = 1f,
            SecondsWithoutControl = 0.3f,
            ThrownTilesHigh = 0.6f,
            ThrownTilesPerSecond = 4f,
        },
        Stomping = new StompingRules { BounceTilesHigh = 1f, BounceTilesHighWithJump = 3f, TilesBelowTop = 0.35f },
        Touching = new TouchSizes
        {
            Spikes = new TouchSize { TilesWide = 0.7f, TilesHigh = 0.35f },
            Seed = new TouchSize { TilesWide = 0.7f, TilesHigh = 0.9f },
            GoldenEgg = new TouchSize { TilesWide = 0.7f, TilesHigh = 0.9f },
            Checkpoint = new TouchSize { TilesWide = 0.6f, TilesHigh = 1.8f },
            Exit = new TouchSize { TilesWide = 0.5f, TilesHigh = 1.5f },
        },
    };

    public static CreatureRules Creatures { get; } = new()
    {
        Falling = new FallingRules { TilesPerSecondSquared = 40f, MostTilesPerSecond = 18f },
        SecondsSquashed = 0.5f,
        Beetle = new BeetleRules
        {
            Animations = "", Size = new TouchSize { TilesWide = 0.8f, TilesHigh = 0.65f }, SecondsToTurn = 0.2f, TilesPerSecond = 1.5f,
        },
        Frog = new FrogRules
        {
            Animations = "",
            Size = new TouchSize { TilesWide = 0.8f, TilesHigh = 0.7f },
            SecondsToTurn = 0.2f,
            SecondsSitting = 0.5f,
            SecondsCrouching = 0.2f,
            HopTilesHigh = 1.5f,
            HopTilesFar = 2f,
            HopsOneWay = 2,
        },
        Bee = new BeeRules
        {
            Animations = "",
            Size = new TouchSize { TilesWide = 0.75f, TilesHigh = 0.65f },
            SecondsToTurn = 0.4f,
            TilesToEachSide = 2f,
            SecondsForRound = 4f,
            TilesUpAndDown = 0.4f,
            WavesInRound = 3,
        },
    };

    public static RoomRules All { get; } = new(TestFeel.WithSpeed(6f), Play, Creatures);
}
