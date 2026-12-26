using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>Reads all movements of the person, and finds the mistakes that no schema can find.</summary>
internal static class MotionLibrary
{
    /// <summary>Errors of the art program start with this.</summary>
    public const string ErrorCode = "DEEPSETT2";

    private const string FileExtension = ".json";

    /// <summary>The first key pose has to name these. Everything else is 0 when no key pose names it.</summary>
    private static readonly PoseChannel[] NeededChannels =
    [
        PoseChannel.HipsX, PoseChannel.HipsY, PoseChannel.Lean,
        PoseChannel.RightFootX, PoseChannel.RightFootY, PoseChannel.LeftFootX, PoseChannel.LeftFootY,
        PoseChannel.RightArmSwing, PoseChannel.LeftArmSwing,
        PoseChannel.ShovelTurn, PoseChannel.ShovelLift, PoseChannel.RightGripAt, PoseChannel.LeftGripAt,
    ];

    /// <summary>Reads every file in the folder of the movements. The name of a movement is the name of its file.</summary>
    /// <param name="data">The folder with the text files.</param>
    /// <param name="sheets">The names of the sheets.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static IReadOnlyDictionary<string, Motion> Read(GameData data, IReadOnlyCollection<string> sheets)
    {
        Dictionary<string, MotionFile> files = data.FileNames
            .Where(name => name.StartsWith(MotionFile.Folder, StringComparison.Ordinal) && name.EndsWith(FileExtension, StringComparison.Ordinal))
            .ToDictionary(name => name[MotionFile.Folder.Length..^FileExtension.Length], name => data.Read(name, MotionFile.Format));

        foreach ((string name, MotionFile file) in files)
        {
            if (FindMistake(file, files, sheets) is string mistake)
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

        foreach (string source in FindAllKeys(files[name]).Select(key => key.Copy?.Motion).OfType<string>().Distinct())
        {
            Add(source, files, motions, [.. waiting, name]);
        }

        Motion motion = new(name, files[name], motions);

        if (motion.UnnamedChannels.Intersect(NeededChannels).ToList() is { Count: > 0 } missing)
        {
            throw CreateError(name, $"No key pose names {string.Join(", ", missing)}. Name them in the first key pose, or copy a pose there.");
        }

        motions.Add(name, motion);
    }

    private static IEnumerable<KeyPose> FindAllKeys(MotionFile file)
    {
        return file.Keys.Concat(file.KeysFromFront ?? []);
    }

    private static string? FindMistake(MotionFile file, Dictionary<string, MotionFile> files, IReadOnlyCollection<string> sheets)
    {
        return FindUnknownSheet(file, sheets)
            ?? FindMistakeInKeys(file.Keys)
            ?? (file.KeysFromFront is null ? null : FindMistakeInKeys(file.KeysFromFront))
            ?? MotionTimingCheck.FindMistake(file, files.Keys)
            ?? FindMistakeInCopiedNames(file, files)
            ?? FindNextOnOtherSheet(file, files)
            ?? FindMistakeInLeftLeg(file);
    }

    private static string? FindUnknownSheet(MotionFile file, IReadOnlyCollection<string> sheets)
    {
        return sheets.Contains(file.Sheet)
            ? null
            : $"There is no sheet '{file.Sheet}' in {PuppetFile.FileName}. The sheets are {string.Join(", ", sheets)}.";
    }

    private static string? FindMistakeInKeys(IReadOnlyList<KeyPose> keys)
    {
        if (keys.Count == 0)
        {
            return "It has no key poses. Add at least one to 'keys', and leave out 'keysFromFront' when it is empty.";
        }

        for (int index = 1; index < keys.Count; index++)
        {
            if (keys[index].At <= keys[index - 1].At)
            {
                return $"The key pose at {keys[index].At} comes after the one at {keys[index - 1].At}. Put them in order.";
            }
        }

        return null;
    }

    private static string? FindMistakeInCopiedNames(MotionFile file, Dictionary<string, MotionFile> files)
    {
        IEnumerable<string?> names = [file.After, .. FindAllKeys(file).Select(key => key.Copy?.Motion)];
        return names
            .Select(name => MotionTimingCheck.FindUnknownName(name, files.Keys))
            .FirstOrDefault(mistake => mistake is not null);
    }

    private static string? FindNextOnOtherSheet(MotionFile file, Dictionary<string, MotionFile> files)
    {
        return file.Next is NextMotion next && files[next.Motion].Sheet != file.Sheet
            ? $"The next movement '{next.Motion}' is on the sheet '{files[next.Motion].Sheet}', and this one on '{file.Sheet}'. Put both on the same sheet, or leave out 'next' and let the game start it."
            : null;
    }

    private static string? FindMistakeInLeftLeg(MotionFile file)
    {
        return file.LeftLegFollowsAfterFrames is not null && !file.Repeats
            ? "'leftLegFollowsAfterFrames' works only in a movement that repeats."
            : null;
    }

    private static ShvlchckException CreateError(string name, string message)
    {
        return new ShvlchckException(ErrorCode, $"{MotionFile.Folder}{name}{FileExtension}: {message}");
    }
}
