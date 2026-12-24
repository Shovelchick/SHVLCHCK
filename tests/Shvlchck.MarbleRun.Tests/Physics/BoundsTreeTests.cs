using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

public sealed class BoundsTreeTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(700)]
    public void TheTreeFindsExactlyWhatLookingAtEverythingFinds(int itemCount)
    {
        Random random = new(itemCount);
        Bounds[] items = [.. Enumerable.Range(0, itemCount).Select(_ => CreateRandomBounds(random, largest: 2.0))];
        BoundsTree tree = new(items);

        for (int search = 0; search < 500; search++)
        {
            Bounds area = CreateRandomBounds(random, largest: 6.0);
            List<int> found = [];
            tree.FindOverlapping(area, found);

            Assert.Equal(Enumerable.Range(0, itemCount).Where(index => items[index].Overlaps(area)), found.Order());
        }
    }

    [Fact]
    public void ManyItemsAtTheSamePlaceAreAllFound()
    {
        Bounds item = Bounds.Around(PreciseVector.Zero, 1.0);
        BoundsTree tree = new([.. Enumerable.Repeat(item, 1000)]);
        List<int> found = [];

        tree.FindOverlapping(item, found);

        Assert.Equal(Enumerable.Range(0, 1000), found.Order());
    }

    private static Bounds CreateRandomBounds(Random random, double largest)
    {
        PreciseVector center = new(
            (random.NextDouble() - 0.5) * 20.0, (random.NextDouble() - 0.5) * 4.0, (random.NextDouble() - 0.5) * 20.0);
        return Bounds.Around(center, random.NextDouble() * largest * 0.5);
    }
}
