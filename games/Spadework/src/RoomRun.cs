using Shvlchck.Games.Spadework.Platforming;

namespace Shvlchck.Games.Spadework;

/// <summary>The character in a room, from the start on. Falling out of the room leads back to the start.</summary>
/// <param name="level">The room.</param>
/// <param name="feel">How the character moves.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
internal sealed class RoomRun(Level level, CharacterFeel feel, int stepsPerSecond)
{
    public Level Level { get; } = level;

    public CharacterFeel Feel { get; } = feel;

    public PlatformerCharacter Character { get; private set; } = new(level.Map, feel, level.Start, stepsPerSecond);

    /// <summary>Gets how often the character fell out of the room.</summary>
    public int FallCount { get; private set; }

    public void Step(CharacterInput input)
    {
        Character.Step(input);

        // Nothing holds the character below the map, so it would fall forever.
        if (Character.Feet.Y < -Feel.Size.TilesHigh)
        {
            FallCount++;
            Character = new PlatformerCharacter(Level.Map, Feel, Level.Start, stepsPerSecond);
        }
    }
}
