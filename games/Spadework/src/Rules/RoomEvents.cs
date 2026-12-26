using System.Numerics;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>What can happen in a room. Sounds, effects and tests follow these.</summary>
internal enum RoomEventKind
{
    /// <summary>The hero jumped off the ground.</summary>
    Jumped,

    /// <summary>The hero came down on the ground.</summary>
    Landed,

    /// <summary>The hero began to swing the shovel.</summary>
    DigStarted,

    /// <summary>The blade took a tile of loose earth away.</summary>
    LooseEarthDug,

    /// <summary>The blade hit ground that never breaks.</summary>
    HardGroundHit,

    /// <summary>The hero jumped on a creature and removed it.</summary>
    CreatureStomped,

    /// <summary>Something hurt the hero, and she goes on.</summary>
    Hurt,

    /// <summary>That was the last hit, so the hero went back to the checkpoint. The place is where it happened.</summary>
    Beaten,

    /// <summary>The hero fell out of the level and went back to the checkpoint. The place is where it happened.</summary>
    Fell,

    /// <summary>The hero collected a seed.</summary>
    SeedCollected,

    /// <summary>The hero found the golden egg.</summary>
    GoldenEggCollected,

    /// <summary>The hero will come back to this checkpoint from now on.</summary>
    CheckpointReached,

    /// <summary>The hero reached the exit.</summary>
    LevelFinished,
}

/// <summary>Something that happened.</summary>
/// <param name="Kind">What it was.</param>
/// <param name="Place">Where it was, in tiles.</param>
/// <param name="Step">In which step of the room, counted from 1.</param>
internal readonly record struct RoomEvent(RoomEventKind Kind, Vector2 Place, int Step);

/// <summary>What happened in the last step, and the last few things before it.</summary>
internal sealed class RoomEvents
{
    /// <summary>Enough for a report to show how something came about.</summary>
    private const int MostRemembered = 12;

    private readonly List<RoomEvent> current = new(MostRemembered);
    private readonly Queue<RoomEvent> recent = new(MostRemembered);

    /// <summary>Gets what happened in the last step, in its order.</summary>
    public IReadOnlyList<RoomEvent> Current => current;

    /// <summary>Gets the last few things that happened, from the oldest to the newest.</summary>
    public IReadOnlyCollection<RoomEvent> Recent => recent;

    /// <summary>Gets how many steps there were.</summary>
    public int StepCount { get; private set; }

    public void BeginStep()
    {
        StepCount++;
        current.Clear();
    }

    public void Add(RoomEventKind kind, Vector2 place)
    {
        RoomEvent roomEvent = new(kind, place, StepCount);
        current.Add(roomEvent);

        if (recent.Count == MostRemembered)
        {
            recent.Dequeue();
        }

        recent.Enqueue(roomEvent);
    }
}
