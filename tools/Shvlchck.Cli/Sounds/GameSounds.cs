using Shvlchck.Cli.Data;
using Shvlchck.Core;
using Shvlchck.Core.Data;

namespace Shvlchck.Cli.Sounds;

/// <summary>Finds the sound descriptions of a game, and makes the contents of its WAV files.</summary>
internal static class GameSounds
{
    /// <summary>It is next to the data folder and not in it, because players do not need the descriptions.</summary>
    private const string DescriptionsFolderName = "sounds";

    private const string DescriptionExtension = ".json";

    /// <summary>Makes all sounds, and writes nothing.</summary>
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    /// <returns>The sounds, in the order of their names.</returns>
    /// <exception cref="SoundDescriptionException">
    /// Thrown when there are no descriptions, or when some have mistakes. The message lists all of them.
    /// </exception>
    public static IReadOnlyList<MadeSound> Make(string programPath)
    {
        string dataFolder = GameDataFolder.Find(programPath);
        string folder = Path.Combine(Path.GetDirectoryName(dataFolder)!, DescriptionsFolderName).Replace('\\', '/');

        if (!Directory.Exists(folder))
        {
            throw new SoundDescriptionException(
                $"There is no folder '{folder}'. Put a file into it for each sound, such as '{folder}/hit.json'.");
        }

        using FolderSource source = new(folder);
        List<MadeSound> sounds = [];
        List<string> mistakes = [];

        foreach (string name in source.FileNames.Where(name => name.EndsWith(DescriptionExtension, StringComparison.Ordinal)))
        {
            try
            {
                string soundName = name[..^DescriptionExtension.Length] + ".wav";
                sounds.Add(new MadeSound($"{dataFolder}/sounds/{soundName}", Make(source, name)));
            }
            catch (Exception exception) when (exception is ShvlchckException or SoundDescriptionException)
            {
                mistakes.Add(exception.Message);
            }
        }

        if (mistakes.Count > 0)
        {
            throw new SoundDescriptionException(string.Join(Environment.NewLine, mistakes));
        }

        return sounds.Count > 0
            ? sounds
            : throw new SoundDescriptionException($"There is no {DescriptionExtension} file in '{folder}'.");
    }

    private static byte[] Make(FolderSource source, string name)
    {
        string displayName = source.Describe(name);

        if (DataNames.FindMistake(name) is string mistake)
        {
            throw new SoundDescriptionException($"{mistake} Rename the file.");
        }

        SoundDescription description = SoundDescription.Format.Read(
            source.Read(name), displayName, otherFiles: null, DataErrorCodes.MistakeInFile);

        try
        {
            return WavWriter.Write(SoundMaker.Make(description));
        }
        catch (SoundDescriptionException exception)
        {
            throw new SoundDescriptionException($"{displayName}: {exception.Message}");
        }
    }
}

/// <summary>A sound that was made but not saved yet.</summary>
/// <param name="Path">Where its WAV file belongs.</param>
/// <param name="Contents">The contents of that file.</param>
internal sealed record MadeSound(string Path, byte[] Contents);
