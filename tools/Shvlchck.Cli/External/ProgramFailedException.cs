namespace Shvlchck.Cli.External;

/// <summary>Another program failed, with a message that is ready to show to the user.</summary>
internal sealed class ProgramFailedException(string message, Exception? innerException = null)
    : Exception(message, innerException);
