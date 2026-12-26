namespace Shvlchck.Games.Spadework.Platforming;

/// <summary>Works out speeds and gravity from the height and the times of a jump.</summary>
/// <remarks>It adds up exactly, however long a step is, so a jump gets as high as the data says.</remarks>
internal sealed class JumpCurve
{
    private readonly float stepSeconds;
    private readonly float riseGravity;
    private readonly float shortRiseGravity;
    private readonly float fallGravity;
    private readonly float fastestFall;

    /// <param name="feel">The values. <see cref="FindMistake"/> must have found nothing wrong with them.</param>
    /// <param name="stepSeconds">How long a step is.</param>
    public JumpCurve(JumpFeel feel, float stepSeconds)
    {
        this.stepSeconds = stepSeconds;
        fastestFall = feel.FastestFallTilesPerSecond;
        StartSpeed = GetSpeedAtOneEnd(feel.TilesHigh, feel.SecondsToTop);
        riseGravity = StartSpeed / feel.SecondsToTop;
        fallGravity = GetSpeedAtOneEnd(feel.TilesHigh, feel.SecondsToFall) / feel.SecondsToFall;

        // The shortest press is one step long. What is left of the lowest jump after that step decides how hard it is slowed down.
        float speedAfterFirstStep = StartSpeed - (riseGravity * stepSeconds);
        shortRiseGravity = speedAfterFirstStep * speedAfterFirstStep / (2f * (feel.ShortestTilesHigh - GetFirstRise(feel, stepSeconds)));
    }

    /// <summary>Gets the speed at which a jump begins, in tiles per second.</summary>
    public float StartSpeed { get; }

    /// <summary>Gives the speed that is needed to get up to a height, when nothing ends the way up early.</summary>
    /// <param name="tilesHigh">The height in tiles.</param>
    public float GetSpeedForHeight(float tilesHigh)
    {
        return MathF.Sqrt(2f * riseGravity * tilesHigh);
    }

    /// <summary>Finds values that do not fit together.</summary>
    /// <param name="feel">The values.</param>
    /// <param name="stepSeconds">How long a step is.</param>
    /// <returns>What is wrong and how to correct it, or null.</returns>
    public static string? FindMistake(JumpFeel feel, float stepSeconds)
    {
        if (feel.SecondsToTop <= stepSeconds)
        {
            return $"'secondsToTop' is {feel.SecondsToTop}, but it must be longer than one step of the game, which is {stepSeconds}.";
        }

        if (feel.ShortestTilesHigh > feel.TilesHigh)
        {
            return $"'shortestTilesHigh' is {feel.ShortestTilesHigh}, which is more than 'tilesHigh' with {feel.TilesHigh}. A tap "
                + "cannot jump higher than a long press. Use the same number for both when all jumps should be equal.";
        }

        float firstRise = GetFirstRise(feel, stepSeconds);
        return feel.ShortestTilesHigh <= firstRise
            ? $"'shortestTilesHigh' is {feel.ShortestTilesHigh}, but a jump rises {firstRise:0.00} tiles in its first step already. "
                + "Choose a larger number, or make 'secondsToTop' longer."
            : null;
    }

    /// <summary>Works out one step in the air.</summary>
    /// <param name="speedUp">The speed before the step, in tiles per second. It is below 0 when falling.</param>
    /// <param name="isCutShort">Whether the player let go of the button, which ends the rise early.</param>
    public JumpStep Advance(float speedUp, bool isCutShort)
    {
        float rise = 0f;
        float secondsLeft = stepSeconds;

        if (speedUp > 0f)
        {
            float gravity = isCutShort ? shortRiseGravity : riseGravity;
            float secondsToTop = speedUp / gravity;

            if (secondsToTop >= stepSeconds)
            {
                float nextSpeedUp = speedUp - (gravity * stepSeconds);
                return new JumpStep((speedUp + nextSpeedUp) / 2f * stepSeconds, 0f, nextSpeedUp);
            }

            // The top is within this step. What is left of the step is a fall.
            rise = speedUp / 2f * secondsToTop;
            secondsLeft -= secondsToTop;
            speedUp = 0f;
        }

        float speedDown = -speedUp;
        float nextSpeedDown = Math.Min(speedDown + (fallGravity * secondsLeft), fastestFall);
        return new JumpStep(rise, (speedDown + nextSpeedDown) / 2f * secondsLeft, -nextSpeedDown);
    }

    /// <summary>Gives the speed at the ground of something that is thrown up to a height, or falls down from there.</summary>
    private static float GetSpeedAtOneEnd(float tilesHigh, float seconds)
    {
        return 2f * tilesHigh / seconds;
    }

    private static float GetFirstRise(JumpFeel feel, float stepSeconds)
    {
        float startSpeed = GetSpeedAtOneEnd(feel.TilesHigh, feel.SecondsToTop);
        float gravity = startSpeed / feel.SecondsToTop;
        return (startSpeed - (gravity * stepSeconds / 2f)) * stepSeconds;
    }
}
