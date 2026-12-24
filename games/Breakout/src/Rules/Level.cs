using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>A level that was read from its file and can be played.</summary>
internal sealed class Level
{
    private const char Gap = '.';

    private readonly string fileName;
    private readonly Field playingField;
    private readonly Dictionary<char, BrickType> typesByLetter;

    private Level(string fileName, LevelFile file, Field playingField, Dictionary<char, BrickType> typesByLetter)
    {
        this.fileName = fileName;
        this.playingField = playingField;
        this.typesByLetter = typesByLetter;
        File = file;
    }

    public LevelFile File { get; }

    /// <summary>Reads all levels, in the order in which they are played.</summary>
    /// <exception cref="ShvlchckException">
    /// Thrown when a file has mistakes or a level cannot be played.
    /// </exception>
    public static IReadOnlyList<Level> ReadAll(GameData data, RulesFile rules, Field playingField)
    {
        if (rules.Levels.Count == 0)
        {
            throw DataMistake.In(RulesFile.FileName, "'levels' is empty. Add the name of at least one level.");
        }

        BricksFile bricks = data.Read(BricksFile.FileName, BricksFile.Format);
        return [.. rules.Levels.Select(name => Create(name, data.Read(name, LevelFile.Format), bricks, playingField))];
    }

    /// <summary>Checks what the format of the files cannot express.</summary>
    public static Level Create(string fileName, LevelFile file, BricksFile bricks, Field playingField)
    {
        Dictionary<char, BrickType> typesByLetter = [];

        foreach ((string name, BrickType type) in bricks.Types)
        {
            if (!typesByLetter.TryAdd(type.Letter[0], type))
            {
                throw DataMistake.In(
                    BricksFile.FileName, $"'{name}' has the letter '{type.Letter}', which another brick already has. Choose another.");
            }
        }

        if (FindMistake(file, typesByLetter, playingField) is string mistake)
        {
            throw DataMistake.In(fileName, mistake);
        }

        return new Level(fileName, file, playingField, typesByLetter);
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
                    bricks.Add(new Brick(typesByLetter[letter], playingField.GetBrickBox(row, column)));
                }
            }
        }

        return bricks;
    }

    public override string ToString()
    {
        return fileName;
    }

    private static string? FindMistake(LevelFile file, Dictionary<char, BrickType> typesByLetter, Field playingField)
    {
        if (file.Rows.Count > playingField.MostRows)
        {
            return $"'rows' has {file.Rows.Count} rows, but only {playingField.MostRows} fit. Remove some.";
        }

        if (file.FastestBallSpeed < file.BallSpeed)
        {
            return "'fastestBallSpeed' is lower than 'ballSpeed'. Raise it.";
        }

        foreach ((int row, string letters) in file.Rows.Index())
        {
            if (letters.Length != playingField.Columns)
            {
                return $"'rows[{row}]' has {letters.Length} characters, but 'brickColumns' in {FieldFile.FileName} is {playingField.Columns}. "
                    + "Each row needs exactly that many.";
            }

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
