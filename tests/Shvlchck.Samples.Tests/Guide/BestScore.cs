using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>The player's best score, which is still there after a restart.</summary>
internal sealed class BestScore
{
    private readonly SafePlayerFiles files;

    public BestScore(PlayerFiles files)
    {
        // A damaged file or a full disk must not keep the player from playing.
        this.files = new SafePlayerFiles(files);
        Points = this.files.Read(BestScoreFile.FileName, BestScoreFile.Format)?.Points ?? 0;
    }

    public int Points { get; private set; }

    /// <summary>Keeps the score if it is the best one.</summary>
    public void Offer(int points)
    {
        if (points <= Points)
        {
            return;
        }

        Points = points;
        files.Write(BestScoreFile.FileName, new BestScoreFile { Points = points }, BestScoreFile.Format);
    }
}

/// <summary>The contents of the player's <c>best-score.json</c>. The game writes it into the player's own folder.</summary>
internal sealed record BestScoreFile
{
    public const string FileName = "best-score.json";

    public static DataFormat<BestScoreFile> Format { get; } = new(
        "best-score", version: 1, "The best score of a player.", BestScoreJson.Default.BestScoreFile);

    [DataValue("The points.", Minimum = 0)]
    public required int Points { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(BestScoreFile))]
internal sealed partial class BestScoreJson : JsonSerializerContext;
