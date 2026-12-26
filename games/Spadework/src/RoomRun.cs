using System.Numerics;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework;

/// <summary>The hero in a level, from the start to the exit, with everything that can happen on the way.</summary>
/// <remarks>
/// It knows nothing of pictures, sounds or keys. <see cref="Events"/> says what happened in each step. A new run begins with the level
/// as it was.
/// </remarks>
internal sealed class RoomRun
{
    private readonly RoomRules rules;
    private readonly int stepsPerSecond;
    private readonly MovingLedge[] ledges;
    private readonly MovingPlatform[] platforms;
    private readonly TouchSizes sizes;
    private Vector2 returnPlace;

    /// <param name="level">The level.</param>
    /// <param name="rules">How everything works.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public RoomRun(Level level, RoomRules rules, int stepsPerSecond)
    {
        this.rules = rules;
        this.stepsPerSecond = stepsPerSecond;
        Level = level;
        Map = level.Map.Copy();
        sizes = rules.Play.Touching;
        returnPlace = level.Start;
        platforms = [.. level.Contents.Platforms.Select(route => new MovingPlatform(route, stepsPerSecond))];
        ledges = [.. platforms.Select(platform => platform.Ledge)];
        Creatures = new CreatureGroup(level.Contents.Creatures, rules.Creatures, Map, stepsPerSecond);
        Collectables = new Collectables(Map, level.Contents, sizes);
        Digger = new Digger(Map, level.LooseEarth, rules.Play.Digging, rules.Feel.Size, Events, stepsPerSecond);
        Health = new Health(rules.Play.Hits, stepsPerSecond);
        Character = CreateCharacter();
    }

    /// <summary>Gets the level as it was at the start.</summary>
    public Level Level { get; }

    /// <summary>Gets how everything works.</summary>
    public RoomRules Rules => rules;

    /// <summary>Gets the ground as it is now, without the earth that she dug away.</summary>
    public TileMap Map { get; }

    /// <summary>Gets the hero's body. After she goes back to a checkpoint it is another one.</summary>
    public PlatformerCharacter Character { get; private set; }

    public Digger Digger { get; }

    public Health Health { get; }

    public Collectables Collectables { get; }

    public CreatureGroup Creatures { get; }

    public IReadOnlyList<MovingPlatform> Platforms => platforms;

    /// <summary>Gets what happened in the last step.</summary>
    public RoomEvents Events { get; } = new();

    /// <summary>Gets what she began in the last step, so that her animation can begin too.</summary>
    public HeroAction StartedAction { get; private set; }

    /// <summary>Gets whether she cannot run now, because she digs or was hurt.</summary>
    public bool IsHeld => Digger.Action != HeroAction.None || Health.IsWithoutControl;

    /// <summary>Gets which checkpoint she comes back to, as its place in the list of the level, or null for the start.</summary>
    public int? CheckpointIndex { get; private set; }

    /// <summary>Gets how often she fell out of the level.</summary>
    public int FallCount { get; private set; }

    /// <summary>Gets how often she took her last hit.</summary>
    public int BeatenCount { get; private set; }

    /// <summary>Gets how often she went back to a checkpoint or the start.</summary>
    public int ReturnCount => FallCount + BeatenCount;

    /// <summary>Gets whether she reached the exit. Nothing hurts her then, and she stays there.</summary>
    public bool IsFinished { get; private set; }

    public void Step(HeroInput input)
    {
        Events.BeginStep();
        Health.Step();
        MovePlatforms();
        Character.Step(ChooseMovement(input));
        Digger.StepOverHole(Character);
        ReportJump();
        Creatures.Step();
        StartedAction = FindStartedDigging();

        if (!IsFinished)
        {
            Touch(input);
            FallOut();
        }
    }

    private PlatformerCharacter CreateCharacter()
    {
        return new PlatformerCharacter(Map, rules.Feel, returnPlace, stepsPerSecond, ledges);
    }

    private void MovePlatforms()
    {
        foreach (MovingPlatform platform in platforms)
        {
            platform.Step();
        }
    }

    private CharacterInput ChooseMovement(HeroInput input)
    {
        return IsFinished || Health.IsWithoutControl ? default : Digger.Step(Character, input);
    }

    private void ReportJump()
    {
        if (Character.HasJumped)
        {
            Events.Add(RoomEventKind.Jumped, Character.PreviousFeet);
        }

        if (Character.HasLanded)
        {
            Events.Add(RoomEventKind.Landed, Character.Feet);
        }
    }

    private HeroAction FindStartedDigging()
    {
        for (int index = 0; index < Events.Current.Count; index++)
        {
            if (Events.Current[index].Kind == RoomEventKind.DigStarted)
            {
                return Digger.Action;
            }
        }

        return HeroAction.None;
    }

    private void Touch(HeroInput input)
    {
        TouchArea hero = TouchArea.At(Character.Feet, rules.Feel.Size.TilesWide, rules.Feel.Size.TilesHigh);
        Collectables.Collect(hero, Events);
        TouchCheckpoints(hero);
        TouchExit(hero);

        // One of them is enough to hurt her, and she can be somewhere else after that.
        if (!TouchCreatures(hero, input))
        {
            TouchSpikes(hero);
        }
    }

    private void TouchCheckpoints(TouchArea hero)
    {
        IReadOnlyList<Vector2> checkpoints = Level.Contents.Checkpoints;

        for (int index = 0; index < checkpoints.Count; index++)
        {
            if (index != CheckpointIndex && hero.Overlaps(TouchArea.At(checkpoints[index], sizes.Checkpoint)))
            {
                CheckpointIndex = index;
                returnPlace = checkpoints[index];
                Events.Add(RoomEventKind.CheckpointReached, returnPlace);
            }
        }
    }

    private void TouchExit(TouchArea hero)
    {
        if (Level.Contents.Exit is Vector2 exit && Character.IsOnGround && hero.Overlaps(TouchArea.At(exit, sizes.Exit)))
        {
            IsFinished = true;
            Digger.Cancel();
            Events.Add(RoomEventKind.LevelFinished, exit);
        }
    }

    /// <returns>Whether one hurt her.</returns>
    private bool TouchCreatures(TouchArea hero, HeroInput input)
    {
        for (int index = 0; index < Creatures.All.Count; index++)
        {
            Creature creature = Creatures.All[index];

            if (creature.IsGone || !creature.IsAlive || !hero.Overlaps(creature.Area))
            {
                continue;
            }

            if (ComesFromAbove(creature))
            {
                Stomp(creature, input);
            }
            else if (TryToHurt(creature.Feet.X))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// She jumps on a creature when she comes down on it. How the two moved in the last step counts, because a creature can also come
    /// up from below.
    /// </summary>
    private bool ComesFromAbove(Creature creature)
    {
        float previousTop = creature.PreviousFeet.Y + creature.Area.Top - creature.Area.Bottom;
        bool wasAbove = Character.PreviousFeet.Y >= previousTop - rules.Play.Stomping.TilesBelowTop;
        bool comesDown = Character.Feet.Y < Character.PreviousFeet.Y;
        return wasAbove && comesDown && !(Character.IsOnGround && !Character.HasLanded);
    }

    private void Stomp(Creature creature, HeroInput input)
    {
        StompingRules stomping = rules.Play.Stomping;
        bool isJumpHeld = input.Movement.IsJumpHeld;
        Creatures.Squash(creature);
        Character.Throw(
            isJumpHeld ? stomping.BounceTilesHighWithJump : stomping.BounceTilesHigh, Character.Speed.X, canBeCutShort: isJumpHeld);
        Events.Add(RoomEventKind.CreatureStomped, creature.Feet);
    }

    private void TouchSpikes(TouchArea hero)
    {
        IReadOnlyList<Vector2> spikes = Level.Contents.Spikes;

        for (int index = 0; index < spikes.Count; index++)
        {
            if (hero.Overlaps(TouchArea.At(spikes[index], sizes.Spikes)) && TryToHurt(spikes[index].X))
            {
                return;
            }
        }
    }

    /// <param name="fromX">Where what hurts her is. She is thrown away from it.</param>
    /// <returns>False when nothing can hurt her now.</returns>
    private bool TryToHurt(float fromX)
    {
        if (Health.IsSafe || IsFinished)
        {
            return false;
        }

        Digger.Cancel();

        if (Health.TakeHit())
        {
            BeatenCount++;
            GoBack(RoomEventKind.Beaten);
            return true;
        }

        bool isRightOfIt = Character.Feet.X > fromX || (Character.Feet.X == fromX && !Character.FacesRight);
        HitRules hits = rules.Play.Hits;
        Character.Throw(hits.ThrownTilesHigh, isRightOfIt ? hits.ThrownTilesPerSecond : -hits.ThrownTilesPerSecond);
        StartedAction = HeroAction.Hurt;
        Events.Add(RoomEventKind.Hurt, Character.Feet);
        return true;
    }

    private void FallOut()
    {
        // Nothing holds her below the map, so she would fall forever.
        if (Character.Feet.Y < -rules.Feel.Size.TilesHigh)
        {
            FallCount++;
            GoBack(RoomEventKind.Fell);
        }
    }

    private void GoBack(RoomEventKind reason)
    {
        Events.Add(reason, Character.Feet);
        Character = CreateCharacter();
        Digger.Cancel();
        Health.Restore();
        StartedAction = HeroAction.None;
    }
}
