using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>An area reports each entry and each exit exactly once.</summary>
public sealed class AreaTests
{
    private readonly PhysicsWorld world = new();
    private readonly List<(int Step, Ball Ball, bool IsEntry)> reports = [];
    private int stepCount;

    /// <summary>The thinnest one is far thinner than the way of the ball in a single small move.</summary>
    [Theory]
    [InlineData(1f, 5f)]
    [InlineData(1f, 40f)]
    [InlineData(1f, 400f)]
    [InlineData(0.0001f, 5f)]
    [InlineData(0.0001f, 40f)]
    [InlineData(0.0001f, 400f)]
    public void ABallThatFliesThroughIsReportedOnceOnEachSide(float thickness, float speed)
    {
        Area area = AddArea(new Vector3(0f, -2f, -2f), new Vector3(thickness, 2f, 2f));
        Ball ball = AddBall(new Vector3(-3.0137f, 0f, 0f), new Vector3(speed, 0f, 0f));

        Run(120);

        Assert.Equal([(ball, true), (ball, false)], reports.Select(report => (report.Ball, report.IsEntry)));
        Assert.Empty(area.BallsInside);
    }

    /// <summary>From all sides, and also past the corners, compared with a separate calculation of the whole way.</summary>
    [Fact]
    public void FastBallsInAnyDirectionAreReportedWhenTheyGoThrough()
    {
        Random random = new(9);
        int hits = 0;

        for (int shot = 0; shot < 2000; shot++)
        {
            AreaTests test = new();
            test.AddArea(new Vector3(-0.5f), new Vector3(0.5f));
            Vector3 start = Vector3.Normalize(new Vector3(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f, random.NextSingle() - 0.5f)) * 3f;
            Vector3 aim = new((random.NextSingle() - 0.5f) * 2f, (random.NextSingle() - 0.5f) * 2f, (random.NextSingle() - 0.5f) * 2f);
            Vector3 direction = Vector3.Normalize(aim - start);
            test.AddBall(start, direction * 400f);
            int samples = Enumerable.Range(0, 6000).Count(index => IsInCube(start + (direction * (index * 0.001f))));

            // A way through the very corner is too short to be sure about.
            if (samples is 0 or > 3)
            {
                test.Run(3);
                bool[] expected = samples == 0 ? [] : [true, false];
                Assert.Equal(expected, test.reports.Select(report => report.IsEntry));
                hits += samples == 0 ? 0 : 1;
            }
        }

        Assert.InRange(hits, 300, 1900);

        static bool IsInCube(Vector3 place)
        {
            return Math.Max(Math.Abs(place.X), Math.Max(Math.Abs(place.Y), Math.Abs(place.Z))) <= 0.5f;
        }
    }

    [Fact]
    public void ABallThatStaysInsideIsReportedOnlyWhenItComesAndGoes()
    {
        Area area = AddArea(new Vector3(-1f), new Vector3(1f));
        Ball ball = AddBall(new Vector3(-1.5f, 0f, 0f), new Vector3(1f, 0f, 0f));

        Run(60);
        Assert.Equal([ball], area.BallsInside);
        ball.Velocity = Vector3.Zero;
        Run(60);
        ball.Velocity = new Vector3(0f, -4f, 0f);
        Run(60);

        Assert.Equal([true, false], reports.Select(report => report.IsEntry));
        Assert.Equal((30, 135), (reports[0].Step, reports[1].Step));
        Assert.Empty(area.BallsInside);
    }

    /// <summary>A ball that is put somewhere else does not fly there, so it passes nothing on its way.</summary>
    [Fact]
    public void ABallThatIsPutSomewhereElsePassesNothing()
    {
        AddArea(new Vector3(-1f), new Vector3(1f));
        Ball ball = AddBall(new Vector3(-5f, 0f, 0f), Vector3.Zero);
        Run(1);

        ball.Place(new Vector3(5f, 0f, 0f));
        Run(1);
        Assert.Empty(reports);

        ball.Place(Vector3.Zero);
        Run(2);
        Assert.Equal([(3, ball, true)], reports);

        ball.Place(new Vector3(5f, 0f, 0f));
        Run(2);
        Assert.Equal([(3, ball, true), (5, ball, false)], reports);
    }

    [Fact]
    public void EveryBallAndEveryAreaIsReportedForItself()
    {
        Area left = AddArea(new Vector3(-2f, -1f, -1f), new Vector3(0f, 1f, 1f));
        Area right = AddArea(new Vector3(-1f, -1f, -1f), new Vector3(1f, 1f, 1f));
        Ball first = AddBall(new Vector3(-0.6f, 0f, 0f), Vector3.Zero);
        Ball second = AddBall(new Vector3(0.6f, 0f, 0f), Vector3.Zero);

        world.Step(Lab.StepSeconds);

        Assert.Equal([new AreaEvent(left, first, true), new AreaEvent(right, first, true), new AreaEvent(right, second, true)], world.AreaEvents);
        Assert.Equal([first], left.BallsInside);
        Assert.Equal([first, second], right.BallsInside);

        world.Step(Lab.StepSeconds);
        Assert.Empty(world.AreaEvents);
    }

    [Fact]
    public void AnAreaPushesNothing()
    {
        AddArea(new Vector3(-1f), new Vector3(1f));
        Ball ball = AddBall(new Vector3(-3f, 0f, 0f), new Vector3(6f, 0f, 0f));

        Run(60);

        Assert.Equal(new Vector3(6f, 0f, 0f), ball.Velocity);
        Assert.Empty(ball.Contacts);
    }

    private Area AddArea(Vector3 corner, Vector3 oppositeCorner)
    {
        Area area = new(corner, oppositeCorner);
        world.Add(area);
        return area;
    }

    private Ball AddBall(Vector3 place, Vector3 velocity)
    {
        Ball ball = new(0.5f, 400f);
        ball.Place(place);
        ball.Velocity = velocity;
        world.Add(ball);
        return ball;
    }

    private void Run(int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            world.Step(Lab.StepSeconds);
            stepCount++;
            reports.AddRange(world.AreaEvents.Select(report => (stepCount, report.Ball, report.IsEntry)));
        }
    }
}
