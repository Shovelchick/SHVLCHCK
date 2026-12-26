using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>A movement that is ready to give the pose of each picture.</summary>
internal sealed class Motion
{
    private readonly IReadOnlyDictionary<PoseChannel, PoseCurve> curves;

    /// <param name="name">The name.</param>
    /// <param name="file">The file that describes it, without mistakes.</param>
    /// <param name="copied">The movements that it copies poses from, by name.</param>
    public Motion(string name, MotionFile file, IReadOnlyDictionary<string, Motion> copied)
    {
        Name = name;
        File = file;
        curves = BuildCurves(copied);
    }

    public string Name { get; }

    public MotionFile File { get; }

    /// <summary>Gets how many pictures are shown in a second, at the usual speed when that depends on the distance.</summary>
    public float UsualFramesPerSecond => File.FramesPerSecond ?? File.PixelsPerSecond!.Value / File.PixelsPerFrame!.Value;

    /// <summary>Gets the numbers that no key pose names, so they are 0.</summary>
    public IEnumerable<PoseChannel> UnnamedChannels => Enum.GetValues<PoseChannel>().Where(channel => !curves.ContainsKey(channel));

    public Pose GetPose(float frame)
    {
        Pose pose = new();

        foreach ((PoseChannel channel, PoseCurve curve) in curves)
        {
            pose[channel] = curve.GetValue(frame);
        }

        return pose;
    }

    /// <summary>Says whether a picture is mirrored.</summary>
    public bool IsMirrored(float frame)
    {
        return File.Keys.LastOrDefault(key => key.At <= frame)?.Mirrored == true;
    }

    private Dictionary<PoseChannel, PoseCurve> BuildCurves(IReadOnlyDictionary<string, Motion> copied)
    {
        Dictionary<PoseChannel, List<CurveKey>> keysByChannel = [];

        foreach (KeyPose keyPose in File.Keys)
        {
            Dictionary<PoseChannel, CurveKey> keys = keyPose.Copy is CopiedPose copy
                ? copied[copy.Motion].CopyKeys(copy.Frame, keyPose.At, UsualFramesPerSecond)
                : [];

            foreach ((PoseChannel channel, float value, bool isEvenAfter) in KeyPoseValues.Read(keyPose))
            {
                keys[channel] = new CurveKey(keyPose.At, value, isEvenAfter);
            }

            foreach ((PoseChannel channel, CurveKey key) in keys)
            {
                keysByChannel.TryAdd(channel, []);
                keysByChannel[channel].Add(key);
            }
        }

        if (File.FarLegFollowsAfterFrames is int followingFrames)
        {
            keysByChannel[PoseChannel.FarFootX] = Delay(keysByChannel[PoseChannel.NearFootX], followingFrames);
            keysByChannel[PoseChannel.FarFootY] = Delay(keysByChannel[PoseChannel.NearFootY], followingFrames);
            keysByChannel[PoseChannel.FarFootTilt] = Delay(keysByChannel[PoseChannel.NearFootTilt], followingFrames);
        }

        float? loopFrames = File.Repeats ? File.Frames : null;
        return keysByChannel.ToDictionary(pair => pair.Key, pair => new PoseCurve(pair.Value, loopFrames));
    }

    /// <summary>Gives the pose of a picture as keys for another movement, which then goes on just as fast.</summary>
    private Dictionary<PoseChannel, CurveKey> CopyKeys(float frame, float newFrame, float newFramesPerSecond)
    {
        float speedShare = UsualFramesPerSecond / newFramesPerSecond;
        Pose pose = GetPose(frame);
        PoseChannel[] unusedPlace = pose[PoseChannel.ShovelIsPlacedByTip] > 0.5f
            ? [PoseChannel.ShovelHandX, PoseChannel.ShovelHandY]
            : [PoseChannel.ShovelTipX, PoseChannel.ShovelTipY];

        return curves
            .Where(pair => !unusedPlace.Contains(pair.Key))
            .ToDictionary(
                pair => pair.Key,
                pair => new CurveKey(newFrame, pose[pair.Key], Slope: pair.Value.GetSlope(frame) * speedShare));
    }

    private List<CurveKey> Delay(IEnumerable<CurveKey> keys, int frames)
    {
        return [.. keys.Select(key => key with { Frame = (key.Frame + frames) % File.Frames }).OrderBy(key => key.Frame)];
    }
}
