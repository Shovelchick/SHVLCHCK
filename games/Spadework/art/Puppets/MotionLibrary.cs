using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>Reads all movements of a puppet, and finds the mistakes that no schema can find.</summary>
internal static class MotionLibrary
{
    /// <summary>Errors of the art program start with this.</summary>
    public const string ErrorCode = "SPADEWORK2";

    private const string FileExtension = ".json";

    /// <summary>These can be left out of all key poses, and are 0 then.</summary>
    private static readonly PoseChannel[] OptionalChannels =
    [
        PoseChannel.HipTwist, PoseChannel.ShoulderTwist, PoseChannel.Curl, PoseChannel.Shrug, PoseChannel.HeadTurn,
        PoseChannel.EyesClosed, PoseChannel.AirX, PoseChannel.AirY, PoseChannel.ShovelHandX, PoseChannel.ShovelHandY,
        PoseChannel.ShovelTipX, PoseChannel.ShovelTipY,
    ];

    /// <summary>Reads every file in the folder of the movements. The name of a movement is the name of its file.</summary>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static IReadOnlyDictionary<string, Motion> Read(GameData data)
    {
        Dictionary<string, MotionFile> files = data.FileNames
            .Where(name => name.StartsWith(MotionFile.Folder, StringComparison.Ordinal) && name.EndsWith(FileExtension, StringComparison.Ordinal))
            .ToDictionary(name => name[MotionFile.Folder.Length..^FileExtension.Length], name => data.Read(name, MotionFile.Format));

        foreach ((string name, MotionFile file) in files)
        {
            if (FindMistake(file, files) is string mistake)
            {
                throw CreateError(name, mistake);
            }
        }

        Dictionary<string, Motion> motions = [];

        foreach (string name in files.Keys)
        {
            Add(name, files, motions, []);
        }

        return motions;
    }

    /// <summary>Makes a movement after those that it copies poses from.</summary>
    private static void Add(
        string name, Dictionary<string, MotionFile> files, Dictionary<string, Motion> motions, IReadOnlyList<string> waiting)
    {
        if (motions.ContainsKey(name))
        {
            return;
        }

        if (waiting.Contains(name))
        {
            throw CreateError(name, $"It copies a pose from itself, by way of {string.Join(", ", waiting)}. Write one of the poses out.");
        }

        foreach (string source in files[name].Keys.Select(key => key.Copy?.Motion).OfType<string>().Distinct())
        {
            Add(source, files, motions, [.. waiting, name]);
        }

        Motion motion = new(name, files[name], motions);

        if (motion.UnnamedChannels.Except(OptionalChannels).ToList() is { Count: > 0 } missing)
        {
            throw CreateError(name, $"No key pose names {string.Join(", ", missing)}. Name them in the first key pose, or copy a pose there.");
        }

        motions.Add(name, motion);
    }

    private static string? FindMistake(MotionFile file, Dictionary<string, MotionFile> files)
    {
        return FindMistakeInKeys(file)
            ?? MotionTimingCheck.FindMistake(file, files.Keys)
            ?? FindMistakeInCopiedNames(file, files)
            ?? FindMistakeInFarLeg(file);
    }

    private static string? FindMistakeInKeys(MotionFile file)
    {
        if (file.Keys.Count == 0)
        {
            return "It has no key poses. Add at least one to 'keys'.";
        }

        for (int index = 1; index < file.Keys.Count; index++)
        {
            if (file.Keys[index].At <= file.Keys[index - 1].At)
            {
                return $"The key pose at {file.Keys[index].At} comes after the one at {file.Keys[index - 1].At}. Put them in order.";
            }
        }

        return null;
    }

    private static string? FindMistakeInCopiedNames(MotionFile file, Dictionary<string, MotionFile> files)
    {
        IEnumerable<string?> names = [file.After, .. file.Keys.Select(key => key.Copy?.Motion)];
        return names
            .Select(name => MotionTimingCheck.FindUnknownName(name, files.Keys))
            .FirstOrDefault(mistake => mistake is not null);
    }

    private static string? FindMistakeInFarLeg(MotionFile file)
    {
        return file.FarLegFollowsAfterFrames is not null && !file.Repeats
            ? "'farLegFollowsAfterFrames' works only in a movement that repeats."
            : null;
    }

    private static ShvlchckException CreateError(string name, string message)
    {
        return new ShvlchckException(ErrorCode, $"{MotionFile.Folder}{name}{FileExtension}: {message}");
    }
}
