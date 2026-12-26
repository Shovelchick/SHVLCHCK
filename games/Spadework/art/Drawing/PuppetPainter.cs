using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;

namespace Shvlchck.Games.Spadework.Art.Drawing;

/// <summary>Draws the puppet from the back to the front.</summary>
internal sealed class PuppetPainter(PuppetFile puppet, ColorsFile colors)
{
    /// <summary>From this angle on, the face is seen from the front.</summary>
    private const float HeadFromFrontAngle = 50f;

    /// <summary>No round part is thicker than this. It only decides which pixels are looked at.</summary>
    private const float MostThickness = 20f;

    private readonly PixelGrid grid = new(puppet.Frame);
    private readonly Vector3 light = Vector3.Normalize(new Vector3(colors.Light.X, colors.Light.Y, colors.Light.Z));

    public PuppetPicture Draw(PosedPicture posed)
    {
        Skeleton skeleton = posed.Skeleton;
        PuppetPicture picture = new(grid);

        bool isSeenFromFront = MathF.Abs(skeleton.HeadTurn) >= HeadFromFrontAngle;

        if (isSeenFromFront)
        {
            AddHair(picture, posed.Hair);
        }

        AddArm(picture, skeleton.FarArm, isNear: false);
        AddLeg(picture, skeleton.FarLeg, skeleton.FootScale, isNear: false);
        AddBody(picture, skeleton);
        AddLeg(picture, skeleton.NearLeg, skeleton.FootScale, isNear: true);
        AddNeck(picture, skeleton);

        if (!isSeenFromFront)
        {
            AddHair(picture, posed.Hair);
        }

        AddHead(picture, skeleton, isSeenFromFront ? puppet.HeadFromFront : puppet.HeadFromSide, posed.HasClosedEyes);
        AddShovel(picture, skeleton.Shovel);
        AddArm(picture, skeleton.NearArm, isNear: true);
        return picture;
    }

    private void AddArm(PuppetPicture picture, ArmJoints arm, bool isNear)
    {
        PartPicture part = new(grid);
        DrawTube(part, puppet.Arm, [arm.Shoulder, arm.Elbow, arm.Hand], isNear);
        picture.Add(part, openPlace: new OpenPlace(arm.Shoulder, puppet.Arm.OpenStart));
    }

    private void AddLeg(PuppetPicture picture, LegJoints leg, float footScale, bool isNear)
    {
        PartPicture part = new(grid);
        DrawTube(part, puppet.Leg, [leg.Hip, leg.Knee, leg.Ankle], isNear, hasRoundStart: false);
        Plate.Draw(part, grid, puppet.Foot.Layers.Select(layer => isNear ? layer : Darken(layer)), MoveFootPoint);
        part.CleanEdges();
        picture.Add(part, openPlace: new OpenPlace(leg.Hip, puppet.Leg.OpenStart));

        Vector2 MoveFootPoint(Vector2 point)
        {
            Vector2 bent = point.X > 0f ? Skeleton.Rotate(point, leg.ToeBend) : point;
            return leg.Ball + Skeleton.Rotate(new Vector2(bent.X * footScale, bent.Y), leg.Tilt);
        }
    }

    private void AddBody(PuppetPicture picture, Skeleton skeleton)
    {
        const float HipsAlong = 2f;
        PartPicture part = new(grid);
        Vector2[] joints = [skeleton.Neck, skeleton.Waist, skeleton.Hips];
        Tube tube = new(joints, GetThickness);
        part.Fill(joints, MostThickness, place => tube.Find(place) is TubePlace found
            ? Shade(ThicknessTable.GetMaterial(puppet.Body.Bands, found.Along), found.Normal, isNear: true)
            : null);

        foreach (Mark mark in puppet.Body.Marks)
        {
            for (int index = 0; index + 1 < mark.Points.Count; index++)
            {
                if (FindPlaceOnBody(mark.Points[index]) is Vector2 from && FindPlaceOnBody(mark.Points[index + 1]) is Vector2 to)
                {
                    part.DrawLineInside(from, to, new Ink(mark.Material, mark.Tone));
                }
            }
        }

        picture.Add(part);

        // The body is an oval from above, so its edge moves out when the wide side turns to the viewer.
        float GetThickness(float along, bool isFront)
        {
            float turn = GetTurn(along);
            float depth = ThicknessTable.Get(puppet.Body.Thickness, along, isFront ? 1 : 2) * Skeleton.Cos(turn);
            float width = ThicknessTable.Get(puppet.Body.Thickness, along, 3) * Skeleton.Sin(turn);
            return MathF.Sqrt((depth * depth) + (width * width));
        }

        float GetTurn(float along)
        {
            return float.Lerp(skeleton.ShoulderTurn, skeleton.HipTurn, Math.Clamp(along / HipsAlong, 0f, 1f));
        }

        Vector2? FindPlaceOnBody(IReadOnlyList<float> point)
        {
            // At 0 degrees a point faces where the person looks. It is hidden when it faces away from the viewer.
            float towardViewer = GetTurn(point[0]) + point[1];
            return Skeleton.Sin(towardViewer) < -0.05f ? null : tube.GetPlace(point[0], Skeleton.Cos(towardViewer) * 0.95f);
        }
    }

    private void AddNeck(PuppetPicture picture, Skeleton skeleton)
    {
        PartPicture part = new(grid);
        DrawTube(part, puppet.Neck, [skeleton.Neck, skeleton.Head], isNear: false);
        picture.Add(part, openPlace: new OpenPlace(skeleton.Neck, puppet.Neck.OpenStart));
    }

    private void AddHair(PuppetPicture picture, IReadOnlyList<IReadOnlyList<Vector2>> hair)
    {
        foreach ((HairPart hairPart, IReadOnlyList<Vector2> joints) in puppet.Hair.Zip(hair))
        {
            PartPicture part = new(grid);
            Tube tube = new(joints, (along, _) => GetHairThickness(hairPart, along));
            part.Fill(joints, MostThickness, place => tube.Find(place) is TubePlace found ? Shade(hairPart.Material, found.Normal, isNear: true) : null);
            picture.Add(part, hairPart.HasLine);
        }
    }

    private void AddHead(PuppetPicture picture, Skeleton skeleton, PlatePart head, bool hasClosedEyes)
    {
        PartPicture part = new(grid);

        // The head moves by whole pixels, so the face does not flicker while she breathes or runs.
        Vector2 place = new(MathF.Round(skeleton.Head.X), MathF.Round(skeleton.Head.Y));
        Plate.Draw(part, grid, head.Layers, point => place + Skeleton.Rotate(point, skeleton.HeadTilt), hasClosedEyes);
        picture.Add(part);
    }

    private void AddShovel(PuppetPicture picture, ShovelLine shovel)
    {
        PartPicture part = new(grid);
        Plate.Draw(part, grid, puppet.Shovel.Layers, point => shovel.GetPlace(point.X, point.Y));
        part.CleanEdges();
        picture.Add(part);
    }

    private void DrawTube(PartPicture part, TubePart shape, IReadOnlyList<Vector2> joints, bool isNear, bool hasRoundStart = true)
    {
        Tube tube = new(joints, (along, isFront) => ThicknessTable.Get(shape.Thickness, along, isFront ? 1 : 2), hasRoundStart);
        part.Fill(joints, MostThickness, place => tube.Find(place) is TubePlace found
            ? Shade(ThicknessTable.GetMaterial(shape.Bands, found.Along), found.Normal, isNear)
            : null);

        foreach (Mark mark in shape.Marks.Where(mark => isNear || mark.OnlyNear != true))
        {
            Ink ink = new(mark.Material, mark.Tone);

            for (int index = 0; index + 1 < mark.Points.Count; index++)
            {
                part.DrawLineInside(
                    tube.GetPlace(mark.Points[index][0], mark.Points[index][1]),
                    tube.GetPlace(mark.Points[index + 1][0], mark.Points[index + 1][1]),
                    isNear ? ink : ink.Darken());
            }
        }
    }

    private static float GetHairThickness(HairPart part, float along)
    {
        int index = Math.Min((int)along, part.Thickness.Count - 2);
        return float.Lerp(part.Thickness[index], part.Thickness[index + 1], along - index);
    }

    private static PlateLayer Darken(PlateLayer layer)
    {
        return layer with { Tone = new Ink(layer.Material, layer.Tone).Darken().Tone };
    }

    private Ink Shade(string material, Vector2 normal, bool isNear)
    {
        float towardViewer = MathF.Sqrt(MathF.Max(1f - normal.LengthSquared(), 0f));
        float brightness = Vector3.Dot(new Vector3(normal, towardViewer), light);
        Tone tone = brightness > colors.Light.LightAbove ? Tone.Light : brightness < colors.Light.DarkBelow ? Tone.Dark : Tone.Middle;
        Ink ink = new(material, tone);
        return isNear ? ink : ink.Darken();
    }
}
