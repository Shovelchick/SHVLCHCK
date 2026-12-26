using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Figures;

/// <summary>A small figure that is ready to give the place of every part in each picture.</summary>
internal sealed class Figure
{
    private readonly Dictionary<string, FigurePart> parts;
    private readonly Dictionary<(string Motion, string Part), PartMovement> movements = [];

    /// <param name="file">The file that describes it. <see cref="FigureCheck"/> must have found nothing wrong with it.</param>
    public Figure(FigureFile file)
    {
        File = file;
        parts = file.Parts.ToDictionary(part => part.Name);

        foreach ((string motionName, FigureMotion motion) in file.Motions)
        {
            int? loopFrames = motion.Repeats ? motion.Frames : null;

            foreach ((string partName, FigureTrack track) in motion.Moves)
            {
                IReadOnlyList<FigureKey> keys = track.Keys ?? motion.Moves[track.Like!].Keys!;
                movements.Add((motionName, partName), new PartMovement(keys, loopFrames, track.FramesLater ?? 0));
            }
        }
    }

    public FigureFile File { get; }

    /// <summary>Gives the parts that can be seen in a movement, from the back to the front.</summary>
    public IEnumerable<FigurePart> GetVisibleParts(string motionName)
    {
        IReadOnlyList<string>? shown = File.Motions[motionName].Shows;
        return File.Parts.Where(part => shown is null || shown.Contains(part.Name));
    }

    /// <summary>Gives the way from the points of a part to their places in a picture.</summary>
    public Matrix3x2 GetPlace(string motionName, string partName, float frame)
    {
        FigurePart part = parts[partName];
        Matrix3x2 change = movements.TryGetValue((motionName, partName), out PartMovement? movement)
            ? movement.GetChange(frame)
            : Matrix3x2.Identity;
        Matrix3x2 place = change * Matrix3x2.CreateTranslation(part.X, part.Y);
        return part.Parent is string parent ? place * GetPlace(motionName, parent, frame) : place;
    }
}
