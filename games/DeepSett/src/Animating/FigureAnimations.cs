using Shvlchck.Animation;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>All animations of an animal or a villager, by movement and side.</summary>
internal sealed class FigureAnimations
{
    private readonly Dictionary<(string Motion, int Side), string> names = [];

    private FigureAnimations(AnimationSheet sheet, IReadOnlyList<string> motions, IReadOnlyList<SeenSide> sides)
    {
        Sheet = sheet;

        foreach (string motion in motions)
        {
            foreach (SeenSide side in sides)
            {
                names.Add((motion, side.Index), NameOf(motion, side));
            }
        }
    }

    public AnimationSheet Sheet { get; }

    /// <summary>Reads the file, and checks that no animation is missing.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file, such as <c>animations/rat.json</c>.</param>
    /// <param name="motions">The movements that it needs.</param>
    /// <param name="sides">The sides from which it needs each of them.</param>
    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static FigureAnimations Load(GameData data, string fileName, IReadOnlyList<string> motions, IReadOnlyList<SeenSide> sides)
    {
        AnimationSheet sheet = AnimationSheet.Load(data, fileName, [.. motions.SelectMany(motion => sides.Select(side => NameOf(motion, side)))]);
        return new FigureAnimations(sheet, motions, sides);
    }

    /// <summary>Gives the name of the animation of a movement from a side.</summary>
    public string GetName(string motion, SeenSide side)
    {
        return names[(motion, side.Index)];
    }

    private static string NameOf(string motion, SeenSide side)
    {
        return $"{motion}-{side.Name}";
    }
}
