using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>All animations of the hero, by movement and side.</summary>
internal sealed class HeroAnimations
{
    private readonly Dictionary<(string Motion, int Side), string> names = [];
    private readonly Dictionary<string, SeenMotion> motions = [];

    /// <param name="moving">Standing, walking and running.</param>
    /// <param name="actions">Everything else. Its pictures are larger, because the shovel reaches far.</param>
    private HeroAnimations(AnimationSheet moving, AnimationSheet actions)
    {
        Moving = moving;
        Actions = actions;

        foreach ((string motion, SeenSide side) in ListNeeded(HeroMotion.SeenFromFourSides, SeenSide.Main)
            .Concat(ListNeeded(HeroMotion.SeenFromAllSides, SeenSide.All)))
        {
            string name = $"{motion}-{side.Name}";
            names.Add((motion, side.Index), name);
            motions.Add(name, new SeenMotion(motion, side));
        }
    }

    public AnimationSheet Moving { get; }

    public AnimationSheet Actions { get; }

    /// <summary>Reads both files, and checks that no animation is missing.</summary>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static HeroAnimations Load(GameData data, HeroFile hero)
    {
        IEnumerable<string> moving = ListNames(HeroMotion.SeenFromFourSides.Except(HeroMotion.Actions), SeenSide.Main)
            .Concat(ListNames(HeroMotion.SeenFromAllSides, SeenSide.All));
        AnimationSheet actions = AnimationSheet.Load(data, hero.ActionAnimations, [.. ListNames(HeroMotion.Actions, SeenSide.Main)]);
        string[] mistakes = [.. FindMissingMoments(actions)];

        if (mistakes.Length > 0)
        {
            throw DataMistake.In(hero.ActionAnimations, mistakes);
        }

        return new HeroAnimations(AnimationSheet.Load(data, hero.MovingAnimations, [.. moving]), actions);
    }

    /// <summary>Gives the sheet that has a movement.</summary>
    public AnimationSheet GetSheet(string motion)
    {
        return HeroMotion.Actions.Contains(motion) ? Actions : Moving;
    }

    /// <summary>Says which movement an animation shows, and from which side.</summary>
    public SeenMotion Find(string name)
    {
        return motions[name];
    }

    /// <summary>Gives the name of the animation of a movement from a side.</summary>
    /// <param name="motion">The movement.</param>
    /// <param name="side">The side.</param>
    /// <param name="frame">
    /// The frame that shows. Some movements have their last frames only from the four main sides. The nearest one of them is used then.
    /// </param>
    public string GetName(string motion, SeenSide side, int frame = 0)
    {
        return names.TryGetValue((motion, side.Index), out string? name) && frame < GetSheet(motion)[name].FrameCount
            ? name
            : names[(motion, side.NearestMain.Index)];
    }

    /// <summary>Without these moments, the pictures of a fight could not follow its rules.</summary>
    private static IEnumerable<string> FindMissingMoments(AnimationSheet actions)
    {
        (string Motion, string Moment)[] needed =
        [
            (HeroMotion.Swing, HeroMotion.SwingMoment),
            (HeroMotion.Swing, HeroMotion.SwingOverMoment),
            (HeroMotion.Roll, HeroMotion.FootDownMoment),
        ];

        return needed
            .SelectMany(pair => ListNames([pair.Motion], SeenSide.Main).Select(name => (Name: name, pair.Moment)))
            .Where(pair => actions[pair.Name].FindFrame(pair.Moment) is null)
            .Select(pair => $"The animation '{pair.Name}' has no moment '{pair.Moment}'. Add it to its 'moments'.");
    }

    private static IEnumerable<(string Motion, SeenSide Side)> ListNeeded(IEnumerable<string> motions, IReadOnlyList<SeenSide> sides)
    {
        return motions.SelectMany(motion => sides.Select(side => (motion, side)));
    }

    private static IEnumerable<string> ListNames(IEnumerable<string> motions, IReadOnlyList<SeenSide> sides)
    {
        return ListNeeded(motions, sides).Select(needed => $"{needed.Motion}-{needed.Side.Name}");
    }
}

/// <summary>A movement seen from one side.</summary>
internal readonly record struct SeenMotion(string Motion, SeenSide Side);
