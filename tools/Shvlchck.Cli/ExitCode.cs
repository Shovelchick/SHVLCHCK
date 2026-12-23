namespace Shvlchck.Cli;

/// <summary>What a command returns to the shell.</summary>
internal static class ExitCode
{
    public const int Success = 0;
    public const int Failed = 1;
    public const int WrongUsage = 2;

    /// <summary>The game's own code threw an error or never finished. Games return the same number, see GameExitCode.</summary>
    public const int GameCrashed = 3;

    public const int GameDoesNotBuild = 4;
}
