using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Figures;

/// <summary>How far a part is moved, turned and grown in one picture.</summary>
internal readonly record struct PartPose(Vector3 Move, float Turn, float Tilt, float Lean, float Size)
{
    public static PartPose Still { get; } = new(Vector3.Zero, 0f, 0f, 0f, 1f);

    /// <summary>Gives the same movement on the other side of the body.</summary>
    public PartPose Mirror()
    {
        return this with { Move = Move with { Z = -Move.Z }, Turn = -Turn, Lean = -Lean };
    }
}

/// <summary>The movement of one part over all pictures.</summary>
internal sealed class PartCurves
{
    private readonly PoseCurve? forward;
    private readonly PoseCurve? up;
    private readonly PoseCurve? right;
    private readonly PoseCurve? turn;
    private readonly PoseCurve? tilt;
    private readonly PoseCurve? lean;
    private readonly PoseCurve? size;
    private readonly int framesLater;

    /// <param name="keys">The key poses.</param>
    /// <param name="loopFrames">After how many pictures it starts again, or null when it does not.</param>
    /// <param name="framesLater">How many pictures later than the key poses say.</param>
    public PartCurves(IReadOnlyList<FigureKey> keys, int? loopFrames, int framesLater)
    {
        this.framesLater = framesLater;
        forward = Create(key => key.Move?[0]);
        up = Create(key => key.Move?[1]);
        right = Create(key => key.Move?[2]);
        turn = Create(key => key.Turn);
        tilt = Create(key => key.Tilt);
        lean = Create(key => key.Lean);
        size = Create(key => key.Size);

        PoseCurve? Create(Func<FigureKey, float?> read)
        {
            CurveKey[] named = [.. keys.Where(key => read(key) is not null).Select(key => new CurveKey(key.At, read(key)!.Value, key.Even == true))];
            return named.Length == 0 ? null : new PoseCurve(named, loopFrames);
        }
    }

    public PartPose GetPose(int frame)
    {
        // A curve that starts again goes on before its first picture, so an earlier one needs no special care.
        float at = frame - framesLater;
        return new PartPose(
            new Vector3(forward?.GetValue(at) ?? 0f, up?.GetValue(at) ?? 0f, right?.GetValue(at) ?? 0f),
            turn?.GetValue(at) ?? 0f,
            tilt?.GetValue(at) ?? 0f,
            lean?.GetValue(at) ?? 0f,
            size?.GetValue(at) ?? 1f);
    }
}
