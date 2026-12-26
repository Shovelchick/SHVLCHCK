using System.Globalization;
using Shvlchck.Core;
using Shvlchck.Core.Data;

namespace Shvlchck.Engine;

/// <summary>How a game was started.</summary>
internal abstract record GameArguments
{
    private const string Usage = """
        Start a game without options to play it. These are the options:
          --record <file>    Play, and save what you do to a .json file.
          --play <file>      Show what a recording or a script does.
        To run a game without a window, use the run command of the engine, such as:
          dotnet run --project tools/Shvlchck.Cli -- run <program>
        """;

    /// <exception cref="WrongArgumentsException">The options make no sense. The message says why.</exception>
    public static GameArguments Parse(string[] arguments)
    {
        return arguments switch
        {
            [] => new PlayArguments(),
            ["--record", string path] => new RecordArguments(path),
            ["--play", string path] => new PlayBackArguments(path),
            [HeadlessArguments.Option, .. string[] options] => HeadlessArguments.ParseOptions(options),
            ["--record" or "--play"] => throw new WrongArgumentsException($"{arguments[0]} needs the path of a file.\n\n{Usage}"),
            _ => throw new WrongArgumentsException($"The game does not understand '{string.Join(' ', arguments)}'.\n\n{Usage}"),
        };
    }
}

/// <summary>Someone wants to play.</summary>
internal sealed record PlayArguments : GameArguments;

/// <summary>Someone wants to play and record it.</summary>
internal sealed record RecordArguments(string RecordingPath) : GameArguments;

/// <summary>Someone wants to watch a recording or a script.</summary>
internal sealed record PlayBackArguments(string InputPath) : GameArguments;

/// <summary>The run command wants to run the game without a window.</summary>
internal sealed record HeadlessArguments : GameArguments
{
    /// <summary>The run command in tools/Shvlchck.Cli puts this in front of the options that it was given.</summary>
    public const string Option = "--headless";

    /// <summary>Stands for the last step in the list of screenshots.</summary>
    private const string LastStep = "end";

    private static readonly string[] OptionNames = ["--steps", "--input", "--seed", "--screenshots", "--size", "--output"];

    /// <summary>How many steps to run, or null for as many as the input has.</summary>
    public int? Steps { get; private init; }

    public string? InputPath { get; private init; }

    public int? Seed { get; private init; }

    /// <summary>After how many steps to take a screenshot, in order.</summary>
    public IReadOnlyList<int> ScreenshotSteps { get; private init; } = [];

    /// <summary>True to take one after the last step too.</summary>
    public bool HasLastScreenshot { get; private init; }

    public bool HasScreenshots => HasLastScreenshot || ScreenshotSteps.Count > 0;

    public ScreenSize? ScreenSize { get; private init; }

    public required string OutputFolder { get; init; }

    public static HeadlessArguments ParseOptions(string[] options)
    {
        Dictionary<string, string> values = ReadValues(options);
        string[] screenshots = values.GetValueOrDefault("--screenshots")?.Split(',') ?? [];

        HeadlessArguments arguments = new()
        {
            Steps = values.TryGetValue("--steps", out string? steps) ? ReadNumber("--steps", steps) : null,
            InputPath = values.GetValueOrDefault("--input"),
            Seed = values.TryGetValue("--seed", out string? seed) ? ReadNumber("--seed", seed) : null,
            ScreenshotSteps =
                [.. screenshots.Where(step => step != LastStep).Select(step => ReadNumber("--screenshots", step)).Distinct().Order()],
            HasLastScreenshot = screenshots.Contains(LastStep),
            ScreenSize = values.TryGetValue("--size", out string? size) ? ReadSize(size) : null,
            OutputFolder = values.GetValueOrDefault("--output")
                ?? throw new WrongArgumentsException("--output is missing. It is the folder for the results."),
        };

        if (arguments is { Steps: null, InputPath: null })
        {
            throw new WrongArgumentsException("Say how long to run: give --steps <number>, --input <file> or both.");
        }

        return arguments;
    }

    private static Dictionary<string, string> ReadValues(string[] options)
    {
        Dictionary<string, string> values = [];

        for (int index = 0; index < options.Length; index += 2)
        {
            string name = options[index];

            if (!OptionNames.Contains(name))
            {
                string advice = CloseName.Find(name, OptionNames) is string closeName
                    ? $"Did you mean {closeName}?"
                    : $"The options are {string.Join(", ", OptionNames)}.";
                throw new WrongArgumentsException($"There is no option '{name}'. {advice}");
            }

            if (index + 1 == options.Length)
            {
                throw new WrongArgumentsException($"{name} needs a value after it.");
            }

            if (!values.TryAdd(name, options[index + 1]))
            {
                throw new WrongArgumentsException($"{name} is given twice. Remove one of them.");
            }
        }

        return values;
    }

    private static int ReadNumber(string option, string text)
    {
        return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int number)
            ? number
            : throw new WrongArgumentsException(option == "--screenshots"
                ? $"--screenshots has '{text}'. Give numbers of steps with commas between them and without spaces, such as 0,60,end."
                : $"{option} is '{text}'. It must be a whole number, 0 or more.");
    }

    private static ScreenSize ReadSize(string text)
    {
        return text.Split('x') is [string width, string height]
            && int.TryParse(width, NumberStyles.None, CultureInfo.InvariantCulture, out int pixelsWide)
            && int.TryParse(height, NumberStyles.None, CultureInfo.InvariantCulture, out int pixelsHigh)
            && pixelsWide is >= 1 and <= Graphics.Image.MaximumSize
            && pixelsHigh is >= 1 and <= Graphics.Image.MaximumSize
                ? new ScreenSize(pixelsWide, pixelsHigh)
                : throw new WrongArgumentsException($"--size is '{text}'. It must be a width and a height in pixels, such as 1280x720.");
    }
}

/// <summary>The game was started with options that make no sense. The message is ready to show.</summary>
internal sealed class WrongArgumentsException(string message) : Exception(message);
