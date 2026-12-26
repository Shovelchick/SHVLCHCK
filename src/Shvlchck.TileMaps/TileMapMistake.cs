using Shvlchck.Core;

namespace Shvlchck.TileMaps;

/// <summary>Something that is wrong with a map.</summary>
/// <param name="Place">Where it is in the file.</param>
/// <param name="Message">What is wrong and how to correct it.</param>
internal sealed record TileMapMistake(FilePlace Place, string Message);
