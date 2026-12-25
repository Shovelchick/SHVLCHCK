namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>A place in a text file. Both numbers begin at 1, as in a text editor.</summary>
internal readonly record struct FilePlace(int Line, int Column);
