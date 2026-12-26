namespace Shvlchck.Cli.Sounds;

/// <summary>A sound cannot be made from its description. The message says what to change.</summary>
internal sealed class SoundDescriptionException(string message) : Exception(message);
