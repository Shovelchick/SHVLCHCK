namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>
/// Puts the balls that can push each other in one small move into groups, also over other balls between them. Each group is
/// worked out for itself, so a ball that rolls alone does not depend on what others do far away.
/// </summary>
internal sealed class BallGroups
{
    private readonly List<BallGroup> groups = [];
    private readonly List<BallPair> pairs = [];
    private int pairCount;

    /// <summary>Gets how many groups there are.</summary>
    public int Count { get; private set; }

    public BallGroup this[int index] => groups[index];

    /// <summary>Forms the groups anew. Their order, and the order within them, follows only from the order of the balls.</summary>
    public void Form(List<BallMove> balls)
    {
        FindPairs(balls);
        Count = 0;

        for (int index = 0; index < balls.Count; index++)
        {
            BallMove ball = balls[index];

            // The first ball of a group gives it its number, which then changes from a ball's number to a group's.
            ball.Group = ball.Group == index ? AddGroup() : balls[ball.Group].Group;
            groups[ball.Group].Balls.Add(ball);
        }

        for (int index = 0; index < pairCount; index++)
        {
            groups[pairs[index].First.Group].Pairs.Add(pairs[index]);
        }
    }

    private void FindPairs(List<BallMove> balls)
    {
        pairCount = 0;

        for (int index = 0; index < balls.Count; index++)
        {
            balls[index].Group = index;
        }

        for (int first = 0; first < balls.Count; first++)
        {
            for (int second = first + 1; second < balls.Count; second++)
            {
                if (CanMeet(balls[first], balls[second]))
                {
                    AddPair(balls[first], balls[second]);
                    Connect(balls, balls[first].Group, balls[second].Group);
                }
            }
        }
    }

    private static bool CanMeet(BallMove first, BallMove second)
    {
        double farthest = first.Ball.Radius + second.Ball.Radius + first.Reach + second.Reach;
        return (first.Ball.ExactPosition - second.Ball.ExactPosition).LengthSquared <= farthest * farthest;
    }

    private void AddPair(BallMove first, BallMove second)
    {
        if (pairCount == pairs.Count)
        {
            pairs.Add(new BallPair());
        }

        pairs[pairCount].Begin(first, second);
        pairCount++;
    }

    /// <summary>Until all pairs are found, each ball has the number of the first ball in its group.</summary>
    private static void Connect(List<BallMove> balls, int oneGroup, int otherGroup)
    {
        int kept = Math.Min(oneGroup, otherGroup);
        int dissolved = Math.Max(oneGroup, otherGroup);

        for (int index = dissolved; index < balls.Count && kept != dissolved; index++)
        {
            balls[index].Group = balls[index].Group == dissolved ? kept : balls[index].Group;
        }
    }

    private int AddGroup()
    {
        if (Count == groups.Count)
        {
            groups.Add(new BallGroup());
        }

        groups[Count].Balls.Clear();
        groups[Count].Pairs.Clear();
        Count++;
        return Count - 1;
    }
}

/// <summary>Balls that can push each other in one small move.</summary>
internal sealed class BallGroup
{
    public List<BallMove> Balls { get; } = [];

    public List<BallPair> Pairs { get; } = [];
}
