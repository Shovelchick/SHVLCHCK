namespace Shvlchck.Games.Pong;

/// <summary>A paddle. It only moves up and down, and 0 is the middle of the field.</summary>
internal sealed class Paddle
{
    public float Y { get; private set; }

    /// <summary>Where it was before the last step, for smooth drawing.</summary>
    public float PreviousY { get; private set; }

    public void RememberPlace()
    {
        PreviousY = Y;
    }

    /// <summary>Moves up by a distance, or down by a negative one, but never past the farthest place.</summary>
    public void Move(float distance, float farthest)
    {
        Y = Math.Clamp(Y + distance, -farthest, farthest);
    }
}

/// <summary>The ball. The middle of the field is 0,0.</summary>
internal sealed class Ball
{
    public float X { get; private set; }

    public float Y { get; private set; }

    /// <summary>Where it was before the last step, for smooth drawing.</summary>
    public float PreviousX { get; private set; }

    public float PreviousY { get; private set; }

    public float VelocityX { get; set; }

    public float VelocityY { get; set; }

    public void RememberPlace()
    {
        PreviousX = X;
        PreviousY = Y;
    }

    public void MoveTo(float x, float y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Puts the ball somewhere else at once, so that it is not drawn flying there.</summary>
    public void PutAt(float x, float y)
    {
        MoveTo(x, y);
        RememberPlace();
    }
}
