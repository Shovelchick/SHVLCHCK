using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Games.DeepSett.Art.Solids;

namespace Shvlchck.Games.DeepSett.Art.Drawing;

/// <summary>Draws single pixels on the surface of a part, such as the eyes.</summary>
/// <param name="grid">The pixels of the picture.</param>
/// <param name="painter">What draws the parts.</param>
internal sealed class SurfacePixelPainter(PixelGrid grid, SolidPainter painter)
{
    /// <param name="part">The part, which is drawn already.</param>
    /// <param name="shape">The shape of the part, with its pixels.</param>
    /// <param name="axes">Where the part is.</param>
    /// <param name="hasClosedEyes">Whether the eyes are closed.</param>
    public void Draw(SeenPart part, PartShape shape, Axes axes, bool hasClosedEyes)
    {
        const float SurfaceTolerance = 1f;
        EyesState hiddenState = hasClosedEyes ? EyesState.Open : EyesState.Closed;

        foreach (SurfacePixels pixels in shape.Pixels.Where(pixels => pixels.Eyes != hiddenState))
        {
            Vector3 place = axes.GetPlace(PartShape.ReadPlace(pixels.At));
            (int x, int y) = grid.FindPixel(painter.Project(place));

            if (part.GetNearness(x, y) < place.Z + SurfaceTolerance)
            {
                foreach (IReadOnlyList<float> pixel in pixels.Pixels)
                {
                    (int pixelX, int pixelY) = (x + (int)pixel[0], y - (int)pixel[1]);

                    if (part.Picture[pixelX, pixelY] is not null)
                    {
                        part.Picture.SetPixel(pixelX, pixelY, new Ink(pixels.Material, pixels.Tone));
                    }
                }
            }
        }
    }

    /// <summary>Moves a part to the nearest whole pixel, so that a face does not flicker while its owner breathes or runs.</summary>
    public Axes MoveToWholePixel(Axes axes)
    {
        Vector2 seen = painter.Project(axes.Place);
        return axes with { Place = axes.Place + new Vector3(MathF.Round(seen.X) - seen.X, MathF.Round(seen.Y) - seen.Y, 0f) };
    }
}
