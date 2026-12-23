namespace Shvlchck.Cli.New;

/// <summary>A new game cannot be made. The message says why.</summary>
internal sealed class NewGameException(string message) : Exception(message);
