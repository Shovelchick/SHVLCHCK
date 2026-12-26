using Shvlchck.Games.Spadework.Animation;

namespace Shvlchck.Games.Spadework.Creatures;

/// <summary>Shows the animation that has the name of what a creature does. It only watches the creature.</summary>
internal sealed class CreatureAnimator
{
    private readonly Creature creature;
    private CreatureAction shownAction;

    /// <param name="creature">Whom to watch.</param>
    /// <param name="animations">Its animations. All of <see cref="GetAnimationNames"/> must be there.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public CreatureAnimator(Creature creature, AnimationSet animations, int stepsPerSecond)
    {
        this.creature = creature;
        shownAction = creature.Action;
        Player = new AnimationPlayer(animations, GetName(creature.Action), stepsPerSecond);
    }

    /// <summary>Gets what plays the animation.</summary>
    public AnimationPlayer Player { get; }

    /// <summary>Gives the animations that a kind of creature needs.</summary>
    public static IReadOnlyList<string> GetAnimationNames(CreatureKind kind)
    {
        CreatureAction[] actions = kind switch
        {
            CreatureKind.Beetle => [CreatureAction.Walk, CreatureAction.Turn, CreatureAction.Squashed],
            CreatureKind.Frog =>
            [
                CreatureAction.Sit, CreatureAction.Crouch, CreatureAction.Rise, CreatureAction.Fall, CreatureAction.Land,
                CreatureAction.Turn, CreatureAction.Squashed,
            ],
            _ => [CreatureAction.Fly, CreatureAction.Turn, CreatureAction.Squashed],
        };
        return [.. actions.Select(GetName)];
    }

    /// <summary>Goes on by one step, after the creature did.</summary>
    public void Step()
    {
        if (creature.Action != shownAction)
        {
            shownAction = creature.Action;
            Player.Play(GetName(shownAction));
        }

        Player.Step(creature.WalkedDistance);
    }

    /// <summary>The names are written out, because making them from the enum would make garbage.</summary>
    private static string GetName(CreatureAction action)
    {
        return action switch
        {
            CreatureAction.Walk => "walk",
            CreatureAction.Turn => "turn",
            CreatureAction.Sit => "sit",
            CreatureAction.Crouch => "crouch",
            CreatureAction.Rise => "rise",
            CreatureAction.Fall => "fall",
            CreatureAction.Land => "land",
            CreatureAction.Fly => "fly",
            CreatureAction.Squashed => "squashed",
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "It has no animation."),
        };
    }
}
