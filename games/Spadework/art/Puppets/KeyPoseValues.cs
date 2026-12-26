using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>Splits a key pose from a file into single numbers.</summary>
internal static class KeyPoseValues
{
    /// <summary>Gives every number that a key pose names.</summary>
    public static IEnumerable<(PoseChannel Channel, float Value, bool IsEvenAfter)> Read(KeyPose key)
    {
        return ReadBody(key).Concat(ReadHead(key)).Concat(ReadLimbs(key)).Concat(ReadShovel(key));
    }

    private static IEnumerable<(PoseChannel, float, bool)> ReadBody(KeyPose key)
    {
        if (key.Hips is Place hips)
        {
            yield return (PoseChannel.HipsX, hips.X, false);
            yield return (PoseChannel.HipsY, hips.Y, false);
        }

        if (key.Air is Place air)
        {
            yield return (PoseChannel.AirX, air.X, false);
            yield return (PoseChannel.AirY, air.Y, false);
        }

        foreach ((PoseChannel channel, float? value) in new[]
        {
            (PoseChannel.Turn, key.Turn),
            (PoseChannel.HipTwist, key.HipTwist),
            (PoseChannel.ShoulderTwist, key.ShoulderTwist),
            (PoseChannel.Lean, key.Lean),
            (PoseChannel.Curl, key.Curl),
            (PoseChannel.Shrug, key.Shrug),
        })
        {
            if (value is float number)
            {
                yield return (channel, number, false);
            }
        }
    }

    private static IEnumerable<(PoseChannel, float, bool)> ReadHead(KeyPose key)
    {
        foreach ((PoseChannel channel, float? value) in new[]
        {
            (PoseChannel.HeadTilt, key.HeadTilt),
            (PoseChannel.HeadTurn, key.HeadTurn),
            (PoseChannel.EyesClosed, key.EyesClosed),
        })
        {
            if (value is float number)
            {
                yield return (channel, number, false);
            }
        }
    }

    private static IEnumerable<(PoseChannel, float, bool)> ReadLimbs(KeyPose key)
    {
        if (key.NearFoot is Foot near)
        {
            yield return (PoseChannel.NearFootX, near.X, near.Planted == true);
            yield return (PoseChannel.NearFootY, near.Y, false);
            yield return (PoseChannel.NearFootTilt, near.Tilt, false);
        }

        if (key.FarFoot is Foot far)
        {
            yield return (PoseChannel.FarFootX, far.X, far.Planted == true);
            yield return (PoseChannel.FarFootY, far.Y, false);
            yield return (PoseChannel.FarFootTilt, far.Tilt, false);
        }

        if (key.NearArm is Arm nearArm)
        {
            yield return (PoseChannel.NearArmSwing, nearArm.Swing, false);
            yield return (PoseChannel.NearArmBend, nearArm.Bend, false);
            yield return (PoseChannel.NearArmOut, nearArm.Out, false);
        }

        if (key.FarArm is Arm farArm)
        {
            yield return (PoseChannel.FarArmSwing, farArm.Swing, false);
            yield return (PoseChannel.FarArmBend, farArm.Bend, false);
            yield return (PoseChannel.FarArmOut, farArm.Out, false);
        }
    }

    private static IEnumerable<(PoseChannel, float, bool)> ReadShovel(KeyPose key)
    {
        if (key.Shovel is ShovelPlace shovel)
        {
            bool isPlacedByTip = shovel.From == ShovelOrigin.Ground;
            yield return (isPlacedByTip ? PoseChannel.ShovelTipX : PoseChannel.ShovelHandX, shovel.X, false);
            yield return (isPlacedByTip ? PoseChannel.ShovelTipY : PoseChannel.ShovelHandY, shovel.Y, false);
            yield return (PoseChannel.ShovelIsPlacedByTip, isPlacedByTip ? 1f : 0f, false);
            yield return (PoseChannel.ShovelAngle, shovel.Angle, false);
        }

        if (key.NearGrip is Grip nearGrip)
        {
            yield return (PoseChannel.NearGripAt, nearGrip.At, false);
            yield return (PoseChannel.NearGripHold, nearGrip.Hold, false);
        }

        if (key.FarGrip is Grip farGrip)
        {
            yield return (PoseChannel.FarGripAt, farGrip.At, false);
            yield return (PoseChannel.FarGripHold, farGrip.Hold, false);
        }
    }
}
