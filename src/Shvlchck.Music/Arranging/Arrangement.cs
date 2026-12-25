using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Arranging;

/// <summary>A song as it is played, after its mood and remix changed it.</summary>
/// <param name="Score">The notes.</param>
/// <param name="TempoScale">What the tempo is multiplied with.</param>
/// <param name="Cutoff">Frequencies above this one are weakened, in hertz.</param>
internal sealed record Arrangement(Score Score, double TempoScale, float Cutoff);
