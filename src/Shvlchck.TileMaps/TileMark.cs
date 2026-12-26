using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.TileMaps;

/// <summary>A tile that has a name in the legend of its map, such as the place where a character starts.</summary>
/// <param name="Name">The name. The game decides what it means.</param>
/// <param name="Column">The column, counted from 0 at the left.</param>
/// <param name="Row">The row, counted from 0 at the bottom.</param>
/// <param name="Place">Where it is in the file, for error messages. A map that was made in code has no such place.</param>
public sealed record TileMark(string Name, int Column, int Row, FilePlace Place = default)
{
    /// <summary>Gets the middle of the tile's lower side in the world, where the feet of a character are that stands in the tile.</summary>
    public Vector2 BottomCenter => new(Column + 0.5f, Row);
}
