using System.Numerics;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>One part of a way through a level. The automatic player does them one after the other.</summary>
internal abstract record Leg;

/// <summary>
/// Runs to a place to the side, to the left or the right. On the way it jumps in front of every wall, gap, spike and creature,
/// digs loose earth that is in its way, and waits for platforms and rides them.
/// </summary>
internal sealed record RunTo(float X) : Leg;

/// <summary>Jumps and steers toward a place, and is done when it stands again. A tap is a low jump.</summary>
internal sealed record JumpTo(float X, bool IsTap = false) : Leg;

/// <summary>Holds down and dig until it stands this low, or lower.</summary>
internal sealed record DigDownTo(float Height) : Leg;

/// <summary>Stands still until something is true.</summary>
internal sealed record WaitUntil(Func<RoomRun, bool> IsTime) : Leg;

/// <summary>Plays the game with the buttons that a player has.</summary>
/// <param name="game">The game to play.</param>
internal sealed class AutomaticPlayer(HeadlessGame<SpadeworkGame> game)
{
    /// <summary>How far in front of her it looks for walls and spikes, in tiles.</summary>
    private const float Sight = 1f;

    /// <summary>Gaps are jumped from nearer to the edge, so that wide ones can be crossed.</summary>
    private const float SightForGaps = 0.5f;

    /// <summary>A little farther, so that it stops before it would jump.</summary>
    private const float SightForPlatforms = 1.2f;

    /// <summary>How far away a creature is when it jumps, in tiles. She is above it when they meet.</summary>
    private const float SightForCreatures = 2.5f;

    /// <summary>She stands on a platform as long as a part of her is over it.</summary>
    private const float AlmostHalfHerWidth = 0.3f;

    /// <summary>Long enough for the highest jump.</summary>
    private const int JumpSteps = 26;

    /// <summary>A leg that takes longer than this has gone wrong. A whole level can be one leg.</summary>
    private const int MostStepsForALeg = 60 * 60 * 5;

    private const string Wait = "wait 1 step";

    private int jumpStepsLeft;

    /// <summary>Where she last stood, to say where a fall or a beating began.</summary>
    private Vector2 lastStoodAt;

    private RoomRun Room => game.Game.Room;

    private Vector2 Feet => Room.Character.Feet;

    /// <summary>Plays one step of running to the right.</summary>
    public void Step()
    {
        game.Play(ChooseButtons(direction: 1));
    }

    /// <summary>Follows a way, one leg after the other. A fall or a beating ends it.</summary>
    /// <param name="route">The legs.</param>
    /// <returns>Null when all were done, or what went wrong.</returns>
    public string? Follow(IReadOnlyList<Leg> route)
    {
        for (int index = 0; index < route.Count; index++)
        {
            RoomRun room = Room;

            if (!Do(route[index]) || Room != room || HasComeToHarm())
            {
                return $"Leg {index + 1} of {route.Count}, {route[index]}, was not finished. She is at {Feet}, "
                    + $"and last stood at {lastStoodAt} before {Room.FallCount} falls and {Room.BeatenCount} beatings.\n"
                    + string.Join('\n', RoomReport.DrawSurroundings(Room));
            }
        }

        return null;
    }

    private bool Do(Leg leg)
    {
        return leg switch
        {
            RunTo run => DoRun(run.X),
            JumpTo jump => DoJump(jump),
            DigDownTo dig => Repeat(() => Feet.Y <= dig.Height && Room.Character.IsOnGround, "hold move-down and dig for 1 step"),
            WaitUntil wait => Repeat(() => wait.IsTime(Room), Wait),
            _ => throw new ArgumentOutOfRangeException(nameof(leg), leg, "There is no such leg."),
        };
    }

    private bool Repeat(Func<bool> isDone, string buttons)
    {
        for (int step = 0; step < MostStepsForALeg; step++)
        {
            if (isDone() || Room.IsFinished)
            {
                return true;
            }

            if (HasComeToHarm())
            {
                return false;
            }

            Play(buttons);
        }

        return false;
    }

    private bool DoRun(float goal)
    {
        int direction = goal >= Feet.X ? 1 : -1;
        jumpStepsLeft = 0;

        for (int step = 0; step < MostStepsForALeg; step++)
        {
            bool isThere = (Feet.X - goal) * direction >= 0f && Room.Character.IsOnGround;

            if (isThere || Room.IsFinished)
            {
                return true;
            }

            if (HasComeToHarm())
            {
                return false;
            }

            Play(ChooseButtons(direction));
        }

        return false;
    }

    private bool DoJump(JumpTo jump)
    {
        bool hasLeftGround = false;
        int jumpSteps = jump.IsTap ? 2 : JumpSteps;

        // The button is let go first, so that the next press is one.
        Play(Wait);

        for (int step = 0; step < MostStepsForALeg; step++)
        {
            if (hasLeftGround && Room.Character.IsOnGround)
            {
                return true;
            }

            if (HasComeToHarm())
            {
                return false;
            }

            // Where she would end up if she let go of the direction now.
            float way = jump.X - (Feet.X + (Room.Character.Speed.X * 0.1f));
            string? direction = way > 0.15f ? "move-right" : way < -0.15f ? "move-left" : null;
            string? button = step < jumpSteps ? "jump" : null;
            string held = string.Join(" and ", new[] { direction, button }.OfType<string>());
            Play(held.Length == 0 ? Wait : $"hold {held} for 1 step");
            hasLeftGround |= !Room.Character.IsOnGround;
        }

        return false;
    }

    private bool HasComeToHarm()
    {
        return Room.FallCount > 0 || Room.BeatenCount > 0;
    }

    private void Play(string buttons)
    {
        if (!HasComeToHarm() && Room.Character.IsOnGround)
        {
            lastStoodAt = Feet;
        }

        game.Play(buttons);
    }

    private string ChooseButtons(int direction)
    {
        string move = direction > 0 ? "move-right" : "move-left";
        string run = $"hold {move} for 1 step";
        string runAndJump = $"hold {move} and jump for 1 step";

        if (jumpStepsLeft > 0)
        {
            jumpStepsLeft--;
            return runAndJump;
        }

        if (!Room.Character.IsOnGround)
        {
            return run;
        }

        if (FindPlatformBelow() is MovingLedge platform)
        {
            return IsAtMiddle(platform, direction) && !IsGroundBehind(platform, direction) ? Wait : run;
        }

        if (direction > 0 && FindPlatformInFront() is bool isPlatformThere)
        {
            return isPlatformThere ? run : Wait;
        }

        int columnToDig = (int)MathF.Floor(Feet.X + (direction * Room.Rules.Play.Digging.ReachTiles));

        if (CanDigThrough(columnToDig) && !IsReachedBySlope(columnToDig, direction))
        {
            return $"hold {move} and dig for 1 step";
        }

        if (IsJumpNeeded(Room.Map, direction) || IsCreatureInFront(direction))
        {
            jumpStepsLeft = JumpSteps;
            return runAndJump;
        }

        return run;
    }

    /// <summary>Says whether digging the loose earth of a column, at her height, makes a way that she fits through.</summary>
    private bool CanDigThrough(int column)
    {
        int row = (int)MathF.Floor(Feet.Y + 0.01f);
        bool isAnyLoose = IsLooseEarth(column, row) || IsLooseEarth(column, row + 1);
        return isAnyLoose && IsEmptyOrLoose(column, row) && IsEmptyOrLoose(column, row + 1);
    }

    /// <summary>A step that a slope leads up to is walked up, not dug.</summary>
    private bool IsReachedBySlope(int column, int direction)
    {
        TileShape before = Room.Map.GetShape(column - direction, (int)MathF.Floor(Feet.Y + 0.01f));
        return before is not (TileShape.Empty or TileShape.Solid);
    }

    private bool IsEmptyOrLoose(int column, int row)
    {
        return Room.Map.GetShape(column, row) == TileShape.Empty || IsLooseEarth(column, row);
    }

    private bool IsLooseEarth(int column, int row)
    {
        return Room.Level.LooseEarth.Contains(column, row) && Room.Map.GetShape(column, row) == TileShape.Solid;
    }

    private MovingLedge? FindPlatformBelow()
    {
        return Room.Platforms
            .Select(platform => platform.Ledge)
            .FirstOrDefault(ledge => IsAtFeet(ledge)
                && (IsAbove(ledge, Feet.X - AlmostHalfHerWidth) || IsAbove(ledge, Feet.X + AlmostHalfHerWidth)));
    }

    /// <summary>Says whether a platform that begins in front of her is there now, or null when none begins there.</summary>
    private bool? FindPlatformInFront()
    {
        for (int index = 0; index < Room.Platforms.Count; index++)
        {
            Vector2 start = Room.Level.Contents.Platforms[index].UpperLeft;

            if (start.X - Feet.X is >= 0f and < SightForPlatforms && Math.Abs(start.Y - Feet.Y) < 0.1f)
            {
                // Only one that is still where it began can be stepped onto.
                MovingLedge ledge = Room.Platforms[index].Ledge;
                return IsAtFeet(ledge) && Math.Abs(ledge.UpperLeft.X - start.X) < 0.3f;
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

    private bool IsAtMiddle(MovingLedge ledge, int direction)
    {
        return (Feet.X - (ledge.UpperLeft.X + (ledge.Width / 2f))) * direction > 0f;
    }

    /// <summary>Says whether she can walk from the end of a platform to the ground.</summary>
    private bool IsGroundBehind(MovingLedge ledge, int direction)
    {
        float end = direction > 0 ? ledge.UpperLeft.X + ledge.Width + 0.1f : ledge.UpperLeft.X - 0.1f;
        int column = (int)MathF.Floor(end);
        int row = (int)MathF.Floor(ledge.UpperLeft.Y + 0.01f);
        return Room.Map.GetShape(column, row) == TileShape.Empty && Room.Map.GetShape(column, row - 1) == TileShape.Solid;
    }

    private bool IsCreatureInFront(int direction)
    {
        return Room.Creatures.All.Any(creature =>
            creature.IsAlive
            && (creature.Feet.X - Feet.X) * direction is > 0f and < SightForCreatures
            && Math.Abs(creature.Feet.Y - Feet.Y) < 1.5f);
    }

    /// <summary>A block, or a slope that she meets at its high side, which she can find after digging next to one.</summary>
    private static bool IsHighOnHerSide(TileShape shape, int direction)
    {
        return shape == TileShape.Solid || (direction > 0
            ? shape is TileShape.SteepUpLeft or TileShape.GentleUpLeftHigh
            : shape is TileShape.SteepUpRight or TileShape.GentleUpRightHigh);
    }

    private bool IsJumpNeeded(TileMap map, int direction)
    {
        int column = (int)MathF.Floor(Feet.X + (direction * Sight));
        int gapColumn = (int)MathF.Floor(Feet.X + (direction * SightForGaps));
        int row = (int)MathF.Floor(Feet.Y + 0.01f);

        // The end of the level counts as a wall, but there is nothing behind it.
        bool isWall = column >= 0 && column < map.Columns
            && IsHighOnHerSide(map.GetShape(column, row), direction) && map.GetShape(column - direction, row) == TileShape.Empty
            // Loose earth that makes a way when it is dug is walked up to, not jumped over.
            && !CanDigThrough(column);
        bool isGap = Enumerable.Range(0, row).All(lowerRow => map.GetShape(gapColumn, lowerRow) == TileShape.Empty);
        bool areSpikes = Room.Level.Contents.Spikes.Any(spikes => spikes.Y == row && (int)MathF.Floor(spikes.X) == column);
        return isWall || isGap || areSpikes;
    }
}
