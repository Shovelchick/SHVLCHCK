using System.Diagnostics;
using System.Globalization;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine;

/// <summary>Plays a game without a window for the run command, and saves screenshots and the state.</summary>
internal sealed class HeadlessRun(HeadlessArguments arguments, GameData data, TextWriter output, TextWriter errors)
{
    private const string StateFileName = "state.json";

    /// <summary>What the game's code is doing right now, for an error message.</summary>
    private string activity = "starting";

    /// <summary>True while a result is written, because an error is then not the fault of the game's code.</summary>
    private bool isSaving;

    /// <returns>The exit code.</returns>
    public int Run<TGame>(Func<GameStart, TGame> createGame)
        where TGame : Game
    {
        GameSettings settings = GameSettings.From(data);
        InputRecording? input = arguments.InputPath is null
            ? null
            : InputPath.Load(arguments.InputPath, settings, arguments.Seed);
        int seed = input?.Seed ?? arguments.Seed ?? GameRunner.DefaultSeed;
        int steps = arguments.Steps ?? input!.StepCount;
        ThrowIfScreenshotIsTooLate(steps);

        using StuckGameGuard guard = new(EndStuckGame);
        guard.Start();

        try
        {
            Save(arguments.OutputFolder, folder => Directory.CreateDirectory(folder));
            using HeadlessGame<TGame> game = HeadlessGame.Start(
                createGame, seed, arguments.HasScreenshots, arguments.ScreenSize, data);
            return Play(game, input, seed, steps, guard);
        }
        catch (ShvlchckException exception)
        {
            errors.WriteLine($"The game failed while {activity}. {exception.Message}");
            return GameExitCode.Failed;
        }
        catch (Exception exception) when (isSaving && (exception is IOException or UnauthorizedAccessException))
        {
            errors.WriteLine($"Could not save the results. {exception.Message} Choose another folder with --output.");
            return GameExitCode.Failed;
        }
        catch (Exception exception)
        {
            errors.WriteLine($"The game's code failed while {activity}. {exception}");
            return GameExitCode.GameCrashed;
        }
    }

    private int Play<TGame>(HeadlessGame<TGame> game, InputRecording? input, int seed, int steps, StuckGameGuard guard)
        where TGame : Game
    {
        long startedAt = Stopwatch.GetTimestamp();
        List<Screenshot> screenshots = [];
        TakeDueScreenshot();

        void AfterStep()
        {
            guard.ReportProgress();
            TakeDueScreenshot();
            activity = DescribeStep(game.StepCount, game.StepsPerSecond);
        }

        void TakeDueScreenshot()
        {
            if (arguments.ScreenshotSteps.Contains((int)game.StepCount))
            {
                screenshots.Add(TakeScreenshot(game));
            }
        }

        activity = DescribeStep(0, game.StepsPerSecond);
        PlaySteps(game, input, steps, AfterStep);
        TimeSpan duration = Stopwatch.GetElapsedTime(startedAt);

        if (arguments.HasLastScreenshot && screenshots.LastOrDefault()?.Step != game.StepCount)
        {
            screenshots.Add(TakeScreenshot(game));
        }

        if (!arguments.HasScreenshots)
        {
            activity = "drawing";
            game.DrawFrame();
        }

        return Report(game, seed, screenshots, duration);
    }

    /// <summary>Plays the input. If more steps are wanted than it has, the player does nothing for the rest.</summary>
    private static void PlaySteps<TGame>(HeadlessGame<TGame> game, InputRecording? input, int steps, Action afterStep)
        where TGame : Game
    {
        if (input is not null && steps > 0)
        {
            game.Play(input.TakeFirst(steps), afterStep);
        }

        long stepsLeft = steps - game.StepCount;

        if (stepsLeft > 0 && !game.IsClosed)
        {
            game.Play($"wait {stepsLeft} steps", afterStep);
        }
    }

    private Screenshot TakeScreenshot<TGame>(HeadlessGame<TGame> game)
        where TGame : Game
    {
        activity = $"drawing after {game.StepCount} steps";
        string fileName = string.Create(CultureInfo.InvariantCulture, $"step-{game.StepCount}.png");
        Image picture = game.TakeScreenshot();
        Save(Path.Combine(arguments.OutputFolder, fileName), picture.SavePng);
        return new Screenshot(game.StepCount, fileName, game.GetState());
    }

    private int Report<TGame>(HeadlessGame<TGame> game, int seed, List<Screenshot> screenshots, TimeSpan duration)
        where TGame : Game
    {
        activity = "reporting its state";
        GameState state = game.GetState();
        string statePath = Path.Combine(arguments.OutputFolder, StateFileName);
        string report = CreateReport(game, seed, screenshots, state).ToJson();
        Save(statePath, path => File.WriteAllText(path, report));

        double gameSeconds = (double)game.StepCount / game.StepsPerSecond;
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"Ran {game.StepCount} steps ({gameSeconds:0.0} seconds of the game) in {duration.TotalSeconds:0.0} seconds with seed {seed}."));

        if (game.IsClosed)
        {
            output.WriteLine($"The game closed itself after {game.StepCount} steps.");
        }

        foreach (Screenshot screenshot in screenshots)
        {
            output.WriteLine($"Screenshot: {Describe(Path.Combine(arguments.OutputFolder, screenshot.FileName))}");
        }

        output.WriteLine(DescribeSounds(game.PlayedSounds));
        output.WriteLine($"State: {Describe(statePath)}");
        output.WriteLine(state.IsEmpty
            ? "The game says nothing about its state. Override ReportState in the game's class to change that."
            : state.ToJson());

        return FindMissingScreenshots(game.StepCount);
    }

    /// <summary>A game that closes itself early never reaches the later screenshots.</summary>
    private int FindMissingScreenshots(long stepCount)
    {
        int[] missing = [.. arguments.ScreenshotSteps.Where(step => step > stepCount)];

        if (missing.Length == 0)
        {
            return GameExitCode.Success;
        }

        errors.WriteLine(
            $"There are no screenshots for these steps, because the game closed itself before them: {string.Join(", ", missing)}.");
        return GameExitCode.Failed;
    }

    private static GameState CreateReport<TGame>(
        HeadlessGame<TGame> game, int seed, List<Screenshot> screenshots, GameState state)
        where TGame : Game
    {
        // Nothing here may depend on the clock, so that two runs can be compared as whole files.
        GameState report = new();
        report.Add("steps", game.StepCount);
        report.Add("seed", seed);
        report.Add("closedItself", game.IsClosed);
        report.AddGroup("state", state);
        report.AddList("sounds", game.PlayedSounds, (group, sound) =>
        {
            group.Add("step", sound.Step);
            group.Add("file", sound.File);
            group.Add("isMusic", sound.IsMusic);
            group.Add("isLoop", sound.IsLoop);
            group.Add("volume", sound.Volume);
            group.Add("pan", sound.Pan);
            group.Add("pitch", sound.Pitch);

            if (sound.StoppedStep is long stoppedStep)
            {
                group.Add("stoppedStep", stoppedStep);
            }
        });
        report.AddList("screenshots", screenshots, (group, screenshot) =>
        {
            group.Add("step", screenshot.Step);
            group.Add("file", screenshot.FileName);
            group.AddGroup("state", screenshot.State);
        });
        return report;
    }

    private void ThrowIfScreenshotIsTooLate(int steps)
    {
        if (arguments.ScreenshotSteps.LastOrDefault() > steps)
        {
            throw new WrongArgumentsException(
                $"--screenshots has step {arguments.ScreenshotSteps[^1]}, but the run ends after {steps} steps. Raise --steps.");
        }
    }

    private void Save(string path, Action<string> write)
    {
        isSaving = true;
        write(path);
        isSaving = false;
    }

    private void EndStuckGame()
    {
        errors.WriteLine(
            $"The game's code did not finish {activity} within {StuckGameGuard.MostSeconds} seconds. Look for a loop that never ends.");
        errors.Flush();
        Environment.Exit(GameExitCode.GameCrashed);
    }

    private static string DescribeStep(long stepNumber, int stepsPerSecond)
    {
        return string.Create(
            CultureInfo.InvariantCulture, $"running step {stepNumber} (at {(double)stepNumber / stepsPerSecond:0.00} seconds)");
    }

    /// <summary>Counts how often each file started. The whole list can be very long, so only the file has it.</summary>
    private static string DescribeSounds(IReadOnlyList<PlayedSound> sounds)
    {
        if (sounds.Count == 0)
        {
            return "Sounds: the game started none.";
        }

        IEnumerable<string> counts = sounds
            .GroupBy(sound => sound.File)
            .Select(group => string.Create(CultureInfo.InvariantCulture, $"{group.Key} ({group.Count()})"));
        int stillPlaying = sounds.Count(sound => (sound.IsLoop || sound.IsMusic) && sound.StoppedStep is null);
        string stops = stillPlaying == 0 ? "" : $" {stillPlaying} of them still played at the end.";
        return $"Sounds started: {string.Join(", ", counts)}.{stops} The state file lists the step of each one, and when it stopped.";
    }

    private static string Describe(string path)
    {
        return path.Replace('\\', '/');
    }

    private sealed record Screenshot(long Step, string FileName, GameState State);
}
