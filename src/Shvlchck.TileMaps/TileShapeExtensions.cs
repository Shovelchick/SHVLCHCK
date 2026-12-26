namespace Shvlchck.TileMaps;

/// <summary>Says more about the shapes of tiles.</summary>
public static class TileShapeExtensions
{
    /// <summary>Finds how high the ground is somewhere in a tile, such as for a picture that stands on a slope.</summary>
    /// <param name="shape">The shape of the tile.</param>
    /// <param name="fromLeft">The place in the tile, from 0 at its left side to 1 at its right side.</param>
    /// <returns>The height, from 0 at the bottom of the tile to 1 at its top. In an empty tile it is 0.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the place is not in the tile.</exception>
    public static float GetGroundHeight(this TileShape shape, float fromLeft)
    {
        if (!(fromLeft >= 0f && fromLeft <= 1f))
        {
            throw new ArgumentOutOfRangeException(
                nameof(fromLeft), fromLeft, "The place must be from 0 at the left side of the tile to 1 at its right side.");
        }

        TileSurface surface = TileSurface.Of(shape);
        return float.Lerp(Subpixels.ToTiles(surface.LeftHeight), Subpixels.ToTiles(surface.RightHeight), fromLeft);
    }
}
