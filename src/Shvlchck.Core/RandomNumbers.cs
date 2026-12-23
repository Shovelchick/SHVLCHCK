namespace Shvlchck.Core;

/// <summary>Random numbers that always follow from the seed. The same seed gives the same numbers in the same order.</summary>
/// <remarks>
/// A game gets one when it starts. Use it for everything in the rules, and never <see cref="System.Random"/> or the clock, or a
/// recorded game would not repeat.<br/>
/// Do not use it while drawing, because the number of pictures is different each time. Make a second one for that.
/// </remarks>
public sealed class RandomNumbers
{
    /// <summary>The state moves on by this much for each number. It is odd, so every state comes up before one repeats.</summary>
    private const ulong Stride = 0x9E3779B97F4A7C15;

    private ulong state;

    /// <summary>Starts a new row of numbers.</summary>
    /// <param name="seed">The number that all the others follow from. Seeds next to each other give unrelated numbers.</param>
    public RandomNumbers(int seed)
    {
        Seed = seed;
        state = (ulong)seed;
    }

    /// <summary>Gets the number that all the others follow from.</summary>
    public int Seed { get; }

    /// <summary>Gives a whole number, such as a roll of a die with <c>NextInteger(1, 6)</c>.</summary>
    /// <param name="lowest">The lowest number that can come up.</param>
    /// <param name="highest">The highest number that can come up. Unlike with <see cref="System.Random"/>, it is included.</param>
    /// <returns>A number from <paramref name="lowest"/> to <paramref name="highest"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="highest"/> is below <paramref name="lowest"/>.
    /// </exception>
    public int NextInteger(int lowest, int highest)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(highest, lowest);
        ulong count = (ulong)((long)highest - lowest) + 1;

        // The upper half of the product is an even share of the range. With at most 2^32 numbers in the range, none of them is
        // more likely than another by more than one part in four billion.
        ulong index = Math.BigMul(NextBits(), count, out _);
        return (int)(lowest + (long)index);
    }

    /// <summary>Gives a number from 0 up to but not including 1.</summary>
    /// <returns>The number.</returns>
    public float NextFloat()
    {
        const int BitsInFraction = 24;
        return (NextBits() >> (64 - BitsInFraction)) * (1f / (1 << BitsInFraction));
    }

    /// <summary>Gives a number between two others, such as a speed.</summary>
    /// <param name="lowest">The lowest number that can come up.</param>
    /// <param name="highest">The number that none is above.</param>
    /// <returns>A number from <paramref name="lowest"/> to <paramref name="highest"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="highest"/> is below <paramref name="lowest"/>, or one of them is not an ordinary number.
    /// </exception>
    public float NextFloat(float lowest, float highest)
    {
        if (!float.IsFinite(highest - lowest) || highest < lowest)
        {
            throw new ArgumentOutOfRangeException(
                nameof(highest), highest, $"highest must be an ordinary number that is not below lowest, which is {lowest}.");
        }

        return Math.Min(highest, lowest + ((highest - lowest) * NextFloat()));
    }

    /// <summary>Says yes or no.</summary>
    /// <param name="chance">How likely a yes is, from 0 for never to 1 for always.</param>
    /// <returns>True for yes.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the chance is not from 0 to 1.
    /// </exception>
    public bool NextBool(float chance = 0.5f)
    {
        if (!(chance >= 0f && chance <= 1f))
        {
            throw new ArgumentOutOfRangeException(nameof(chance), chance, "chance must be from 0 for never to 1 for always.");
        }

        return NextFloat() < chance;
    }

    /// <summary>Picks one thing from a list.</summary>
    /// <typeparam name="T">The type of the things.</typeparam>
    /// <param name="items">The list, which must not be empty.</param>
    /// <returns>One of the things. Each is as likely as the others.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the list is empty.
    /// </exception>
    public T Pick<T>(IReadOnlyList<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        return items.Count == 0
            ? throw new ArgumentException("There is nothing to pick from, because the list is empty.", nameof(items))
            : items[NextInteger(0, items.Count - 1)];
    }

    /// <summary>Puts a list or an array into a random order.</summary>
    /// <typeparam name="T">The type of the things.</typeparam>
    /// <param name="items">What to shuffle.</param>
    public void Shuffle<T>(IList<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        // Each place, from the last to the second, gets one of the things that have no place yet.
        for (int place = items.Count - 1; place > 0; place--)
        {
            int chosen = NextInteger(0, place);
            (items[place], items[chosen]) = (items[chosen], items[place]);
        }
    }

    /// <summary>Gives 64 random bits with the published SplitMix64 method, which needs only one number as its state.</summary>
    internal ulong NextBits()
    {
        state += Stride;
        ulong bits = state;
        bits = (bits ^ (bits >> 30)) * 0xBF58476D1CE4E5B9;
        bits = (bits ^ (bits >> 27)) * 0x94D049BB133111EB;
        return bits ^ (bits >> 31);
    }
}
