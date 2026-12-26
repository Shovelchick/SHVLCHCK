using Shvlchck.Core;

namespace Shvlchck.TileMaps;

/// <summary>The ground of a level as a grid of tiles. A tile is one unit wide and high, and row 0 is the lowest one.</summary>
/// <remarks>
/// The lower left corner of the map is at 0, 0 in the world, and Y points up. Beside the map everything is solid, so nothing
/// leaves it to the left or the right. Above and below it everything is empty, unless <see cref="IsSolidAboveAndBelow"/> is set.
/// <br/>
/// It only knows the ground, and draws nothing. <see cref="TileBox"/> moves things through it.
/// </remarks>
public sealed class TileMap
{
    /// <summary>The first number is the column and the second one the row.</summary>
    private readonly TileShape[,] shapes;

    /// <summary>Creates a map in code. Use <see cref="Load"/> for one from a data file.</summary>
    /// <param name="shapes">
    /// The tiles. The first number is the column from the left, and the second one the row from the bottom. The map takes a copy.
    /// </param>
    /// <param name="marks">The tiles that have a name, or null for none.</param>
    /// <exception cref="ArgumentException">Thrown when there are no tiles, or a mark is outside the map.</exception>
    public TileMap(TileShape[,] shapes, IReadOnlyList<TileMark>? marks = null)
    {
        ArgumentNullException.ThrowIfNull(shapes);

        if (shapes.Length == 0)
        {
            throw new ArgumentException("A map needs at least one column and one row of tiles.", nameof(shapes));
        }

        this.shapes = (TileShape[,])shapes.Clone();
        Marks = marks ?? [];

        if (Marks.FirstOrDefault(mark => !Contains(mark.Column, mark.Row)) is TileMark outside)
        {
            throw new ArgumentException(
                $"The mark '{outside.Name}' is at column {outside.Column} and row {outside.Row}, but {DescribeSize()}", nameof(marks));
        }
    }

    /// <summary>Gets how many tiles the map is wide.</summary>
    public int Columns => shapes.GetLength(0);

    /// <summary>Gets how many tiles the map is high.</summary>
    public int Rows => shapes.GetLength(1);

    /// <summary>Gets the tiles that have a name, such as the place where a character starts. They are in reading order.</summary>
    public IReadOnlyList<TileMark> Marks { get; }

    /// <summary>
    /// Gets or sets whether the map is also closed at the top and the bottom. A game that is seen from above needs this. In one that
    /// is seen from the side, things can then neither jump out of the map nor fall into a pit.
    /// </summary>
    public bool IsSolidAboveAndBelow { get; set; }

    /// <summary>Makes the map that a data file has, and checks everything that a schema cannot.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file with the map, such as <c>levels/meadow.json</c>.</param>
    /// <param name="entry">The map in the contents of the file, which <c>data.Read</c> returned.</param>
    /// <param name="path">
    /// The name that <paramref name="entry"/> has in the file. When it is in a group, the names that lead to it have dots between
    /// them, such as <c>cave.map</c>.
    /// </param>
    /// <returns>The map.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the map has mistakes. The message lists them with their lines and columns.
    /// </exception>
    public static TileMap Load(GameData data, string fileName, TileMapEntry entry, string path = "map")
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(entry);
        TileMap? map = TileMapReader.Read(entry, data.ReadBytes(fileName), path, out IReadOnlyList<TileMapMistake> mistakes);

        return map ?? throw new ShvlchckException(
            TileMapErrorCodes.WrongMap,
            string.Join(Environment.NewLine, mistakes.Select(mistake => $"{fileName}, {mistake.Place}: {mistake.Message}")));
    }

    /// <summary>Makes a map that can change without changing this one, such as for playing a level from its beginning again.</summary>
    /// <returns>The copy.</returns>
    public TileMap Copy()
    {
        return new TileMap(shapes, Marks) { IsSolidAboveAndBelow = IsSolidAboveAndBelow };
    }

    /// <summary>Says what the ground of a tile is. The place can be outside the map.</summary>
    /// <param name="column">The column, counted from 0 at the left.</param>
    /// <param name="row">The row, counted from 0 at the bottom.</param>
    /// <returns>The shape.</returns>
    public TileShape GetShape(int column, int row)
    {
        if (column < 0 || column >= Columns)
        {
            return TileShape.Solid;
        }

        return row >= 0 && row < Rows ? shapes[column, row]
            : IsSolidAboveAndBelow ? TileShape.Solid
            : TileShape.Empty;
    }

    /// <summary>Changes a tile while the game runs, such as for digging or for a door. Every box notices it in its next move.</summary>
    /// <remarks>
    /// A box that is where the new ground is cannot move until there is room again. When that can happen, look at
    /// <see cref="TileBox.IsFree"/> afterward, and put the old shape back when it is false.
    /// </remarks>
    /// <param name="column">The column, counted from 0 at the left.</param>
    /// <param name="row">The row, counted from 0 at the bottom.</param>
    /// <param name="shape">What the ground of the tile is from now on. <see cref="TileShape.Empty"/> takes it away.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the tile is outside the map.</exception>
    public void SetShape(int column, int row, TileShape shape)
    {
        if (!Contains(column, row))
        {
            throw new ArgumentOutOfRangeException(
                column < 0 || column >= Columns ? nameof(column) : nameof(row),
                $"There is no tile at column {column} and row {row}, because {DescribeSize()}");
        }

        shapes[column, row] = shape;
    }

    /// <summary>Says whether a tile is in the map.</summary>
    /// <param name="column">The column, counted from 0 at the left.</param>
    /// <param name="row">The row, counted from 0 at the bottom.</param>
    /// <returns>Whether it is.</returns>
    public bool Contains(int column, int row)
    {
        return column >= 0 && column < Columns && row >= 0 && row < Rows;
    }

    private string DescribeSize()
    {
        return $"the map has the columns 0 to {Columns - 1} and the rows 0 to {Rows - 1}.";
    }
}
