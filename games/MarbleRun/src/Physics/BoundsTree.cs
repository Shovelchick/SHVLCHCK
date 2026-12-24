namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>
/// Finds the few boxes near a place without looking at all of them. Every branch has a box around everything below it, so a
/// whole branch is skipped when its box is too far away.
/// </summary>
internal sealed class BoundsTree
{
    private const int MostItemsInLeaf = 4;

    /// <summary>Each branch halves the number of items, so even a billion of them need fewer levels than this.</summary>
    private const int MostLevels = 64;

    private readonly Bounds[] items;

    /// <summary>The numbers of the items, in the order in which the leaves use them.</summary>
    private readonly int[] order;

    private readonly List<Node> nodes = [];

    public BoundsTree(Bounds[] items)
    {
        this.items = items;
        order = [.. Enumerable.Range(0, items.Length)];

        if (items.Length > 0)
        {
            AddNode(0, items.Length);
        }
    }

    /// <summary>Adds the numbers of all items that overlap the area. Their order is always the same.</summary>
    public void FindOverlapping(in Bounds area, List<int> found)
    {
        if (nodes.Count == 0)
        {
            return;
        }

        Span<int> waiting = stackalloc int[MostLevels];
        int waitingCount = 1;
        waiting[0] = 0;

        while (waitingCount > 0)
        {
            waitingCount--;
            int index = waiting[waitingCount];
            Node node = nodes[index];

            if (!node.Bounds.Overlaps(area))
            {
                continue;
            }

            if (node.IsLeaf)
            {
                AddOverlappingItems(node, area, found);
                continue;
            }

            waiting[waitingCount] = node.SecondChild;
            waiting[waitingCount + 1] = index + 1;
            waitingCount += 2;
        }
    }

    private void AddOverlappingItems(in Node leaf, in Bounds area, List<int> found)
    {
        for (int position = leaf.Start; position < leaf.Start + leaf.Count; position++)
        {
            if (items[order[position]].Overlaps(area))
            {
                found.Add(order[position]);
            }
        }
    }

    /// <summary>Adds a node with everything below it. Its first child comes right after it.</summary>
    /// <returns>The number of the node.</returns>
    private int AddNode(int start, int count)
    {
        Bounds bounds = items[order[start]];

        for (int position = start + 1; position < start + count; position++)
        {
            bounds = bounds.Include(items[order[position]]);
        }

        int index = nodes.Count;
        nodes.Add(new Node(bounds, start, count, SecondChild: 0));

        if (count <= MostItemsInLeaf)
        {
            return index;
        }

        SortAlongLongestSide(bounds, start, count);
        int half = count / 2;
        AddNode(start, half);
        nodes[index] = new Node(bounds, start, Count: 0, SecondChild: AddNode(start + half, count - half));
        return index;
    }

    private void SortAlongLongestSide(in Bounds bounds, int start, int count)
    {
        PreciseVector size = bounds.Size;
        Func<PreciseVector, double> getPlace = size.X >= size.Y && size.X >= size.Z ? center => center.X
            : size.Y >= size.Z ? center => center.Y
            : center => center.Z;

        // Items at the same place are sorted by their number, so the tree never depends on how the sorting works.
        Array.Sort(order, start, count, Comparer<int>.Create((left, right) =>
        {
            int difference = getPlace(items[left].Center).CompareTo(getPlace(items[right].Center));
            return difference != 0 ? difference : left.CompareTo(right);
        }));
    }

    /// <param name="Bounds">The box around everything below this node.</param>
    /// <param name="Start">Where the items of a leaf start in the order.</param>
    /// <param name="Count">How many items a leaf has. 0 for a branch.</param>
    /// <param name="SecondChild">The number of a branch's second child. The first one comes right after the branch.</param>
    private readonly record struct Node(Bounds Bounds, int Start, int Count, int SecondChild)
    {
        public bool IsLeaf => Count > 0;
    }
}
