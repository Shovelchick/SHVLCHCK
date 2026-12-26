using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>Where a leg is.</summary>
internal readonly record struct LegJoints(Vector2 Hip, Vector2 Knee, Vector2 Ankle, Vector2 Ball, float Tilt, float ToeBend);

/// <summary>Where an arm is.</summary>
internal readonly record struct ArmJoints(Vector2 Shoulder, Vector2 Elbow, Vector2 Hand);

/// <summary>Where the shovel is.</summary>
/// <param name="GripEnd">The end of the grip.</param>
/// <param name="Direction">The way from there to the blade.</param>
internal readonly record struct ShovelLine(Vector2 GripEnd, Vector2 Direction)
{
    public Vector2 GetPlace(float along, float across = 0f)
    {
        return GripEnd + (Direction * along) + (new Vector2(-Direction.Y, Direction.X) * across);
    }
}

/// <summary>The places of all joints in one picture. They follow from the pose and the lengths of the bones.</summary>
/// <remarks>
/// The person can turn to the viewer, so every joint has a place to the front, up and to the side, which is then seen from the
/// side of the level. That is why the shoulders and hips can turn against each other while running.
/// </remarks>
internal sealed class Skeleton
{
    /// <summary>The toes lie flat on the ground while the heel is up, but only this close to the ground.</summary>
    private const float ToesReachGround = 4f;
    private const float MostToeBend = 42f;

    /// <summary>A foot from the front is this much as long as from the side.</summary>
    private const float FootLengthFromFront = 0.6f;

    public Skeleton(Pose pose, BoneSizes bones, float shovelLength, float shovelAngle)
    {
        Turn = pose[PoseChannel.Turn];
        HipTurn = Turn + pose[PoseChannel.HipTwist];
        ShoulderTurn = Turn + pose[PoseChannel.ShoulderTwist];
        HeadTurn = Turn + pose[PoseChannel.HeadTurn];
        HeadTilt = pose[PoseChannel.HeadTilt];
        FootScale = MathF.Abs(Cos(Turn)) + (FootLengthFromFront * MathF.Abs(Sin(Turn)));

        Vector2 lowerBack = GetUpward(pose[PoseChannel.Lean]);
        Vector2 upperBack = GetUpward(pose[PoseChannel.Lean] + pose[PoseChannel.Curl]);
        Hips = new Vector2(pose[PoseChannel.HipsX], pose[PoseChannel.HipsY]);
        Waist = Hips + (lowerBack * bones.Spine / 2f);
        Neck = Waist + (upperBack * bones.Spine / 2f);
        Head = Neck + (upperBack * bones.Neck);

        NearLeg = PlaceLeg(
            Hips + See(0f, 0f, bones.HipWidth, HipTurn),
            new Vector2(pose[PoseChannel.NearFootX], pose[PoseChannel.NearFootY]),
            pose[PoseChannel.NearFootTilt],
            bones);
        FarLeg = PlaceLeg(
            Hips + See(0f, 0f, -bones.HipWidth, HipTurn),
            new Vector2(pose[PoseChannel.FarFootX], pose[PoseChannel.FarFootY]),
            pose[PoseChannel.FarFootTilt],
            bones);

        Vector2 shoulders = Neck - (upperBack * (bones.ShoulderDrop - pose[PoseChannel.Shrug]));
        Vector2 nearShoulder = shoulders + See(0f, 0f, bones.ShoulderWidth, ShoulderTurn);
        Vector2 farShoulder = shoulders + See(0f, 0f, -bones.ShoulderWidth, ShoulderTurn);

        Shovel = PlaceShovel(pose, nearShoulder, shovelLength, shovelAngle);
        NearArm = PlaceArm(
            nearShoulder,
            isNear: true,
            new ArmAngles(pose[PoseChannel.NearArmSwing], pose[PoseChannel.NearArmBend], pose[PoseChannel.NearArmOut]),
            Shovel.GetPlace(pose[PoseChannel.NearGripAt]),
            pose[PoseChannel.NearGripHold],
            bones);
        FarArm = PlaceArm(
            farShoulder,
            isNear: false,
            new ArmAngles(pose[PoseChannel.FarArmSwing], pose[PoseChannel.FarArmBend], pose[PoseChannel.FarArmOut]),
            Shovel.GetPlace(pose[PoseChannel.FarGripAt]),
            pose[PoseChannel.FarGripHold],
            bones);
    }

    public Vector2 Hips { get; }

    public Vector2 Waist { get; }

    public Vector2 Neck { get; }

    /// <summary>Gets where the head sits on the neck.</summary>
    public Vector2 Head { get; }

    public float Turn { get; }

    public float HipTurn { get; }

    public float ShoulderTurn { get; }

    public float HeadTurn { get; }

    public float HeadTilt { get; }

    /// <summary>Gets how long a foot looks, where 1 is its whole length.</summary>
    public float FootScale { get; }

    public LegJoints NearLeg { get; }

    public LegJoints FarLeg { get; }

    public ArmJoints NearArm { get; }

    public ArmJoints FarArm { get; }

    public ShovelLine Shovel { get; }

    public static Vector2 GetDirection(float degrees)
    {
        return new Vector2(Cos(degrees), Sin(degrees));
    }

    public static Vector2 Rotate(Vector2 point, float degrees)
    {
        return new Vector2(
            (point.X * Cos(degrees)) - (point.Y * Sin(degrees)),
            (point.X * Sin(degrees)) + (point.Y * Cos(degrees)));
    }

    public static float Sin(float degrees)
    {
        return MathF.Sin(float.DegreesToRadians(degrees));
    }

    public static float Cos(float degrees)
    {
        return MathF.Cos(float.DegreesToRadians(degrees));
    }

    /// <summary>Gives where something is seen that is to the front, up and to the near side of a person who is turned.</summary>
    private static Vector2 See(float front, float up, float nearSide, float turn)
    {
        return new Vector2((front * Cos(turn)) - (nearSide * Sin(turn)), up);
    }

    /// <summary>Finds the middle joint of two bones between two places.</summary>
    /// <param name="start">Where the first bone begins.</param>
    /// <param name="end">Where the second bone should end.</param>
    /// <param name="firstLength">The length of the first bone.</param>
    /// <param name="secondLength">The length of the second bone.</param>
    /// <param name="bendToFront">1 to bend it to the front of a limb that hangs down, -1 for the back, and less when it bends toward the viewer.</param>
    private static Vector2 FindMiddleJoint(Vector2 start, Vector2 end, float firstLength, float secondLength, float bendToFront)
    {
        Vector2 way = end - start;
        float distance = Math.Clamp(way.Length(), MathF.Abs(firstLength - secondLength) + 0.01f, firstLength + secondLength);
        Vector2 direction = way.Length() > 0.01f ? Vector2.Normalize(way) : -Vector2.UnitY;
        float along = ((firstLength * firstLength) - (secondLength * secondLength) + (distance * distance)) / (2f * distance);
        float aside = MathF.Sqrt(MathF.Max((firstLength * firstLength) - (along * along), 0f));

        // When the limb is seen shortened, its middle joint is still between its ends.
        float share = along / distance;
        return start + (way * share) + (new Vector2(-direction.Y, direction.X) * aside * bendToFront);
    }

    private Vector2 GetUpward(float leanForward)
    {
        return new Vector2(Sin(leanForward) * Cos(Turn), Cos(leanForward));
    }

    private LegJoints PlaceLeg(Vector2 hip, Vector2 ball, float tilt, BoneSizes bones)
    {
        float groundShare = Math.Clamp(1f - (ball.Y / ToesReachGround), 0f, 1f);
        float toeBend = Math.Clamp(-tilt, 0f, MostToeBend) * groundShare;
        ball.Y = MathF.Max(ball.Y, FindLowestBall(tilt, toeBend, bones));
        Vector2 ankle = ball + Rotate(new Vector2(-bones.AnkleBack * FootScale, bones.AnkleHeight), tilt);
        Vector2 knee = FindMiddleJoint(hip, ankle, bones.Thigh, bones.Shin, Cos(Turn));
        return new LegJoints(hip, knee, ankle, ball, tilt, toeBend);
    }

    /// <summary>Finds how high the ball of a tilted foot has to be, so that the foot stands on the ground and not in it.</summary>
    private float FindLowestBall(float tilt, float toeBend, BoneSizes bones)
    {
        float heel = -bones.HeelBack * FootScale * Sin(tilt);
        float toes = bones.ToesFront * FootScale * Sin(tilt + toeBend);
        return MathF.Max(-MathF.Min(heel, toes), 0f);
    }

    private ArmJoints PlaceArm(Vector2 shoulder, bool isNear, ArmAngles angles, Vector2 grip, float hold, BoneSizes bones)
    {
        float side = isNear ? 1f : -1f;
        Vector2 freeElbow = shoulder + SeeArmBone(angles.Swing, angles.Out, bones.UpperArm);
        Vector2 freeHand = freeElbow + SeeArmBone(angles.Swing + angles.Bend, angles.Out, bones.Forearm);
        Vector2 hand = Vector2.Lerp(freeHand, grip, hold);

        // An elbow points back and, seen from the front, away from the body.
        float bendToFront = Math.Clamp(-Cos(ShoulderTurn) - (side * Sin(ShoulderTurn)), -1f, 1f);
        Vector2 holdingElbow = FindMiddleJoint(shoulder, hand, bones.UpperArm, bones.Forearm, bendToFront);
        return new ArmJoints(shoulder, Vector2.Lerp(freeElbow, holdingElbow, hold), hand);

        Vector2 SeeArmBone(float swing, float outward, float length)
        {
            return See(
                Sin(swing) * Cos(outward) * length, -Cos(swing) * Cos(outward) * length, side * Sin(outward) * length, ShoulderTurn);
        }
    }

    private static ShovelLine PlaceShovel(Pose pose, Vector2 nearShoulder, float length, float angle)
    {
        Vector2 direction = GetDirection(angle);
        Vector2 hand = nearShoulder + new Vector2(pose[PoseChannel.ShovelHandX], pose[PoseChannel.ShovelHandY]);
        Vector2 tip = new(pose[PoseChannel.ShovelTipX], pose[PoseChannel.ShovelTipY]);
        Vector2 gripEndByHand = hand - (direction * pose[PoseChannel.NearGripAt]);
        Vector2 gripEndByTip = tip - (direction * length);
        return new ShovelLine(Vector2.Lerp(gripEndByHand, gripEndByTip, pose[PoseChannel.ShovelIsPlacedByTip]), direction);
    }

    private readonly record struct ArmAngles(float Swing, float Bend, float Out);
}
