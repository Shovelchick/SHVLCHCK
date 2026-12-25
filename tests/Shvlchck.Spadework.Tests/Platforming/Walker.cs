using System.Numerics;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.Platforming;

/// <summary>A character in a test map, and the buttons that it is told to hold.</summary>
internal sealed class Walker
{
    private readonly PlatformerCharacter character;
    private bool wasJumpHeld;

    public Walker(TileMap map, CharacterFeel feel, float x, float y, int stepsPerSecond = TestFeel.StepsPerSecond)
    {
        Assert.Null(PlatformerCharacter.FindMistake(feel, stepsPerSecond));
        Assert.True(TileBox.Fits(map, feel.Size.TilesWide, feel.Size.TilesHigh, new Vector2(x, y)));
        character = new PlatformerCharacter(map, feel, new Vector2(x, y), stepsPerSecond);
    }

    public Vector2 Feet => character.Feet;

    public Vector2 Speed => character.Speed;

    public bool IsOnGround => character.IsOnGround;

    public bool FacesRight => character.FacesRight;

    /// <summary>Goes on for some steps with the same buttons. The jump button is pressed when it was not held before.</summary>
    public Walker Hold(int steps, float direction = 0f, bool jump = false, float down = 0f)
    {
        for (int step = 0; step < steps; step++)
        {
            character.Step(new CharacterInput(direction, IsJumpPressed: jump && !wasJumpHeld, IsJumpHeld: jump, down));
            wasJumpHeld = jump;
        }

        return this;
    }

    /// <summary>Goes on until something is true, and says after how many steps it was.</summary>
    public int HoldUntil(Func<bool> isDone, float direction = 0f, bool jump = false)
    {
        const int MostSteps = 3000;

        for (int steps = 0; steps < MostSteps; steps++)
        {
            if (isDone())
            {
                return steps;
            }

            Hold(1, direction, jump);
        }

        throw new InvalidOperationException($"It never happened. The character is at {Feet}.");
    }
}
