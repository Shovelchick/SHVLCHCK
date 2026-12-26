using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>A decoration at its place.</summary>
/// <param name="Entry">What it is.</param>
/// <param name="Shift">How many pixels it is moved to the right, so that not all stand in the middle of a tile.</param>
/// <param name="IsMirrored">Whether left and right change places.</param>
internal readonly record struct PlacedDecoration(DecorationEntry Entry, int Shift, bool IsMirrored);

/// <summary>
/// Decides which tiles have a decoration. It follows only from the place, so a level always looks the same, and nobody has to draw
/// the plants into it.
/// </summary>
internal sealed class DecorationChooser
{
    private readonly (DecorationEntry Entry, float Chance)[] kinds;
    private readonly int mostShift;
    private readonly int pixelsPerTile;

    /// <param name="look">How often each decoration grows. A name that the picture does not have is an error.</param>
    /// <param name="pictures">The decorations of the picture.</param>
    public DecorationChooser(DecorationsLook look, TilePicturesEntry pictures)
    {
        kinds = [.. look.Kinds.Select(kind => (pictures.Decorations[kind.Name], kind.Chance))];
        mostShift = look.MostShift;
        pixelsPerTile = pictures.PixelsPerTile;
    }

    /// <summary>Finds the decoration that belongs to a tile of ground. On a wide one, this is the tile at its left end.</summary>
    /// <returns>The decoration, or null when there is none.</returns>
    public PlacedDecoration? Find(Terrain terrain, int column, int row)
    {
        for (int index = 0; index < kinds.Length; index++)
        {
            (DecorationEntry entry, float chance) = kinds[index];

            if (GetNumber(column, row, index) < chance && HasRoom(terrain, entry, column, row))
            {
                int room = Math.Max(0, ((entry.TilesWide * pixelsPerTile) - entry.Piece.Width) / 2);
                int shift = Math.Min(room, mostShift);
                return new PlacedDecoration(
                    entry,
                    (int)MathF.Round(((2f * GetNumber(column, row, index + kinds.Length)) - 1f) * shift),
                    IsMirrored: GetNumber(column, row, index + (2 * kinds.Length)) < 0.5f);
            }
        }

        return null;
    }

    private static bool HasRoom(Terrain terrain, DecorationEntry entry, int column, int row)
    {
        int awayFromGround = entry.Hangs ? -1 : 1;

        for (int stepX = 0; stepX < entry.TilesWide; stepX++)
        {
            if (terrain.GetMaterial(column + stepX, row) != TileMaterial.Ground || terrain.GetShape(column + stepX, row) != TileShape.Solid)
            {
                return false;
            }

            for (int stepY = 1; stepY <= entry.TilesHigh; stepY++)
            {
                if (terrain.GetShape(column + stepX, row + (stepY * awayFromGround)) != TileShape.Empty)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Gives a number from 0 up to, but not including, 1. It looks random but follows only from the place.</summary>
    private static float GetNumber(int column, int row, int purpose)
    {
        unchecked
        {
            uint mixed = ((uint)column * 374761393u) + ((uint)row * 668265263u) + ((uint)purpose * 2246822519u);
            mixed = (mixed ^ (mixed >> 13)) * 1274126177u;
            mixed ^= mixed >> 16;
            return (mixed & 0xFFFF) / (float)0x10000;
        }
    }
}
