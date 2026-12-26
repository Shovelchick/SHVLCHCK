using System.Numerics;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Spadework.Tests.Platforming;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Rules;

/// <summary>Plays a level that a test draws, without the game around it. After every step she must be outside the ground.</summary>
internal sealed class RoomPlayer
{
    private readonly RoomRules rules;
    private readonly List<RoomEventKind> events = [];
    private bool wasJumpHeld;
    private bool wasDigHeld;

    public RoomPlayer(Level level, RoomRules? rules = null)
    {
        this.rules = rules ?? TestRules.All;
        Room = new RoomRun(level, this.rules, TestFeel.StepsPerSecond);
    }

    public RoomPlayer(params string[] rows)
        : this(RoomDrawing.Read(rows))
    {
    }

    public RoomRun Room { get; }

    public Vector2 Feet => Room.Character.Feet;

    /// <summary>Gets everything that has happened, in its order.</summary>
    public IReadOnlyList<RoomEventKind> Events => events;

    /// <summary>Makes a player in a level with platforms, which are the character 'P'.</summary>
    public static RoomPlayer WithPlatform(PlatformEntry platform, params string[] rows)
    {
        return new RoomPlayer(RoomDrawing.Read(rows, platform));
    }

    /// <summary>Goes on for some steps with the same buttons. A button is pressed when it was not held before.</summary>
    public RoomPlayer Hold(int steps, float direction = 0f, bool jump = false, float down = 0f, bool dig = false)
    {
        for (int step = 0; step < steps; step++)
        {
            CharacterInput movement = new(direction, IsJumpPressed: jump && !wasJumpHeld, IsJumpHeld: jump, down);
            Room.Step(new HeroInput(movement, IsDigPressed: dig && !wasDigHeld, IsDigHeld: dig));
            (wasJumpHeld, wasDigHeld) = (jump, dig);
            events.AddRange(Room.Events.Current.Select(roomEvent => roomEvent.Kind));
            AssertIsOutsideGround();
        }

        return this;
    }

    /// <summary>Goes on until something is true, and says after how many steps it was.</summary>
    public int HoldUntil(Func<bool> isDone, float direction = 0f, bool jump = false, float down = 0f, bool dig = false)
    {
        const int MostSteps = 2000;

        for (int steps = 0; steps < MostSteps; steps++)
        {
            if (isDone())
            {
                return steps;
            }

            Hold(1, direction, jump, down, dig);
        }

        throw new InvalidOperationException($"It never happened. She is at {Feet}.");
    }

    public int Count(RoomEventKind kind)
    {
        return events.Count(candidate => candidate == kind);
    }

    private void AssertIsOutsideGround()
    {
        CharacterSize size = rules.Feel.Size;
        Assert.False(
            GroundCheck.IsInsideGround(Room.Map, size.TilesWide, size.TilesHigh, Feet),
            $"She is inside the ground at {Feet}:\n{string.Join('\n', RoomReport.DrawSurroundings(Room))}");
    }
}
