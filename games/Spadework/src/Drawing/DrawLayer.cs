namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>What covers what. A higher layer is in front.</summary>
internal static class DrawLayer
{
    public const int Background = -2;

    /// <summary>Behind the tiles, so that the ground hides the lower end of a plant.</summary>
    public const int Decorations = -1;

    public const int Tiles = 0;

    /// <summary>Edges reach over the tiles beside and below them.</summary>
    public const int TileEdges = 1;

    public const int Mark = 2;
    public const int Platforms = 3;
    public const int Pieces = 4;
    public const int Creatures = 5;
    public const int Character = 6;
    public const int Effects = 7;
    public const int HelpShadow = 8;
    public const int Help = 9;
    public const int Panel = 10;
    public const int Notice = 11;
}
