using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>A level that was read from its file and can be played.</summary>
internal sealed class Level
{
    /// <summary>Errors in levels start with this, the way the engine's errors start with a code.</summary>
    public const string ErrorCode = "BREAKOUT1";

    private const char Gap = '.';

    private readonly string fileName;
    private readonly Dictionary<char, BrickType> typesByLetter;

    private Level(string fileName, LevelFile file, Dictionary<char, BrickType> typesByLetter)
    {
        this.fileName = fileName;
        this.typesByLetter = typesByLetter;
        File = file;
    }

    public LevelFile File { get; }

    /// <summary>Reads all levels, in the order in which they are played.</summary>
    /// <exception cref="ShvlchckException">
    /// Thrown when a file has mistakes or a level cannot be played.
    /// </exception>
    public static IReadOnlyList<Level> ReadAll(GameData data, RulesFile rules)
    {
        if (rules.Levels.Count == 0)
        {
            throw new ShvlchckException(ErrorCode, $"{RulesFile.FileName}: 'levels' is empty. Add the name of at least one level.");
        }

        BricksFile bricks = data.Read(BricksFile.FileName, BricksFile.Format);
        return [.. rules.Levels.Select(name => Create(name, data.Read(name, LevelFile.Format), bricks))];
    }

    /// <summary>Checks what the format of the files cannot express.</summary>
    public static Level Create(string fileName, LevelFile file, BricksFile bricks)
    {
        Dictionary<char, BrickType> typesByLetter = [];

        foreach ((string name, BrickType type) in bricks.Types)
        {
            if (!typesByLetter.TryAdd(type.Letter[0], type))
            {
                throw new ShvlchckException(
                    ErrorCode, $"{BricksFile.FileName}: '{name}' has the letter '{type.Letter}', which another brick already has. Choose another.");
            }
        }

        if (FindMistake(file, typesByLetter) is string mistake)
        {
            throw new ShvlchckException(ErrorCode, $"{fileName}: {mistake}");
        }

        return new Level(fileName, file, typesByLetter);
    }

    /// <summary>Makes a new, whole set of bricks.</summary>
    public IReadOnlyList<Brick> CreateBricks()
    {
        List<Brick> bricks = [];

        foreach ((int row, string letters) in File.Rows.Index())
        {
            foreach ((int column, char letter) in letters.Index())
            {
                if (letter != Gap)
                {
                    bricks.Add(new Brick(typesByLetter[letter], Field.GetBrickBox(row, column)));
                }
            }
        }

        return bricks;
    }

    public override string ToString()
    {
        return fileName;
    }

    private static string? FindMistake(LevelFile file, Dictionary<char, BrickType> typesByLetter)
    {
        if (file.Rows.Count > Field.MostRows)
        {
            return $"'rows' has {file.Rows.Count} rows, but only {Field.MostRows} fit. Remove some.";
        }

        if (file.FastestBallSpeed < file.BallSpeed)
        {
            return "'fastestBallSpeed' is lower than 'ballSpeed'. Raise it.";
        }

        foreach ((int row, string letters) in file.Rows.Index())
        {
            foreach (char letter in letters)
            {
                if (letter != Gap && !typesByLetter.ContainsKey(letter))
                {
                    return $"'rows[{row}]' uses '{letter}', but {BricksFile.FileName} has no brick with that letter. It has "
                        + $"{string.Join(", ", typesByLetter.Keys.Order())}.";
                }
            }
        }

        return file.Rows.All(letters => letters.All(letter => letter == Gap))
            ? "'rows' has no bricks, so nobody could win the level. Put a letter from bricks.json in a row."
            : null;
    }
}
