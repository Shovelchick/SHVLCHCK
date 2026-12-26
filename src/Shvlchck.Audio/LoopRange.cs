namespace Shvlchck.Audio;

/// <summary>The part of a sound that repeats.</summary>
/// <param name="Start">The first sample of each channel that belongs to it.</param>
/// <param name="End">The first sample after it.</param>
internal readonly record struct LoopRange(int Start, int End)
{
    public int Length => End - Start;
}
