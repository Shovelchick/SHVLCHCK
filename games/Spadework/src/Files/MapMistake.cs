using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>Something that is wrong with what a level has in its map.</summary>
/// <param name="Place">Where it is in the file.</param>
/// <param name="Message">What is wrong and how to correct it.</param>
internal sealed record MapMistake(FilePlace Place, string Message);
