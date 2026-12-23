namespace Shvlchck.Cli.Shaders;

/// <summary>Shaders could not be converted, with a message that is ready to show to the user.</summary>
internal sealed class ShaderException(string message) : Exception(message);
