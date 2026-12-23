namespace Shvlchck.Cli.Setup;

/// <summary>A setup problem, with a message that is ready to show to the user.</summary>
internal sealed class SetupException(string message, Exception? innerException = null)
    : Exception(message, innerException);
