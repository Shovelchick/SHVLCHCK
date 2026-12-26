using System.Numerics;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>
/// Runs to the right. It jumps in front of every wall, gap, spike and creature, and rides on the platforms that are in its way.
/// </summary>
/// <param name="game">The game to play.</param>
internal sealed class AutomaticPlayer(HeadlessGame<SpadeworkGame> game)
{
    /// <summary>How far in front of her she looks for ground, in tiles.</summary>
    private const float Sight = 1f;

    /// <summary>A little farther, so that she stops before she would jump.</summary>
    private const float SightForPlatforms = 1.2f;

    /// <summary>How far away a creature is when she jumps, in tiles. She is above it when they meet.</summary>
    private const float SightForCreatures = 2.5f;

    /// <summary>Long enough for the highest jump.</summary>
    private const int JumpSteps = 26;

    private const string Run = "hold move-right for 1 step";
    private const string RunAndJump = "hold move-right and jump for 1 step";
    private const string Wait = "wait 1 step";

    private int jumpStepsLeft;

    private RoomRun Room => game.Game.Room;

    private Vector2 Feet => Room.Character.Feet;

    /// <summary>Plays one step.</summary>
    public void Step()
    {
        game.Play(ChooseButtons());
    }

    private string ChooseButtons()
    {
        if (jumpStepsLeft > 0)
        {
            jumpStepsLeft--;
            return RunAndJump;
        }

        if (!Room.Character.IsOnGround)
        {
            return Run;
        }

        if (FindPlatformBelow() is MovingLedge platform)
        {
            return IsAtMiddle(platform) && !IsGroundBehind(platform) ? Wait : Run;
        }

        if (FindPlatformInFront() is bool isPlatformThere)
        {
            return isPlatformThere ? Run : Wait;
        }

        if (IsJumpNeeded(Room.Map) || IsCreatureInFront())
        {
            jumpStepsLeft = JumpSteps;
            return RunAndJump;
        }

        return Run;
    }

    private MovingLedge? FindPlatformBelow()
    {
        return Room.Platforms.Select(platform => platform.Ledge).FirstOrDefault(ledge => IsAtFeet(ledge) && IsAbove(ledge, Feet.X));
    }

    /// <summary>Says whether a platform that begins in front of her is there now, or null when none begins there.</summary>
    private bool? FindPlatformInFront()
    {
        for (int index = 0; index < Room.Platforms.Count; index++)
        {
            float distance = Room.Level.Contents.Platforms[index].UpperLeft.X - Feet.X;

            if (distance is > 0f and < SightForPlatforms)
            {
                MovingLedge ledge = Room.Platforms[index].Ledge;
                return IsAtFeet(ledge) && IsAbove(ledge, Feet.X + SightForPlatforms);
            }
        }

        return null;
    }

    private bool IsAtFeet(MovingLedge ledge)
    {
        return Math.Abs(ledge.UpperLeft.Y - Feet.Y) < 0.1f;
    }

    private static bool IsAbove(MovingLedge ledge, float x)
    {
        return x > ledge.UpperLeft.X && x < ledge.UpperLeft.X + ledge.Width;
    }

    private bool IsAtMiddle(MovingLedge ledge)
    {
        return Feet.X > ledge.UpperLeft.X + (ledge.Width / 2f);
    }

    /// <summary>Says whether she can walk from the right end of a platform to the ground.</summary>
    private bool IsGroundBehind(MovingLedge ledge)
    {
        int column = (int)MathF.Floor(ledge.UpperLeft.X + ledge.Width + 0.1f);
        int row = (int)MathF.Floor(ledge.UpperLeft.Y + 0.01f);
        return Room.Map.GetShape(column, row) == TileShape.Empty && Room.Map.GetShape(column, row - 1) == TileShape.Solid;
    }

    private bool IsCreatureInFront()
    {
        return Room.Creatures.All.Any(creature =>
            creature.IsAlive
            && creature.Feet.X - Feet.X is > 0f and < SightForCreatures
            && Math.Abs(creature.Feet.Y - Feet.Y) < 1.5f);
    }

    private bool IsJumpNeeded(TileMap map)
    {
        int column = (int)MathF.Floor(Feet.X + Sight);
        int row = (int)MathF.Floor(Feet.Y + 0.01f);

        // The end of the level counts as a wall, but there is nothing behind it.
        bool isWall = column < map.Columns && map.GetShape(column, row) == TileShape.Solid && map.GetShape(column - 1, row) == TileShape.Empty;
        bool isGap = Enumerable.Range(0, row).All(lowerRow => map.GetShape(column, lowerRow) == TileShape.Empty);
        bool areSpikes = Room.Level.Contents.Spikes.Any(spikes => spikes.Y == row && (int)MathF.Floor(spikes.X) == column);
        return isWall || isGap || areSpikes;
    }
}
