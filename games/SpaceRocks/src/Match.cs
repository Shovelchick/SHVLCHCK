using Shvlchck.Core;

namespace Shvlchck.Games.SpaceRocks;

/// <summary>The rules: one try to catch as many stars as possible. It needs no window, and never draws.</summary>
internal sealed class Match(RulesFile rules, RandomNumbers random)
{
    private readonly List<Star> stars = [];
    private float secondsUntilNextStar;
    private float starSpeed = rules.StarSpeed;

    public IReadOnlyList<Star> Stars => stars;

    /// <summary>The middle of the basket. The middle of the field is 0.</summary>
    public float BasketX { get; private set; }

    /// <summary>Where it was before the last step, for smooth drawing.</summary>
    public float PreviousBasketX { get; private set; }

    public int Score { get; private set; }

    /// <summary>How many more stars can be missed.</summary>
    public int Lives { get; private set; } = rules.Lives;

    public bool IsOver => Lives == 0;

    /// <summary>True when it happened in the last step.</summary>
    public bool HasCaughtStar { get; private set; }

    /// <summary>True when it happened in the last step.</summary>
    public bool HasMissedStar { get; private set; }

    /// <summary>Plays one step. After the game nothing moves any more.</summary>
    /// <param name="direction">Where the player moves the basket, from -1 for left to 1 for right.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(float direction, float seconds)
    {
        HasCaughtStar = false;
        HasMissedStar = false;
        RememberPlaces();

        if (IsOver)
        {
            return;
        }

        MoveBasket(direction, seconds);
        DropStars(seconds);
        MoveStars(seconds);
    }

    /// <summary>This must happen in every step. Without it, things that stand still would tremble in the picture.</summary>
    private void RememberPlaces()
    {
        PreviousBasketX = BasketX;

        foreach (Star star in stars)
        {
            star.RememberPlace();
        }
    }

    private void MoveBasket(float direction, float seconds)
    {
        float farthest = (rules.FieldWidth - rules.BasketWidth) / 2f;
        BasketX = Math.Clamp(BasketX + (direction * rules.BasketSpeed * seconds), -farthest, farthest);
    }

    private void DropStars(float seconds)
    {
        secondsUntilNextStar -= seconds;

        if (secondsUntilNextStar <= 0f)
        {
            float farthest = (rules.FieldWidth - rules.BasketWidth) / 2f;
            stars.Add(new Star(random.NextFloat(-farthest, farthest), rules.StarTop));
            secondsUntilNextStar += rules.SecondsBetweenStars;
        }
    }

    private void MoveStars(float seconds)
    {
        foreach (Star star in stars)
        {
            star.Fall(starSpeed * seconds);
        }

        // Backwards, because removing a star moves the ones after it.
        for (int index = stars.Count - 1; index >= 0 && !IsOver; index--)
        {
            if (stars[index].Y <= rules.GroundY)
            {
                Land(stars[index]);
                stars.RemoveAt(index);
            }
        }
    }

    private void Land(Star star)
    {
        if (Math.Abs(star.X - BasketX) <= rules.BasketWidth / 2f)
        {
            HasCaughtStar = true;
            Score++;
            starSpeed += rules.StarSpeedGain;
        }
        else
        {
            HasMissedStar = true;
            Lives--;
        }
    }
}

/// <summary>A falling star.</summary>
internal sealed class Star(float x, float y)
{
    public float X { get; } = x;

    public float Y { get; private set; } = y;

    /// <summary>Where it was before the last step, for smooth drawing.</summary>
    public float PreviousY { get; private set; } = y;

    public void RememberPlace()
    {
        PreviousY = Y;
    }

    public void Fall(float distance)
    {
        Y -= distance;
    }
}
