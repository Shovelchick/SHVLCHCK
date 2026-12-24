namespace Shvlchck.Core.Tests;

public sealed class RandomNumbersTests
{
    [Fact]
    public void TheNumbersAreThoseOfThePublishedMethod()
    {
        // The well-known first numbers of SplitMix64 for this seed. If they change, old recordings no longer repeat.
        RandomNumbers random = new(1234567);

        Assert.Equal(
            [6457827717110365317, 3203168211198807973, 9817491932198370423, 4593380528125082431, 16408922859458223821],
            Enumerable.Range(0, 5).Select(_ => random.NextBits()));
    }

    [Fact]
    public void TheSameSeedGivesTheSameNumbersAndAnotherSeedDoesNot()
    {
        Assert.Equal(Roll(new RandomNumbers(5)), Roll(new RandomNumbers(5)));
        Assert.NotEqual(Roll(new RandomNumbers(5)), Roll(new RandomNumbers(6)));
        Assert.Equal(5, new RandomNumbers(5).Seed);
    }

    [Fact]
    public void WholeNumbersIncludeBothEndsAndComeUpEvenly()
    {
        RandomNumbers random = new(1);
        int[] counts = new int[6];

        for (int count = 0; count < 60_000; count++)
        {
            counts[random.NextInteger(-2, 3) + 2]++;
        }

        Assert.All(counts, count => Assert.InRange(count, 9_500, 10_500));
        Assert.Equal(4, random.NextInteger(4, 4));
    }

    [Fact]
    public void TheWholeRangeOfWholeNumbersCanBeUsed()
    {
        RandomNumbers random = new(1);
        int[] numbers = [.. Enumerable.Range(0, 1000).Select(_ => random.NextInteger(int.MinValue, int.MaxValue))];

        Assert.Contains(numbers, number => number < int.MinValue / 2);
        Assert.Contains(numbers, number => number > int.MaxValue / 2);
    }

    [Fact]
    public void FractionsStayInTheirRange()
    {
        RandomNumbers random = new(2);

        for (int count = 0; count < 10_000; count++)
        {
            Assert.InRange(random.NextFloat(), 0f, MathF.BitDecrement(1f));
            Assert.InRange(random.NextFloat(-3f, 0.5f), -3f, 0.5f);
        }

        Assert.Equal(2f, random.NextFloat(2f, 2f));
    }

    [Fact]
    public void AChanceDecidesHowOftenTheAnswerIsYes()
    {
        RandomNumbers random = new(3);

        Assert.InRange(Enumerable.Range(0, 10_000).Count(_ => random.NextBool(0.2f)), 1_850, 2_150);
        Assert.DoesNotContain(Enumerable.Range(0, 1_000), _ => random.NextBool(0f));
        Assert.All(Enumerable.Range(0, 1_000), _ => Assert.True(random.NextBool(1f)));
    }

    [Fact]
    public void ShufflingAndPickingUseEveryThing()
    {
        RandomNumbers random = new(4);
        int[] items = [.. Enumerable.Range(0, 20)];

        random.Shuffle(items);

        Assert.NotEqual(Enumerable.Range(0, 20), items);
        Assert.Equal(Enumerable.Range(0, 20), items.Order());
        Assert.Equal(20, Enumerable.Range(0, 1_000).Select(_ => random.Pick(items)).Distinct().Count());
    }

    [Fact]
    public void ImpossibleRequestsAreRejected()
    {
        RandomNumbers random = new(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInteger(2, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextFloat(2f, 1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextFloat(0f, float.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextBool(1.5f));
        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextBool(float.NaN));
        Assert.Throws<ArgumentException>(() => random.Pick(Array.Empty<int>()));
    }

    private static List<int> Roll(RandomNumbers random)
    {
        return [.. Enumerable.Range(0, 20).Select(_ => random.NextInteger(1, 1000))];
    }
}
