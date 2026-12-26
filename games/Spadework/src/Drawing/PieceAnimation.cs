namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>The names of the animations of everything in a level that is neither ground nor alive.</summary>
internal static class PieceAnimation
{
    public const string Seed = "seed";
    public const string GoldenEgg = "golden-egg";
    public const string Spikes = "spikes";

    /// <summary>A checkpoint that does not count now.</summary>
    public const string Checkpoint = "checkpoint";

    /// <summary>The flag goes up, and then waves.</summary>
    public const string CheckpointRising = "checkpoint-rising";

    public const string Exit = "exit";
    public const string ExitOpening = "exit-opening";

    public const string PlatformLeft = "platform-left";
    public const string PlatformMiddle = "platform-middle";
    public const string PlatformRight = "platform-right";

    /// <summary>A platform that is only one tile wide.</summary>
    public const string PlatformAlone = "platform-alone";

    public static IReadOnlyList<string> All { get; } =
    [
        Seed, GoldenEgg, Spikes, Checkpoint, CheckpointRising, Exit, ExitOpening, PlatformLeft, PlatformMiddle, PlatformRight,
        PlatformAlone,
    ];
}
