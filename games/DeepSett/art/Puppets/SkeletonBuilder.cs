using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>Works out the places of all joints from a pose and the lengths of the bones.</summary>
/// <param name="pose">The pose.</param>
/// <param name="bones">The lengths of the bones.</param>
internal sealed class SkeletonBuilder(Pose pose, BoneSizes bones)
{
    /// <summary>The toes lie flat on the ground while the heel is up, but only this close to the ground.</summary>
    private const float ToesReachGround = 4f;
    private const float MostToeBend = 42f;

    /// <summary>An elbow points back, down and a little away from the body.</summary>
    private static readonly Vector3 ElbowWay = new(-0.7f, -0.6f, 0.45f);

    /// <summary>What is not turned with her body, except when she rolls head over heels.</summary>
    private readonly Axes ground = FindGround(pose);

    /// <param name="shovelLength">From the end of the grip to the tip of the blade.</param>
    /// <param name="shovelTurn">To which side the shovel points, in degrees.</param>
    /// <param name="shovelLift">How far up it points, in degrees.</param>
    public Skeleton Build(float shovelLength, float shovelTurn, float shovelLift)
    {
        Axes upright = Axes.Person.TurnLeft(pose[PoseChannel.Turn]);
        Axes lowerBack = Bend(upright, pose[PoseChannel.Lean]);
        Axes upperBack = Bend(upright, pose[PoseChannel.Lean] + pose[PoseChannel.Curl]);

        Vector3 hipsPlace = new(pose[PoseChannel.HipsX], pose[PoseChannel.HipsY], pose[PoseChannel.HipsSide]);
        Vector3 waist = hipsPlace + (lowerBack.Up * bones.Spine / 2f);
        Vector3 neck = waist + (upperBack.Up * bones.Spine / 2f);
        Vector3 headPlace = neck + (upperBack.Up * bones.Neck);

        Axes hips = upright.TurnLeft(pose[PoseChannel.HipTwist]).LeanRight(pose[PoseChannel.HipDrop]) with { Place = hipsPlace };
        Axes chest = upperBack.TurnLeft(pose[PoseChannel.ShoulderTwist]).LeanRight(pose[PoseChannel.ShoulderDrop]) with { Place = neck };
        Axes head = upright.TurnLeft(pose[PoseChannel.HeadTurn]).TiltUp(pose[PoseChannel.HeadTilt]).LeanRight(pose[PoseChannel.HeadLean]) with
        {
            Place = headPlace,
        };

        // Arms hang down however far she leans, so only the turn of the shoulders counts for them.
        Axes arms = upright.TurnLeft(pose[PoseChannel.ShoulderTwist]);
        Vector3 rightShoulder = FindShoulder(chest, side: 1f);
        Vector3 leftShoulder = FindShoulder(chest, side: -1f);
        Axes shovel = PlaceShovel(rightShoulder, arms, upright, shovelLength, shovelTurn, shovelLift);

        return new Skeleton
        {
            Hips = hips.MoveInto(ground),
            Waist = ground.GetPlace(waist),
            Chest = chest.MoveInto(ground),
            Head = head.MoveInto(ground),
            RightLeg = PlaceLeg(hips, PoseChannel.RightFootX, side: 1f),
            LeftLeg = PlaceLeg(hips, PoseChannel.LeftFootX, side: -1f),
            RightArm = PlaceArm(rightShoulder, arms, PoseChannel.RightArmSwing, side: 1f, shovel, PoseChannel.RightGripAt),
            LeftArm = PlaceArm(leftShoulder, arms, PoseChannel.LeftArmSwing, side: -1f, shovel, PoseChannel.LeftGripAt),
            Shovel = shovel.MoveInto(ground),
            Upright = (1f + Angle.Cos(pose[PoseChannel.Roll])) / 2f,
        };
    }

    private static Axes FindGround(Pose pose)
    {
        Axes rolled = Axes.Person.TiltUp(-pose[PoseChannel.Roll]);
        Vector3 middle = new(0f, pose[PoseChannel.RollHeight], 0f);
        return rolled with { Place = middle - rolled.GetWay(middle) };
    }

    private Axes Bend(Axes upright, float leanForward)
    {
        return upright.TiltUp(-leanForward).LeanRight(pose[PoseChannel.LeanRight]);
    }

    private Vector3 FindShoulder(Axes chest, float side)
    {
        return chest.GetPlace(new Vector3(0f, pose[PoseChannel.Shrug] - bones.ShoulderDrop, side * bones.ShoulderWidth));
    }

    private LegJoints PlaceLeg(Axes hips, PoseChannel footChannel, float side)
    {
        float tilt = pose[footChannel + 3];
        Vector3 ball = new(pose[footChannel], pose[footChannel + 1], side * pose[footChannel + 2]);
        float groundShare = Math.Clamp(1f - (ball.Y / ToesReachGround), 0f, 1f);
        float toeBend = Math.Clamp(-tilt, 0f, MostToeBend) * groundShare;
        ball.Y = MathF.Max(ball.Y, FindLowestBall(tilt, toeBend));

        Axes foot = Axes.Person.TurnLeft(-side * pose[footChannel + 4]) with { Place = ball };
        Axes boot = foot.TiltUp(tilt);
        Axes bootTip = foot.TiltUp(tilt + toeBend);
        Vector3 hip = hips.GetPlace(new Vector3(0f, 0f, side * bones.HipWidth));
        Vector3 ankle = boot.GetPlace(new Vector3(-bones.AnkleBack, bones.AnkleHeight, 0f));

        // A knee bends to where the hips and the foot point together.
        Vector3 front = Vector3.Normalize(hips.Forward + foot.Forward);
        Vector3 knee = FindMiddleJoint(hip, ankle, bones.Thigh, bones.Shin, front);
        return new LegJoints(
            ground.GetPlace(hip), ground.GetPlace(knee), ground.GetPlace(ankle), ground.GetWay(front), boot.MoveInto(ground), bootTip.MoveInto(ground));
    }

    /// <summary>Finds how high the ball of a tilted foot has to be, so that the foot stands on the ground and not in it.</summary>
    private float FindLowestBall(float tilt, float toeBend)
    {
        float heel = -bones.HeelBack * Angle.Sin(tilt);
        float toes = bones.ToesFront * Angle.Sin(tilt + toeBend);
        return MathF.Max(-MathF.Min(heel, toes), 0f);
    }

    private ArmJoints PlaceArm(Vector3 shoulder, Axes arms, PoseChannel armChannel, float side, Axes shovel, PoseChannel gripChannel)
    {
        float swing = pose[armChannel];
        float outward = pose[armChannel + 2];
        Vector3 freeElbow = shoulder + (GetArmWay(swing, outward) * bones.UpperArm);
        Vector3 freeHand = freeElbow + (GetArmWay(swing + pose[armChannel + 1], outward - pose[armChannel + 3]) * bones.Forearm);

        float hold = pose[gripChannel + 1];
        Vector3 grip = shovel.GetPlace(new Vector3(pose[gripChannel], 0f, 0f));
        Vector3 hand = Vector3.Lerp(freeHand, grip, hold);
        Vector3 elbowWay = arms.GetWay(ElbowWay with { Z = ElbowWay.Z * side });
        Vector3 holdingElbow = FindMiddleJoint(shoulder, hand, bones.UpperArm, bones.Forearm, elbowWay);
        Vector3 elbow = Vector3.Lerp(freeElbow, holdingElbow, hold);
        return new ArmJoints(ground.GetPlace(shoulder), ground.GetPlace(elbow), ground.GetPlace(hand), ground.GetWay(arms.Forward));

        Vector3 GetArmWay(float forward, float toSide)
        {
            return arms.GetWay(new Vector3(
                Angle.Sin(forward) * Angle.Cos(toSide), -Angle.Cos(forward) * Angle.Cos(toSide), side * Angle.Sin(toSide)));
        }
    }

    private Axes PlaceShovel(Vector3 rightShoulder, Axes arms, Axes upright, float length, float turn, float lift)
    {
        // Turned to the right means turned less to the left.
        Axes shovel = upright.TurnLeft(-turn).TiltUp(lift).LeanRight(pose[PoseChannel.ShovelAround]);
        Vector3 hand = rightShoulder + arms.GetWay(new Vector3(
            pose[PoseChannel.ShovelHandX], pose[PoseChannel.ShovelHandY], pose[PoseChannel.ShovelHandSide]));
        Vector3 tip = new(pose[PoseChannel.ShovelTipX], pose[PoseChannel.ShovelTipY], pose[PoseChannel.ShovelTipSide]);
        Vector3 gripEndByHand = hand - (shovel.Forward * pose[PoseChannel.RightGripAt]);
        Vector3 gripEndByTip = tip - (shovel.Forward * length);
        return shovel with { Place = Vector3.Lerp(gripEndByHand, gripEndByTip, pose[PoseChannel.ShovelIsPlacedByTip]) };
    }

    /// <summary>Finds the middle joint of two bones between two places. Bones that are too short for the way are stretched.</summary>
    private static Vector3 FindMiddleJoint(Vector3 start, Vector3 end, float firstLength, float secondLength, Vector3 bendWay)
    {
        const float SmallestLength = 0.01f;
        Vector3 way = end - start;
        Vector3 direction = way.Length() > SmallestLength ? Vector3.Normalize(way) : -Vector3.UnitY;
        float distance = Math.Clamp(way.Length(), MathF.Abs(firstLength - secondLength) + SmallestLength, firstLength + secondLength);
        float along = ((firstLength * firstLength) - (secondLength * secondLength) + (distance * distance)) / (2f * distance);
        float aside = MathF.Sqrt(MathF.Max((firstLength * firstLength) - (along * along), 0f));
        Vector3 bend = bendWay - (direction * Vector3.Dot(bendWay, direction));
        Vector3 bendDirection = bend.Length() > SmallestLength ? Vector3.Normalize(bend) : Vector3.UnitX;
        return start + (way * (along / distance)) + (bendDirection * aside);
    }
}
