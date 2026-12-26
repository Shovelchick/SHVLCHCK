using System.Numerics;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>Swings the shovel, and takes loose earth out of the map when the blade hits it.</summary>
/// <remarks>
/// Digging only takes tiles away, so it can never leave anybody inside a block. She can jump out of a swing until the blade hits.
/// </remarks>
/// <param name="map">The map, which changes.</param>
/// <param name="looseEarth">Which tiles can be dug, if they are still there.</param>
/// <param name="rules">How it works.</param>
/// <param name="heroSize">The size of the hero.</param>
/// <param name="events">Gets what happens.</param>
/// <param name="stepsPerSecond">How many steps make one second.</param>
internal sealed class Digger(
    TileMap map, MarkedTiles looseEarth, DiggingRules rules, CharacterSize heroSize, RoomEvents events, int stepsPerSecond)
{
    /// <summary>How many steps are left until the blade hits. It is 0 when no swing is going on.</summary>
    private int stepsUntilHit;

    /// <summary>How many steps are left until the next swing can begin.</summary>
    private int stepsUntilNext;

    /// <summary>Whether the player pressed the button shortly before the next swing could begin.</summary>
    private bool isPressRemembered;

    /// <summary>Gets what she does until the blade hits, or that she does nothing.</summary>
    public HeroAction Action { get; private set; }

    /// <summary>Gets how many tiles she has dug.</summary>
    public int DugCount { get; private set; }

    /// <summary>Goes on by one step, before the hero moves.</summary>
    /// <param name="hero">Who digs.</param>
    /// <param name="input">What the player wants.</param>
    /// <returns>How the hero can move in this step.</returns>
    public CharacterInput Step(PlatformerCharacter hero, HeroInput input)
    {
        stepsUntilNext = Math.Max(0, stepsUntilNext - 1);

        if (Action != HeroAction.None && (input.Movement.IsJumpPressed || !hero.IsOnGround))
        {
            Cancel();
        }

        if (Action != HeroAction.None && --stepsUntilHit <= 0)
        {
            Hit(hero);
        }
        else if (Action == HeroAction.None)
        {
            TryToBegin(hero, input);
        }

        return Action == HeroAction.None ? input.Movement : default;
    }

    /// <summary>Ends a swing before the blade hits.</summary>
    public void Cancel()
    {
        Action = HeroAction.None;
        stepsUntilHit = 0;
        isPressRemembered = false;
    }

    /// <summary>
    /// Moves her a little toward the middle of the tile that she digs below her. Otherwise she would often stay hanging on the edge of
    /// the hole. Call it after she has moved.
    /// </summary>
    public void StepOverHole(PlatformerCharacter hero)
    {
        if (Action == HeroAction.DigBelow && FindBelow(hero) is (int column, _))
        {
            hero.Shift((column + 0.5f - hero.Feet.X) / Math.Max(stepsUntilHit, 1));
        }
    }

    private void TryToBegin(PlatformerCharacter hero, HeroInput input)
    {
        // What was pressed in the air would come as a surprise after landing.
        isPressRemembered = hero.IsOnGround && (isPressRemembered || input.IsDigPressed);

        if (stepsUntilNext > 0 || !hero.IsOnGround || input.Movement.IsJumpPressed)
        {
            return;
        }

        HeroAction wanted = input.Movement.Down >= rules.DownToDigBelow ? HeroAction.DigBelow : HeroAction.DigInFront;

        // Someone who only holds the button does not want to beat the air while running.
        if (isPressRemembered || (input.IsDigHeld && FindLooseEarth(hero, wanted) is not null))
        {
            Action = wanted;
            isPressRemembered = false;
            float seconds = wanted == HeroAction.DigBelow ? rules.SecondsUntilHitBelow : rules.SecondsUntilHitInFront;
            stepsUntilHit = CountSteps(seconds);
            events.Add(RoomEventKind.DigStarted, hero.Feet);
        }
    }

    private void Hit(PlatformerCharacter hero)
    {
        if (FindLooseEarth(hero, Action) is (int column, int row))
        {
            map.SetShape(column, row, TileShape.Empty);
            DugCount++;
            events.Add(RoomEventKind.LooseEarthDug, GetMiddle(column, row));
        }
        else if (FindHardGround(hero) is (int hardColumn, int hardRow))
        {
            events.Add(RoomEventKind.HardGroundHit, GetMiddle(hardColumn, hardRow));
        }

        Action = HeroAction.None;
        stepsUntilNext = CountSteps(rules.SecondsAfterHit);
    }

    private int CountSteps(float seconds)
    {
        return (int)MathF.Round(seconds * stepsPerSecond);
    }

    private (int Column, int Row)? FindLooseEarth(PlatformerCharacter hero, HeroAction action)
    {
        return action == HeroAction.DigBelow ? FindBelow(hero) : FindInFront(hero, isLooseEarth: true);
    }

    private (int Column, int Row)? FindHardGround(PlatformerCharacter hero)
    {
        if (Action != HeroAction.DigBelow)
        {
            return FindInFront(hero, isLooseEarth: false);
        }

        (int column, int row) = ((int)MathF.Floor(hero.Feet.X), GetRowBelow(hero));
        return IsGround(column, row) ? (column, row) : null;
    }

    /// <summary>Looks at every tile in front of her that is as high as she is, from her chest down to her feet.</summary>
    /// <param name="hero">Who digs.</param>
    /// <param name="isLooseEarth">Whether only loose earth counts, and no other ground.</param>
    private (int Column, int Row)? FindInFront(PlatformerCharacter hero, bool isLooseEarth)
    {
        int column = (int)MathF.Floor(hero.Feet.X + (hero.FacesRight ? rules.ReachTiles : -rules.ReachTiles));
        int highestRow = (int)MathF.Ceiling(hero.Feet.Y + heroSize.TilesHigh) - 1;

        for (int row = highestRow; row >= (int)MathF.Floor(hero.Feet.Y); row--)
        {
            if (isLooseEarth ? IsLooseEarth(column, row) : IsGround(column, row))
            {
                return (column, row);
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the tile below the middle of her. When nothing is there, she stands on the edge of a hole, and the tile that holds her
    /// counts.
    /// </summary>
    private (int Column, int Row)? FindBelow(PlatformerCharacter hero)
    {
        int row = GetRowBelow(hero);
        int middle = (int)MathF.Floor(hero.Feet.X);

        if (map.GetShape(middle, row) != TileShape.Empty)
        {
            return IsLooseEarth(middle, row) ? (middle, row) : null;
        }

        // Her box is narrower than a tile, so it reaches only one neighbor.
        int neighbor = hero.Feet.X - middle < 0.5f ? middle - 1 : middle + 1;
        float sideOfHero = hero.Feet.X + ((neighbor - middle) * heroSize.TilesWide / 2f);
        return (int)MathF.Floor(sideOfHero) == neighbor && IsLooseEarth(neighbor, row) ? (neighbor, row) : null;
    }

    private static int GetRowBelow(PlatformerCharacter hero)
    {
        return (int)MathF.Ceiling(hero.Feet.Y) - 1;
    }

    private bool IsLooseEarth(int column, int row)
    {
        return looseEarth.Contains(column, row) && IsGround(column, row);
    }

    private bool IsGround(int column, int row)
    {
        return map.GetShape(column, row) == TileShape.Solid;
    }

    private static Vector2 GetMiddle(int column, int row)
    {
        return new Vector2(column + 0.5f, row + 0.5f);
    }
}
