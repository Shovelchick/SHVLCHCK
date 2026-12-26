using System.Numerics;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>Runs to the right, and jumps in front of every wall and every gap.</summary>
/// <param name="game">The game to play.</param>
internal sealed class AutomaticPlayer(HeadlessGame<SpadeworkGame> game)
{
    /// <summary>How far in front of her she looks, in tiles.</summary>
    private const float Sight = 1f;

    /// <summary>Long enough for the highest jump.</summary>
    private const int JumpSteps = 26;

    private int jumpStepsLeft;

    /// <summary>Plays one step.</summary>
    public void Step()
    {
        PlatformerCharacter character = game.Game.Room.Character;

        if (jumpStepsLeft > 0)
        {
            jumpStepsLeft--;
        }
        else if (character.IsOnGround && IsJumpNeeded(game.Game.Room.Level.Map, character.Feet))
        {
            jumpStepsLeft = JumpSteps;
        }

        game.Play(jumpStepsLeft > 0 ? "hold move-right and jump for 1 step" : "hold move-right for 1 step");
    }

    private static bool IsJumpNeeded(TileMap map, Vector2 feet)
    {
        int column = (int)MathF.Floor(feet.X + Sight);
        int row = (int)MathF.Floor(feet.Y + 0.01f);

        // The end of the level counts as a wall, but there is nothing behind it.
        bool isWall = column < map.Columns && map.GetShape(column, row) == TileShape.Solid && map.GetShape(column - 1, row) == TileShape.Empty;
        bool isGap = Enumerable.Range(0, row).All(lowerRow => map.GetShape(column, lowerRow) == TileShape.Empty);
        return isWall || isGap;
    }
}
