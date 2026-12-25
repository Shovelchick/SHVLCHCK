namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>Something that is wrong with a map.</summary>
/// <param name="Place">Where it is in the file.</param>
/// <param name="Message">What is wrong and how to correct it.</param>
internal sealed record MapMistake(FilePlace Place, string Message);
