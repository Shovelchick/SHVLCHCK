using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>Goes through a movement picture by picture, so that the hair and the shovel can swing behind.</summary>
/// <param name="puppet">The person.</param>
/// <param name="motions">All movements, by name.</param>
/// <param name="view">To which side she looks.</param>
internal sealed class PuppetPlayer(PuppetFile puppet, IReadOnlyDictionary<string, Motion> motions, View view)
{
    /// <summary>After this many rounds, swinging hair does the same in every round, so the end of a loop fits its start.</summary>
    private const int RoundsBeforeLoop = 5;

    private readonly Queue<Axes> earlierShovels = new();

    private SwingingAngle? shovelTurn;
    private SwingingAngle? shovelLift;
    private float handHeight;
    private float handSpeedUp;
    private SwingingHair[] hair = [];

    /// <summary>Works out all pictures of a movement.</summary>
    public IReadOnlyList<PosedPicture> Play(string name)
    {
        shovelTurn = null;
        earlierShovels.Clear();
        Motion motion = motions[name];

        // What comes before is played too, but only for the swinging.
        foreach (Motion earlier in FindWhatComesBefore(motion))
        {
            _ = PlayOnce(earlier);
        }

        return PlayOnce(motion);
    }

    private List<Motion> FindWhatComesBefore(Motion motion)
    {
        List<Motion> earlier = [];

        if (motion.File.After is string name)
        {
            earlier.AddRange(FindWhatComesBefore(motions[name]));
            earlier.Add(motions[name]);
        }

        if (motion.File.Repeats)
        {
            earlier.AddRange(Enumerable.Repeat(motion, RoundsBeforeLoop));
        }

        return earlier;
    }

    private List<PosedPicture> PlayOnce(Motion motion)
    {
        return [.. Enumerable.Range(0, motion.File.Frames).Select(frame => PoseFrame(motion, frame))];
    }

    private PosedPicture PoseFrame(Motion motion, int frame)
    {
        Pose pose = motion.GetPose(frame, view.FrontShare);
        SkeletonBuilder builder = new(pose, puppet.Bones);
        float seconds = 1f / motion.UsualFramesPerSecond;
        Skeleton stiff = builder.Build(puppet.Shovel.Length, pose[PoseChannel.ShovelTurn], pose[PoseChannel.ShovelLift]);
        bool isFirst = shovelTurn is null;
        MoveShovel(pose, stiff, seconds);

        // A blade in the ground does not swing, and neither does a shovel in both hands.
        float held = MathF.Max(pose[PoseChannel.ShovelIsPlacedByTip], pose[PoseChannel.LeftGripHold]);
        Skeleton skeleton = builder.Build(
            puppet.Shovel.Length,
            float.Lerp(shovelTurn!.Angle, pose[PoseChannel.ShovelTurn], held),
            float.Lerp(shovelLift!.Angle, pose[PoseChannel.ShovelLift], held));

        if (isFirst)
        {
            hair = [.. puppet.Hair.Select(part => new SwingingHair(part, skeleton))];
        }

        Vector3 air = new(pose[PoseChannel.AirX] - (motion.File.PixelsPerSecond ?? 0f), pose[PoseChannel.AirY], pose[PoseChannel.AirSide]);
        Array.ForEach(hair, part => part.Move(skeleton, air, seconds));

        Axes picture = Skeleton.GetAxes(view);
        Skeleton seen = skeleton.SeeFrom(view, puppet.Slant);
        return new PosedPicture(
            seen,
            [.. hair.Select(part => (IReadOnlyList<Vector3>)[.. part.Joints.Select(picture.GetPlace)])],
            RememberShovel(seen.Shovel, motion.File.Streak is StreakFrames streak && frame >= streak.From && frame <= streak.To),
            pose[PoseChannel.EyesClosed] > 0.5f);
    }

    private void MoveShovel(Pose pose, Skeleton stiff, float seconds)
    {
        float newHandHeight = stiff.Shovel.GetPlace(new Vector3(pose[PoseChannel.RightGripAt], 0f, 0f)).Y;

        if (shovelTurn is null || shovelLift is null)
        {
            shovelTurn = new SwingingAngle(puppet.Shovel, pose[PoseChannel.ShovelTurn]);
            shovelLift = new SwingingAngle(puppet.Shovel, pose[PoseChannel.ShovelLift]);
            handSpeedUp = 0f;
        }
        else
        {
            // The blade stays where it is when the hand is pulled up, so it turns down around the hand.
            float newHandSpeedUp = (newHandHeight - handHeight) / seconds;
            shovelLift.Push(-(newHandSpeedUp - handSpeedUp) * puppet.Shovel.Weight * Angle.Cos(shovelLift.Angle));
            handSpeedUp = newHandSpeedUp;
        }

        handHeight = newHandHeight;
        shovelTurn.Move(pose[PoseChannel.ShovelTurn], seconds);
        shovelLift.Move(pose[PoseChannel.ShovelLift], seconds);
    }

    /// <summary>Gives where the shovel was in the last few pictures, from the earliest to this one.</summary>
    /// <param name="shovel">Where the shovel is now.</param>
    /// <param name="leavesStreak">Whether the earlier places count. Without them there is no streak.</param>
    private Axes[] RememberShovel(Axes shovel, bool leavesStreak)
    {
        if (!leavesStreak)
        {
            earlierShovels.Clear();
        }

        earlierShovels.Enqueue(shovel);

        while (earlierShovels.Count > puppet.Streak.Frames + 1)
        {
            earlierShovels.Dequeue();
        }

        return [.. earlierShovels];
    }
}
