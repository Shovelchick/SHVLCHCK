using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;
using Shvlchck.Games.DeepSett.Art.Solids;

namespace Shvlchck.Games.DeepSett.Art.Figures;

/// <summary>A part that is ready to be drawn. A pair in the file is two of them.</summary>
/// <param name="Name">The name, such as <c>right-ear</c>.</param>
/// <param name="Side">1 on its right side, -1 on its left side, and 0 in the middle.</param>
/// <param name="Parent">The part that it moves along with.</param>
/// <param name="At">Its place on the parent.</param>
/// <param name="Shape">Its shape.</param>
/// <param name="Limb">The leg or arm that begins here.</param>
/// <param name="LimbEnd">The name of the part where that ends.</param>
/// <param name="HasLine">Whether a line separates it from what is behind it.</param>
internal sealed record ReadyPart(
    string Name, int Side, string? Parent, Vector3 At, PartShape? Shape, FigureLimb? Limb, string? LimbEnd, bool HasLine);

/// <summary>Where a part is in one picture.</summary>
/// <param name="Axes">Its place, and which way it faces.</param>
/// <param name="Size">How many times larger than usual it is.</param>
internal readonly record struct PlacedPart(Axes Axes, float Size);

/// <summary>An animal or a villager that can take any pose of its movements.</summary>
internal sealed class Figure
{
    private const string RightName = "right-";
    private const string LeftName = "left-";

    private readonly Dictionary<string, Dictionary<string, PartCurves>> curvesByMotion;

    /// <param name="file">What it is made of, without mistakes.</param>
    public Figure(FigureFile file)
    {
        File = file;
        HashSet<string> pairs = [.. file.Parts.Where(part => part.IsPair == true).Select(part => part.Name)];
        Parts = [.. file.Parts.SelectMany(part => part.IsPair == true ? [Create(part, 1, pairs), Create(part, -1, pairs)] : new[] { Create(part, 0, pairs) })];
        curvesByMotion = file.Motions.ToDictionary(motion => motion.Key, motion => CreateCurves(motion.Value));
    }

    public FigureFile File { get; }

    public IReadOnlyList<ReadyPart> Parts { get; }

    /// <summary>Finds where every part is.</summary>
    /// <param name="motion">The movement.</param>
    /// <param name="frame">The picture.</param>
    /// <param name="view">The side to which it looks.</param>
    public IReadOnlyDictionary<string, PlacedPart> Place(string motion, int frame, View view)
    {
        // The axes of a person look to the right of the picture, and the first view looks down.
        const float RightDegrees = 90f;
        Axes ground = Axes.Person.TurnLeft(view.Degrees - RightDegrees);
        Dictionary<string, PlacedPart> placed = [];

        foreach (ReadyPart part in Parts)
        {
            PartPose pose = FindPose(curvesByMotion[motion], part, frame);
            Axes own = Axes.Person.TurnLeft(pose.Turn).TiltUp(pose.Tilt).LeanRight(pose.Lean) with { Place = part.At + pose.Move };
            placed.Add(part.Name, new PlacedPart(own.MoveInto(part.Parent is string parent ? placed[parent].Axes : ground), pose.Size));
        }

        return placed;
    }

    /// <summary>Gives the names with which a movement can name a part.</summary>
    public static IEnumerable<string> GetNames(FigurePart part)
    {
        return part.IsPair == true ? [part.Name, RightName + part.Name, LeftName + part.Name] : [part.Name];
    }

    private static ReadyPart Create(FigurePart part, int side, HashSet<string> pairs)
    {
        Vector3 at = PartShape.ReadPlace(part.At);
        SolidPart? shape = side < 0 && part.Shape is not null ? Mirror(part.Shape) : part.Shape;
        return new ReadyPart(
            GetName(part.Name, side),
            side,
            part.Parent is string parent ? GetNameOnSide(parent) : null,
            side < 0 ? at with { Z = -at.Z } : at,
            shape is null ? null : new PartShape(shape),
            part.Limb,
            part.Limb is null ? null : GetNameOnSide(part.Limb.To),
            part.HasLine != false);

        string GetNameOnSide(string name)
        {
            return pairs.Contains(name) ? GetName(name, side) : name;
        }
    }

    private static string GetName(string name, int side)
    {
        return side switch
        {
            > 0 => RightName + name,
            < 0 => LeftName + name,
            _ => name,
        };
    }

    private static PartPose FindPose(Dictionary<string, PartCurves> curves, ReadyPart part, int frame)
    {
        if (curves.TryGetValue(part.Name, out PartCurves? own))
        {
            return own.GetPose(frame);
        }

        string sharedName = part.Side == 0 ? part.Name : part.Name[(part.Name.IndexOf('-') + 1)..];
        PartPose pose = curves.TryGetValue(sharedName, out PartCurves? shared) ? shared.GetPose(frame) : PartPose.Still;
        return part.Side < 0 ? pose.Mirror() : pose;
    }

    private static Dictionary<string, PartCurves> CreateCurves(FigureMotion motion)
    {
        int? loopFrames = motion.Repeats ? motion.Frames : null;
        return motion.Moves.ToDictionary(
            move => move.Key,
            move => new PartCurves(move.Value.Keys ?? motion.Moves[move.Value.Like!].Keys!, loopFrames, move.Value.FramesLater ?? 0));
    }

    private static SolidPart Mirror(SolidPart part)
    {
        return new SolidPart
        {
            Layers = [.. part.Layers.Select(Mirror)],
            Pixels = [.. part.Pixels.Select(pixels => pixels with { At = MirrorPlace(pixels.At) })],
        };
    }

    private static SolidLayer Mirror(SolidLayer layer)
    {
        return layer with
        {
            Balls = MirrorAll(layer.Balls, ball => ball with { At = MirrorPlace(ball.At) }),
            Cuts = MirrorAll(layer.Cuts, ball => ball with { At = MirrorPlace(ball.At) }),
            Plates = MirrorAll(layer.Plates, plate => plate with { Corners = [.. plate.Corners.Select(corner => new[] { corner[0], -corner[1] })] }),
            Sticks = MirrorAll(layer.Sticks, stick => stick with { Points = [.. stick.Points.Select(MirrorPlace)] }),
        };
    }

    private static IReadOnlyList<T>? MirrorAll<T>(IReadOnlyList<T>? shapes, Func<T, T> mirror)
    {
        return shapes is null ? null : [.. shapes.Select(mirror)];
    }

    private static IReadOnlyList<float> MirrorPlace(IReadOnlyList<float> place)
    {
        return [place[0], place[1], -place[2]];
    }
}
