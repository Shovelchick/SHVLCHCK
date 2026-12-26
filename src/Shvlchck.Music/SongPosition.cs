namespace Shvlchck.Music;

/// <summary>Where a song is, as musicians count it.</summary>
/// <param name="Section">The section that plays.</param>
/// <param name="Bar">The bar in this section, where 1 is the first one.</param>
/// <param name="Beat">The beat in this bar, from 1 to 4.</param>
public readonly record struct SongPosition(SongSection Section, int Bar, int Beat);
