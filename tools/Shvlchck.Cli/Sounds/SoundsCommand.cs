using Shvlchck.Cli.Export;

namespace Shvlchck.Cli.Sounds;

/// <summary>Makes the WAV files of a game from their descriptions.</summary>
internal sealed class SoundsCommand(TextWriter output, TextWriter errors)
{
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    public int Run(string programPath)
    {
        try
        {
            IReadOnlyList<MadeSound> sounds = GameSounds.Make(programPath);
            int changedCount = 0;

            foreach (MadeSound sound in sounds.Where(IsNew))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(sound.Path)!);
                File.WriteAllBytes(sound.Path, sound.Contents);
                output.WriteLine($"Saved {sound.Path}");
                changedCount++;
            }

            output.WriteLine($"Sounds made: {sounds.Count}. Files that changed: {changedCount}.");
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception
            is SoundDescriptionException or ExportException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"No sounds were made. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    /// <summary>Files that stay the same are not written, so that the list shows what a change did.</summary>
    private static bool IsNew(MadeSound sound)
    {
        return !File.Exists(sound.Path) || !File.ReadAllBytes(sound.Path).AsSpan().SequenceEqual(sound.Contents);
    }
}
