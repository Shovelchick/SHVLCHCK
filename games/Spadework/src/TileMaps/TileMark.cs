namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>A tile that has a name in the legend of its map, such as the place where a character starts.</summary>
/// <param name="Name">The name. The game decides what it means.</param>
/// <param name="Column">The column, counted from 0 at the left.</param>
/// <param name="Row">The row, counted from 0 at the bottom.</param>
/// <param name="Place">Where it is in the file, for error messages.</param>
internal sealed record TileMark(string Name, int Column, int Row, FilePlace Place);
