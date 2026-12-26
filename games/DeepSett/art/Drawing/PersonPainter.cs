using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Games.DeepSett.Art.Solids;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Art.Drawing;

/// <summary>Draws the person as she is seen in one picture.</summary>
internal sealed class PersonPainter
{
    private readonly PuppetFile puppet;
    private readonly ColorsFile colors;
    private readonly PixelGrid grid;
    private readonly SolidPainter painter;
    private readonly PartShape boot;
    private readonly PartShape bootTip;
    private readonly PartShape head;
    private readonly PartShape shovel;
    private readonly ThicknessProfile body;
    private readonly ThicknessProfile neck;
    private readonly ThicknessProfile leg;
    private readonly ThicknessProfile arm;
    private readonly ThicknessProfile[] hair;

    /// <param name="puppet">The shapes of her parts.</param>
    /// <param name="colors">The colors.</param>
    /// <param name="frame">The size of the picture.</param>
    public PersonPainter(PuppetFile puppet, ColorsFile colors, FrameSize frame)
    {
        this.puppet = puppet;
        this.colors = colors;
        grid = new PixelGrid(frame);
        painter = new SolidPainter(grid, puppet.Slant, colors.Light);
        boot = new PartShape(puppet.Boot);
        bootTip = new PartShape(puppet.BootTip);
        head = new PartShape(puppet.Head);
        shovel = new PartShape(puppet.Shovel.Shape);
        body = ThicknessProfile.FromTable(puppet.Body.Thickness);
        neck = ThicknessProfile.FromTable(puppet.Neck.Thickness);
        leg = ThicknessProfile.FromTable(puppet.Leg.Thickness);
        arm = ThicknessProfile.FromTable(puppet.Arm.Thickness);
        hair = [.. puppet.Hair.Select(part => ThicknessProfile.FromJoints(part.Thickness))];
    }

    public Image Draw(PosedPicture posed)
    {
        Skeleton skeleton = posed.Skeleton;
        PersonPicture picture = new(grid, puppet.LineDepth);
        picture.Add(DrawBody(skeleton));
        picture.Add(DrawNeck(skeleton));
        picture.Add(DrawHead(skeleton.Head, posed.HasClosedEyes));
        picture.Add(DrawLeg(skeleton.RightLeg, skeleton.Hips.Place, side: 1f));
        picture.Add(DrawLeg(skeleton.LeftLeg, skeleton.Hips.Place, side: -1f));
        picture.Add(DrawArm(skeleton.RightArm, skeleton.Chest.Place, side: 1f));
        picture.Add(DrawArm(skeleton.LeftArm, skeleton.Chest.Place, side: -1f));
        picture.Add(DrawShovel(skeleton.Shovel));

        for (int index = 0; index < hair.Length; index++)
        {
            picture.Add(DrawHair(puppet.Hair[index], hair[index], posed.Hair[index], skeleton.Head));
        }

        if (StreakPainter.Draw(puppet.Streak, posed.Shovels, grid, painter) is SeenPart streak)
        {
            picture.Add(streak);
        }

        return picture.Paint(colors);
    }

    private SeenPart DrawBody(Skeleton skeleton)
    {
        SeenPart part = new(grid);
        Vector3 middleFront = Vector3.Normalize(skeleton.Chest.Forward + skeleton.Hips.Forward);
        RoundSolid solid = CreateRound(
            puppet.Body,
            body,
            [skeleton.Chest.Place, skeleton.Waist, skeleton.Hips.Place],
            [skeleton.Chest.Forward, middleFront, skeleton.Hips.Forward]);
        DrawRound(part, puppet.Body, solid, shade: 0f, side: 1f);
        return part;
    }

    private SeenPart DrawNeck(Skeleton skeleton)
    {
        const float ShadeUnderChin = 0.35f;
        SeenPart part = new(grid) { OpenPlace = new OpenPlace(painter.Project(skeleton.Chest.Place), puppet.Neck.OpenStart) };
        RoundSolid solid = CreateRound(
            puppet.Neck, neck, [skeleton.Chest.Place, skeleton.Head.Place], [skeleton.Chest.Forward, skeleton.Head.Forward]);
        DrawRound(part, puppet.Neck, solid, ShadeUnderChin, side: 1f);
        return part;
    }

    /// <summary>The head moves by whole pixels, so the face does not flicker while she breathes or runs.</summary>
    private SeenPart DrawHead(Axes axes, bool hasClosedEyes)
    {
        SeenPart part = new(grid);
        Vector2 seen = painter.Project(axes.Place);
        Vector3 toWholePixel = new(MathF.Round(seen.X) - seen.X, MathF.Round(seen.Y) - seen.Y, 0f);
        axes = axes with { Place = axes.Place + toWholePixel };
        painter.Draw(part, new LayeredSolid(head, axes), shade: 0f);
        part.CleanEdges();
        DrawPixels(part, head, axes, hasClosedEyes);
        return part;
    }

    /// <param name="joints">The joints.</param>
    /// <param name="middle">The middle between the hips.</param>
    /// <param name="side">1 for the right leg, and -1 for the left one.</param>
    private SeenPart DrawLeg(LegJoints joints, Vector3 middle, float side)
    {
        float shade = GetShade(joints.Hip, middle, puppet.Bones.HipWidth);
        SeenPart part = new(grid) { OpenPlace = new OpenPlace(painter.Project(joints.Hip), puppet.Leg.OpenStart) };
        RoundSolid solid = CreateRound(
            puppet.Leg, leg, [joints.Hip, joints.Knee, joints.Ankle], [joints.Front, joints.Front, joints.Boot.Forward], hasFlatStart: true);
        DrawRound(part, puppet.Leg, solid, shade, side);
        painter.Draw(part, new LayeredSolid(boot, joints.Boot), shade);
        painter.Draw(part, new LayeredSolid(bootTip, joints.BootTip), shade);
        part.CleanEdges();
        DrawPixels(part, boot, joints.Boot, hasClosedEyes: false);
        DrawPixels(part, bootTip, joints.BootTip, hasClosedEyes: false);
        return part;
    }

    private SeenPart DrawArm(ArmJoints joints, Vector3 middle, float side)
    {
        SeenPart part = new(grid) { OpenPlace = new OpenPlace(painter.Project(joints.Shoulder), puppet.Arm.OpenStart) };
        RoundSolid solid = CreateRound(puppet.Arm, arm, [joints.Shoulder, joints.Elbow, joints.Hand], [joints.Front, joints.Front, joints.Front]);
        DrawRound(part, puppet.Arm, solid, GetShade(joints.Shoulder, middle, puppet.Bones.ShoulderWidth), side);
        part.CleanEdges();
        return part;
    }

    private SeenPart DrawShovel(Axes axes)
    {
        SeenPart part = new(grid);
        painter.Draw(part, new LayeredSolid(shovel, axes), shade: 0f);
        part.CleanEdges();
        return part;
    }

    private SeenPart DrawHair(HairPart shape, ThicknessProfile profile, IReadOnlyList<Vector3> joints, Axes headAxes)
    {
        SeenPart part = new(grid);
        RoundSolid solid = new(
            [.. joints], [.. joints.Select(_ => headAxes.Forward)], profile, along => ThicknessTable.GetMaterial(shape.Bands, along));
        painter.Draw(part, solid, shade: 0f);
        part.CleanEdges();
        return part;
    }

    /// <summary>What is on the far side of her body gets less light, so that two legs beside each other can be told apart.</summary>
    private float GetShade(Vector3 joint, Vector3 middle, float distance)
    {
        return puppet.FarSideShade * Math.Clamp((middle.Z - joint.Z) / distance, 0f, 1f);
    }

    private static RoundSolid CreateRound(
        RoundPart shape, ThicknessProfile profile, Vector3[] joints, Vector3[] fronts, bool hasFlatStart = false)
    {
        return new RoundSolid(joints, fronts, profile, along => ThicknessTable.GetMaterial(shape.Bands, along), hasFlatStart);
    }

    private void DrawRound(SeenPart part, RoundPart shape, RoundSolid solid, float shade, float side)
    {
        painter.Draw(part, solid, shade);

        foreach (SurfaceLine line in shape.Lines)
        {
            for (int index = 0; index + 1 < line.Points.Count; index++)
            {
                if (FindOnSurface(line.Points[index]) is Vector2 from && FindOnSurface(line.Points[index + 1]) is Vector2 to)
                {
                    part.Picture.DrawLineInside(from, to, new Ink(line.Material, line.Tone));
                }
            }
        }

        Vector2? FindOnSurface(IReadOnlyList<float> point)
        {
            const float InsideEdge = 0.92f;
            RoundPlace surface = solid.GetSurface(point[0], point[1] * side);
            return painter.IsTowardViewer(surface.FromMiddle)
                ? painter.Project(solid.GetMiddle(point[0]) + (surface.FromMiddle * InsideEdge))
                : null;
        }
    }

    private void DrawPixels(SeenPart part, PartShape shape, Axes axes, bool hasClosedEyes)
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
}
