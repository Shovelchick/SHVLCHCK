using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Drawing;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Games.DeepSett.Art.Solids;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Art.Figures;

/// <summary>Draws the pictures of a figure.</summary>
internal sealed class FigurePainter
{
    private readonly Figure figure;
    private readonly ColorsFile colors;
    private readonly PixelGrid grid;
    private readonly SolidPainter painter;
    private readonly SurfacePixelPainter pixelPainter;

    /// <param name="figure">The figure.</param>
    /// <param name="colors">The colors.</param>
    public FigurePainter(Figure figure, ColorsFile colors)
    {
        this.figure = figure;
        this.colors = colors;
        grid = new PixelGrid(figure.File.Frame);
        painter = new SolidPainter(grid, figure.File.Slant, colors.Light);
        pixelPainter = new SurfacePixelPainter(grid, painter);
    }

    /// <summary>Draws one picture of a movement, seen from one side.</summary>
    public Image Draw(string motion, int frame, View view)
    {
        IReadOnlyDictionary<string, PlacedPart> placed = figure.Place(motion, frame, view);
        bool hasClosedEyes = figure.File.Motions[motion].EyesClosed?.Any(times => frame >= times[0] && frame <= times[1]) == true;
        PersonPicture picture = new(grid, figure.File.LineDepth);

        foreach (ReadyPart part in figure.Parts.Where(part => placed[part.Name].Size > 0f))
        {
            float shade = FindShade(part, placed);

            if (part.Limb is FigureLimb limb)
            {
                picture.Add(DrawLimb(part, limb, placed[part.Name].Axes, placed[part.LimbEnd!].Axes.Place, shade));
            }

            if (part.Shape is PartShape shape)
            {
                picture.Add(DrawShape(part, shape, placed[part.Name], shade, hasClosedEyes));
            }
        }

        return picture.Paint(colors);
    }

    /// <summary>What is on the far side gets less light, so that two legs beside each other can be told apart.</summary>
    private float FindShade(ReadyPart part, IReadOnlyDictionary<string, PlacedPart> placed)
    {
        if (part.Side == 0 || part.At.Z == 0f)
        {
            return 0f;
        }

        // The way to its side points away from the viewer when its nearness is below 0.
        float nearness = placed[part.Name].Axes.Right.Z * part.Side;
        return figure.File.FarSideShade * Math.Clamp(-nearness, 0f, 1f);
    }

    private SeenPart DrawShape(ReadyPart ready, PartShape shape, PlacedPart placed, float shade, bool hasClosedEyes)
    {
        SeenPart part = new(grid) { HasLine = ready.HasLine };
        Axes axes = shape.Pixels.Count > 0 ? pixelPainter.MoveToWholePixel(placed.Axes) : placed.Axes;
        painter.Draw(part, new LayeredSolid(shape, axes, placed.Size), shade);
        part.CleanEdges();
        pixelPainter.Draw(part, shape, axes, hasClosedEyes);
        return part;
    }

    private SeenPart DrawLimb(ReadyPart ready, FigureLimb limb, Axes start, Vector3 end, float shade)
    {
        const float OpenAroundStart = 1.5f;
        SeenPart part = new(grid)
        {
            HasLine = ready.HasLine,
            OpenPlace = new OpenPlace(painter.Project(start.Place), limb.Thickness[0] + OpenAroundStart),
        };
        Vector3 joint = FindJoint(start, end, limb);
        DrawHalf(start.Place, joint, limb.Thickness[0], limb.Material);
        DrawHalf(joint, end, limb.Thickness[1], limb.LowerMaterial ?? limb.Material);
        part.CleanEdges();
        return part;

        void DrawHalf(Vector3 from, Vector3 to, float thickness, string material)
        {
            SolidPart half = new()
            {
                Layers = [new SolidLayer { Material = material, Sticks = [new Stick { Points = [ToNumbers(from), ToNumbers(to)], Thickness = thickness }] }],
                Pixels = [],
            };
            painter.Draw(part, new LayeredSolid(new PartShape(half), Axes.Person), shade);
        }
    }

    /// <summary>Finds the knee or the elbow. Both halves are equally long, so it is beside the middle of the way to the end.</summary>
    private static Vector3 FindJoint(Axes start, Vector3 end, FigureLimb limb)
    {
        Vector3 way = end - start.Place;
        float half = limb.Length / 2f;
        float aside = MathF.Sqrt(MathF.Max((half * half) - (way.LengthSquared() / 4f), 0f));
        Vector3 bend = limb.BendsBack == true ? -start.Forward : start.Forward;
        Vector3 across = bend - (way * (Vector3.Dot(bend, way) / MathF.Max(way.LengthSquared(), 1f)));
        return start.Place + (way / 2f) + (across.LengthSquared() > 0f ? Vector3.Normalize(across) * aside : Vector3.Zero);
    }

    private static float[] ToNumbers(Vector3 place)
    {
        return [place.X, place.Y, place.Z];
    }
}
