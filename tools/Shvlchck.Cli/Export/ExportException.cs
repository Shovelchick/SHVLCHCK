namespace Shvlchck.Cli.Export;

/// <summary>An export problem, with a message that is ready to show to the user.</summary>
internal sealed class ExportException(string message) : Exception(message);
