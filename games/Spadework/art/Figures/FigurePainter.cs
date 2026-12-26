using System.Numerics;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art.Figures;

/// <summary>Draws the pictures of a figure.</summary>
/// <param name="figure">What to draw.</param>
/// <param name="colors">The colors, and where the light comes from.</param>
internal sealed class FigurePainter(Figure figure, ColorsFile colors)
{
    /// <summary>A part that is thinner than this share of itself cannot be seen.</summary>
    private const float SmallestSize = 0.02f;

    private readonly PixelGrid grid = new(figure.File.Frame);
    private readonly Vector3 light = Vector3.Normalize(new Vector3(colors.Light.X, colors.Light.Y, colors.Light.Z));

    /// <summary>Draws one picture of a movement.</summary>
    public Image Draw(string motionName, int frame)
    {
        PuppetPicture picture = new(grid);

        foreach (FigurePart part in figure.GetVisibleParts(motionName))
        {
            Matrix3x2 place = figure.GetPlace(motionName, part.Name, frame);

            if (MathF.Abs(place.GetDeterminant()) >= SmallestSize)
            {
                picture.Add(DrawPart(part, place), part.HasLine ?? true);
            }
        }

        Image image = new(grid.Width, grid.Height);
        picture.Paint(image, 0, 0, colors, isMirrored: false);
        return image;
    }

    private PartPicture DrawPart(FigurePart part, Matrix3x2 place)
    {
        PartPicture picture = new(grid);

        foreach (FigureLayer layer in part.Layers)
        {
            if (layer.Shape == FigureShape.Round)
            {
                DrawBall(picture, layer, place);
            }
            else
            {
                Plate.Draw(picture, grid, [ToPlateLayer(layer)], point => Vector2.Transform(point, place));
            }
        }

        picture.CleanEdges();
        return picture;
    }

    private static PlateLayer ToPlateLayer(FigureLayer layer)
    {
        return new PlateLayer
        {
            Material = layer.Material,
            Tone = layer.Tone!.Value,
            Shape = layer.Shape switch
            {
                FigureShape.Area => LayerShape.Area,
                FigureShape.Line => LayerShape.Line,
                _ => LayerShape.Pixels,
            },
            Points = layer.Points,
            Thickness = layer.Thickness,
        };
    }

    /// <summary>Goes from each pixel back to the ball as it is in the file, so it stays round and without gaps when it is turned.</summary>
    private void DrawBall(PartPicture picture, FigureLayer layer, Matrix3x2 place)
    {
        Vector2 middle = new(layer.Points[0][0], layer.Points[0][1]);
        Vector2 radius = new(layer.Points[1][0], layer.Points[1][1]);
        Matrix3x2.Invert(place, out Matrix3x2 back);
        Vector2[] corners =
        [
            .. new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) }
                .Select(corner => Vector2.Transform(middle + (corner * radius), place)),
        ];

        picture.Fill(corners, 0f, pixel =>
        {
            Vector2 fromMiddle = (Vector2.Transform(pixel, back) - middle) / radius;
            return fromMiddle.LengthSquared() > 1f ? null : new Ink(layer.Material, FindTone(fromMiddle, place));
        });
    }

    /// <summary>The light stays where it is when a ball turns, so the way that the surface faces is turned too.</summary>
    private Tone FindTone(Vector2 fromMiddle, Matrix3x2 place)
    {
        Vector2 turned = Vector2.TransformNormal(fromMiddle, place);
        Vector2 side = turned == Vector2.Zero ? Vector2.Zero : Vector2.Normalize(turned) * fromMiddle.Length();
        Vector3 normal = new(side, MathF.Sqrt(MathF.Max(0f, 1f - side.LengthSquared())));
        float brightness = Vector3.Dot(normal, light);

        return brightness > colors.Light.LightAbove ? Tone.Light
            : brightness < colors.Light.DarkBelow ? Tone.Dark
            : Tone.Middle;
    }
}
