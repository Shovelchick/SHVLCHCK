using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>The best games, with the highest score first.</summary>
internal sealed class HighScoreTable
{
    private readonly int mostScores;
    private readonly List<HighScore> scores;

    /// <param name="scores">The games so far, in any order.</param>
    /// <param name="mostScores">How many games to keep.</param>
    public HighScoreTable(IEnumerable<HighScore> scores, int mostScores)
    {
        this.mostScores = mostScores;

        // This sorting keeps games with the same score in their order.
        this.scores = [.. scores.OrderByDescending(score => score.Score).Take(mostScores)];
    }

    public IReadOnlyList<HighScore> Scores => scores;

    /// <summary>Adds a game if it is good enough. A game without points never is.</summary>
    /// <returns>Its place, where 0 is the best, or null when it is not in the list.</returns>
    public int? Add(HighScore newScore)
    {
        // Who reached a score first stays ahead.
        int place = scores.TakeWhile(score => score.Score >= newScore.Score).Count();

        if (newScore.Score <= 0 || place >= mostScores)
        {
            return null;
        }

        scores.Insert(place, newScore);

        if (scores.Count > mostScores)
        {
            scores.RemoveAt(mostScores);
        }

        return place;
    }
}
