namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Which edges a quarter of a tile has. The art program draws a pattern for each, in this order.</summary>
internal enum QuarterCase
{
    /// <summary>The same ground is all around.</summary>
    Inside,

    /// <summary>It ends above, or below in a lower quarter.</summary>
    LevelEdge,

    /// <summary>It ends at the side.</summary>
    UprightEdge,

    /// <summary>It ends at the side and above or below.</summary>
    OuterCorner,

    /// <summary>It goes on at the side and above or below, but not between them.</summary>
    InnerCorner,
}

/// <summary>One of the four quarters of a tile, which has its own edges.</summary>
/// <param name="IsRight">Whether it is one of the two on the right.</param>
/// <param name="IsUpper">Whether it is one of the two at the top.</param>
internal readonly record struct TileQuarter(bool IsRight, bool IsUpper)
{
    /// <summary>Gets the four quarters.</summary>
    public static IReadOnlyList<TileQuarter> All { get; } = [new(false, false), new(true, false), new(false, true), new(true, true)];

    /// <summary>Gets the neighbor at its side, as the columns to go to the right.</summary>
    public int Side => IsRight ? 1 : -1;

    /// <summary>Gets the neighbor above or below it, as the rows to go up.</summary>
    public int End => IsUpper ? 1 : -1;

    /// <summary>Says which edges it has.</summary>
    /// <param name="goesOnAtSide">Whether the neighbor at its side has the same ground.</param>
    /// <param name="goesOnAtEnd">Whether the neighbor above or below it has the same ground.</param>
    /// <param name="goesOnAtCorner">Whether the tile between those two has the same ground.</param>
    public static QuarterCase FindCase(bool goesOnAtSide, bool goesOnAtEnd, bool goesOnAtCorner)
    {
        return (goesOnAtSide, goesOnAtEnd) switch
        {
            (true, true) => goesOnAtCorner ? QuarterCase.Inside : QuarterCase.InnerCorner,
            (true, false) => QuarterCase.LevelEdge,
            (false, true) => QuarterCase.UprightEdge,
            _ => QuarterCase.OuterCorner,
        };
    }
}
