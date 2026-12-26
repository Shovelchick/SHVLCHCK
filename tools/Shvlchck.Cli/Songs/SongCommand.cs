using System.Diagnostics;
using System.Globalization;
using Shvlchck.Cli.Setup;
using Shvlchck.Core;
using Shvlchck.Music;

namespace Shvlchck.Cli.Songs;

/// <summary>Plays a project of the Soundtrack Editor into a WAV file, to listen to it without a game.</summary>
internal sealed class SongCommand(TextWriter output, TextWriter errors)
{
    private const string WavExtension = ".wav";

    /// <param name="startingFolder">Any folder inside the engine's repository, or inside a game that has a folder of its own.</param>
    /// <param name="songPath">The project file.</param>
    /// <param name="wavPath">Where to save. Without it, the file is named after the song and goes to artifacts/songs.</param>
    public int Run(string startingFolder, string songPath, string? wavPath = null)
    {
        try
        {
            string fullWavPath = Path.GetFullPath(wavPath ?? GetUsualPath(startingFolder, songPath));
            RequireWavExtension(fullWavPath);
            Song song = Song.Read(File.ReadAllBytes(songPath), Path.GetFileName(songPath), songPath);

            Stopwatch stopwatch = Stopwatch.StartNew();
            SongRecording recording = SongRecording.Make(song);
            TimeSpan renderTime = stopwatch.Elapsed;

            Directory.CreateDirectory(Path.GetDirectoryName(fullWavPath)!);
            File.WriteAllBytes(fullWavPath, recording.ToWav());
            output.WriteLine($"Saved {fullWavPath}");
            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"It has {recording.Length.TotalSeconds:0.0} seconds of music: the intro, and then the loop twice. "
                    + $"Rendering it took {renderTime.TotalSeconds:0.0} seconds."));
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception
            is SongFileException or SetupException or ShvlchckException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"No WAV file was made. {exception.Message}");
            return ExitCode.Failed;
        }
    }

    private static string GetUsualPath(string startingFolder, string songPath)
    {
        string name = Path.GetFileNameWithoutExtension(songPath) + WavExtension;
        return Path.Combine(Workplace.FindFrom(startingFolder).WorkFolder, "artifacts", "songs", name);
    }

    /// <summary>Someone who swaps the two paths would otherwise lose the song.</summary>
    private static void RequireWavExtension(string path)
    {
        if (!path.EndsWith(WavExtension, StringComparison.OrdinalIgnoreCase))
        {
            throw new SongFileException($"The file to save is '{path}'. Its name must end in {WavExtension}.");
        }
    }
}
