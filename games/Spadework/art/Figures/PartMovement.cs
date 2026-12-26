using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Games.Spadework.Art.Puppets;

namespace Shvlchck.Games.Spadework.Art.Figures;

/// <summary>How one part of a figure moves in one movement.</summary>
internal sealed class PartMovement
{
    private readonly PoseCurve x;
    private readonly PoseCurve y;
    private readonly PoseCurve angle;
    private readonly PoseCurve wide;
    private readonly PoseCurve high;
    private readonly int framesLater;

    /// <param name="keys">The key poses.</param>
    /// <param name="loopFrames">After how many pictures everything starts again, or null when it does not.</param>
    /// <param name="framesLater">How many pictures later than the keys say it moves.</param>
    public PartMovement(IReadOnlyList<FigureKey> keys, int? loopFrames, int framesLater = 0)
    {
        this.framesLater = framesLater;
        x = CreateCurve(key => key.X, usual: 0f);
        y = CreateCurve(key => key.Y, usual: 0f);
        angle = CreateCurve(key => key.Angle, usual: 0f);
        wide = CreateCurve(key => key.Wide, usual: 1f);
        high = CreateCurve(key => key.High, usual: 1f);

        PoseCurve CreateCurve(Func<FigureKey, float?> read, float usual)
        {
            CurveKey[] named =
            [
                .. keys.Where(key => read(key) is not null).Select(key => new CurveKey(key.At, read(key)!.Value, key.Even == true)),
            ];
            return new PoseCurve(named.Length > 0 ? named : [new CurveKey(0f, usual)], loopFrames);
        }
    }

    /// <summary>Gives how the part is changed in a picture, before it goes to its place.</summary>
    public Matrix3x2 GetChange(float frame)
    {
        float ownFrame = frame - framesLater;
        return Matrix3x2.CreateScale(wide.GetValue(ownFrame), high.GetValue(ownFrame))
            * Matrix3x2.CreateRotation(angle.GetValue(ownFrame) * MathF.PI / 180f)
            * Matrix3x2.CreateTranslation(x.GetValue(ownFrame), y.GetValue(ownFrame));
    }
}
