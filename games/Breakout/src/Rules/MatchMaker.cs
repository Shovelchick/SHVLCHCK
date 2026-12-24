using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Rules;

/// <summary>Reads the rules, the field and the levels once, and starts matches with them.</summary>
internal sealed class MatchMaker
{
    private readonly IReadOnlyList<Level> levels;

    /// <exception cref="ShvlchckException">
    /// Thrown when a file has mistakes or a level cannot be played.
    /// </exception>
    public MatchMaker(GameData data)
    {
        Rules = data.Read(RulesFile.FileName, RulesFile.Format);
        Field = new Field(data.Read(FieldFile.FileName, FieldFile.Format), Rules);
        levels = Level.ReadAll(data, Rules, Field);
    }

    public RulesFile Rules { get; }

    public Field Field { get; }

    /// <summary>Makes a new match, which starts at the first level.</summary>
    public Match CreateMatch()
    {
        return new Match(levels, Rules, Field);
    }
}
