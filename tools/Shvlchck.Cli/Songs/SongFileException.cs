namespace Shvlchck.Cli.Songs;

/// <summary>A song that cannot become a WAV file. The message says why and what to do.</summary>
internal sealed class SongFileException(string message) : Exception(message);
