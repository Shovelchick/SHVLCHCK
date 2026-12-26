namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>A value of a key pose.</summary>
/// <param name="Frame">When it is reached.</param>
/// <param name="Value">The value.</param>
/// <param name="IsEvenAfter">Whether the way to the next value is a straight line, such as that of a foot on the ground.</param>
/// <param name="Slope">How fast the value changes here, for each frame, or null when that follows from the values around it.</param>
internal readonly record struct CurveKey(float Frame, float Value, bool IsEvenAfter = false, float? Slope = null);

/// <summary>One number of a pose over a whole movement. It passes smoothly through every key, and never beyond one.</summary>
/// <remarks>
/// A curve that swings past its keys would lift a standing foot or bend a straight arm the wrong way. So the slope at a key is 0
/// where the value turns back, and never steeper than three times the way to the next key.
/// </remarks>
internal sealed class PoseCurve
{
    private readonly CurveKey[] keys;
    private readonly float[] slopes;

    /// <param name="keys">The keys, in order.</param>
    /// <param name="loopFrames">After how many frames everything starts again, or null when it does not.</param>
    public PoseCurve(IReadOnlyList<CurveKey> keys, float? loopFrames)
    {
        // A loop goes on past both ends, so it gets the last keys once more before the first one, and the first ones after the last.
        this.keys = loopFrames is float length
            ? [
                .. keys.Select(key => key with { Frame = key.Frame - length }),
                .. keys,
                .. keys.Select(key => key with { Frame = key.Frame + length }),
            ]
            : [.. keys];
        slopes = [.. Enumerable.Range(0, this.keys.Length).Select(FindSlope)];
    }

    public float GetValue(float frame)
    {
        if (frame <= keys[0].Frame)
        {
            return keys[0].Value;
        }

        if (frame >= keys[^1].Frame)
        {
            return keys[^1].Value;
        }

        int index = 0;

        while (frame >= keys[index + 1].Frame)
        {
            index++;
        }

        CurveKey from = keys[index];
        CurveKey to = keys[index + 1];
        float length = to.Frame - from.Frame;
        float share = (frame - from.Frame) / length;

        if (from.IsEvenAfter)
        {
            return float.Lerp(from.Value, to.Value, share);
        }

        // A cubic curve with a given value and slope at both ends.
        float left = 1f - share;
        return (from.Value * (1f + (2f * share)) * left * left)
            + (to.Value * (3f - (2f * share)) * share * share)
            + (slopes[index] * length * share * left * left)
            - (slopes[index + 1] * length * left * share * share);
    }

    /// <summary>Says how fast the value changes for each frame.</summary>
    public float GetSlope(float frame)
    {
        const float SmallWay = 0.05f;
        return (GetValue(frame + SmallWay) - GetValue(frame - SmallWay)) / (2f * SmallWay);
    }

    private float FindSlope(int index)
    {
        float? before = index > 0 ? GetEvenSlope(index - 1) : null;
        float? after = index + 1 < keys.Length ? GetEvenSlope(index) : null;

        if (keys[index].Slope is float slope)
        {
            return Limit(Limit(slope, before), after);
        }

        if (before is not float slopeBefore || after is not float slopeAfter || slopeBefore * slopeAfter <= 0f)
        {
            return 0f;
        }

        if (index > 0 && keys[index - 1].IsEvenAfter)
        {
            return Limit(slopeBefore, after);
        }

        if (keys[index].IsEvenAfter)
        {
            return Limit(slopeAfter, before);
        }

        // This mean stays close to the smaller one of the two, so the curve cannot swing past the flatter side.
        return 2f * slopeBefore * slopeAfter / (slopeBefore + slopeAfter);
    }

    private float GetEvenSlope(int index)
    {
        return (keys[index + 1].Value - keys[index].Value) / (keys[index + 1].Frame - keys[index].Frame);
    }

    private static float Limit(float slope, float? evenSlope)
    {
        if (evenSlope is not float limit)
        {
            return slope;
        }

        return slope * limit <= 0f ? 0f : MathF.CopySign(MathF.Min(MathF.Abs(slope), 3f * MathF.Abs(limit)), slope);
    }
}
