using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>Splits a key pose from a file into single numbers.</summary>
internal static class KeyPoseValues
{
    /// <summary>Gives every number that a key pose names.</summary>
    public static IEnumerable<(PoseChannel Channel, float Value, bool IsEvenAfter)> Read(KeyPose key)
    {
        IEnumerable<(PoseChannel Channel, float? Value)> values =
        [
            .. ReadBody(key),
            .. ReadFoot(key.RightFoot, PoseChannel.RightFootX),
            .. ReadFoot(key.LeftFoot, PoseChannel.LeftFootX),
            .. ReadArm(key.RightArm, PoseChannel.RightArmSwing),
            .. ReadArm(key.LeftArm, PoseChannel.LeftArmSwing),
            .. ReadShovel(key),
        ];

        foreach ((PoseChannel channel, float? value) in values)
        {
            if (value is float number)
            {
                yield return (channel, number, IsPlanted(key, channel));
            }
        }
    }

    /// <summary>A foot on the ground goes back in a straight line, exactly as fast as the person moves forward.</summary>
    private static bool IsPlanted(KeyPose key, PoseChannel channel)
    {
        return (channel == PoseChannel.RightFootX && key.RightFoot?.Planted == true)
            || (channel == PoseChannel.LeftFootX && key.LeftFoot?.Planted == true);
    }

    private static IEnumerable<(PoseChannel, float?)> ReadBody(KeyPose key)
    {
        return
        [
            (PoseChannel.HipsX, key.Hips?.X),
            (PoseChannel.HipsY, key.Hips?.Y),
            (PoseChannel.HipsSide, key.Hips is Place hips ? hips.Side ?? 0f : null),
            (PoseChannel.Turn, key.Turn),
            (PoseChannel.HipTwist, key.HipTwist),
            (PoseChannel.ShoulderTwist, key.ShoulderTwist),
            (PoseChannel.HipDrop, key.HipDrop),
            (PoseChannel.ShoulderDrop, key.ShoulderDrop),
            (PoseChannel.Lean, key.Lean),
            (PoseChannel.LeanRight, key.LeanRight),
            (PoseChannel.Curl, key.Curl),
            (PoseChannel.Shrug, key.Shrug),
            (PoseChannel.HeadTilt, key.HeadTilt),
            (PoseChannel.HeadTurn, key.HeadTurn),
            (PoseChannel.HeadLean, key.HeadLean),
            (PoseChannel.EyesClosed, key.EyesClosed),
            (PoseChannel.AirX, key.Air?.X),
            (PoseChannel.AirY, key.Air?.Y),
            (PoseChannel.AirSide, key.Air is Place air ? air.Side ?? 0f : null),
            (PoseChannel.Roll, key.Roll),
            (PoseChannel.RollHeight, key.RollHeight),
        ];
    }

    /// <param name="foot">The foot, or null when the key pose does not name it.</param>
    /// <param name="first">The first of the five channels of this foot.</param>
    private static IEnumerable<(PoseChannel, float?)> ReadFoot(Foot? foot, PoseChannel first)
    {
        return foot is null ? [] : [(first, foot.X), (first + 1, foot.Y), (first + 2, foot.Side), (first + 3, foot.Tilt), (first + 4, foot.Out ?? 0f)];
    }

    /// <param name="arm">The arm, or null when the key pose does not name it.</param>
    /// <param name="first">The first of the four channels of this arm.</param>
    private static IEnumerable<(PoseChannel, float?)> ReadArm(Arm? arm, PoseChannel first)
    {
        return arm is null ? [] : [(first, arm.Swing), (first + 1, arm.Bend), (first + 2, arm.Out), (first + 3, arm.In ?? 0f)];
    }

    private static IEnumerable<(PoseChannel, float?)> ReadShovel(KeyPose key)
    {
        if (key.Shovel is ShovelPlace shovel)
        {
            bool isPlacedByTip = shovel.From == ShovelOrigin.Ground;
            PoseChannel first = isPlacedByTip ? PoseChannel.ShovelTipX : PoseChannel.ShovelHandX;
            yield return (first, shovel.X);
            yield return (first + 1, shovel.Y);
            yield return (first + 2, shovel.Side);
            yield return (PoseChannel.ShovelIsPlacedByTip, isPlacedByTip ? 1f : 0f);
            yield return (PoseChannel.ShovelTurn, shovel.Turn);
            yield return (PoseChannel.ShovelLift, shovel.Lift);
            yield return (PoseChannel.ShovelAround, shovel.Around ?? 0f);
        }

        yield return (PoseChannel.RightGripAt, key.RightGrip?.At);
        yield return (PoseChannel.RightGripHold, key.RightGrip?.Hold);
        yield return (PoseChannel.LeftGripAt, key.LeftGrip?.At);
        yield return (PoseChannel.LeftGripHold, key.LeftGrip?.Hold);
    }
}
