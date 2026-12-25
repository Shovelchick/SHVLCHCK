using System.Numerics;
using System.Text.RegularExpressions;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Physics.Tests;

public sealed partial class PhysicsWorldTests
{
    private static readonly SurfaceMaterial Material = Ground.CreateMaterial(0.7f, 0.03f, 0.6f);

    [Fact]
    public void TheSameRunAlwaysEndsExactlyTheSameWay()
    {
        Assert.Equal(Run(), Run());

        static (Vector3, Vector3, Vector3, Quaternion) Run()
        {
            Lab lab = CreateBumpyLab();
            lab.Run(600, () => lab.Ball.Push = new Vector3(-lab.Ball.Position.X, 0f, -lab.Ball.Position.Z) * 5f);
            return (lab.Ball.Position, lab.Ball.Velocity, lab.Ball.Spin, lab.Ball.Rotation);
        }
    }

    /// <summary>Garbage would make the game stop for a moment again and again.</summary>
    [Fact]
    public void AStepMakesNoGarbage()
    {
        Lab lab = CreateBumpyLab();
        lab.Run(600);
        long before = GC.GetAllocatedBytesForCurrentThread();

        for (int step = 0; step < 600; step++)
        {
            lab.World.Step(Lab.StepSeconds);
        }

        Assert.Equal(before, GC.GetAllocatedBytesForCurrentThread());
    }

    [Fact]
    public void ARunWithAllPiecesAlwaysEndsExactlyTheSameWay()
    {
        Assert.Equal(Run(), Run());

        static List<Vector3> Run()
        {
            Playground playground = new();
            List<Vector3> places = [];

            for (int step = 0; step < 900; step++)
            {
                playground.Step();
                places.AddRange(playground.World.Balls.Select(ball => ball.Position));
                places.Add(playground.Platform.Position);
                places.AddRange(playground.World.AreaEvents.Select(areaEvent => areaEvent.Ball.Velocity));
            }

            return places;
        }
    }

    [Fact]
    public void AStepWithAllPiecesMakesNoGarbage()
    {
        // The first run makes every list as long as it ever has to be, and the second one is exactly the same.
        Playground playground = new();
        Run(playground);
        playground.Restart();
        long before = GC.GetAllocatedBytesForCurrentThread();

        Run(playground);

        Assert.Equal(before, GC.GetAllocatedBytesForCurrentThread());

        static void Run(Playground playground)
        {
            for (int step = 0; step < 900; step++)
            {
                playground.Step();
            }
        }
    }

    [Fact]
    public void SeveralBallsAndSurfacesWorkInOneWorld()
    {
        PhysicsWorld world = new() { Gravity = new Vector3(0f, -Lab.Gravity, 0f) };
        world.Add(Ground.CreateFlat(2f, 2, Material));
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(5f, 0f, 0f), new Vector3(2f), 1, Material);
        world.Add(builder.Build());
        Ball left = new(0.5f, 40f);
        Ball right = new(0.25f, 40f);
        left.PlaceAt(new Vector3(0f, 1f, 0f));
        right.PlaceAt(new Vector3(5f, 2f, 0f));
        world.Add(left);
        world.Add(right);

        for (int step = 0; step < 300; step++)
        {
            world.Step(Lab.StepSeconds);
        }

        Assert.Equal([left, right], world.Balls);
        Assert.Equal(0.5f, left.Position.Y, 0.0001f);
        Assert.Equal(1.25f, right.Position.Y, 0.0001f);
    }

    [Fact]
    public void ABallRemembersWhereItWasBeforeTheStep()
    {
        Lab lab = new(Ground.CreateFlat(20f, 4, Material), new Vector3(0f, Lab.Radius, 0f));
        lab.Roll(new Vector3(3f, 0f, 1f), Vector3.UnitY);
        lab.Run(10);
        (Vector3 position, Quaternion rotation) = (lab.Ball.Position, lab.Ball.Rotation);

        lab.Run(1);

        Assert.Equal(position, lab.Ball.PreviousPosition);
        Assert.Equal(rotation, lab.Ball.PreviousRotation);
        Assert.NotEqual(position, lab.Ball.Position);
        Assert.NotEqual(rotation, lab.Ball.Rotation);
    }

    [Fact]
    public void APlacedBallLiesStillAndDoesNotSlideThereOnTheScreen()
    {
        Lab lab = new(Ground.CreateFlat(20f, 4, Material), new Vector3(0f, Lab.Radius, 0f));
        lab.Roll(new Vector3(3f, 0f, 1f), Vector3.UnitY);
        lab.Run(10);

        lab.Ball.PlaceAt(new Vector3(7f, 3f, -2f));

        Assert.Equal(new Vector3(7f, 3f, -2f), lab.Ball.Position);
        Assert.Equal(lab.Ball.Position, lab.Ball.PreviousPosition);
        Assert.Equal(Quaternion.Identity, lab.Ball.Rotation);
        Assert.Equal(lab.Ball.Rotation, lab.Ball.PreviousRotation);
        Assert.Equal(Vector3.Zero, lab.Ball.Velocity);
        Assert.Equal(Vector3.Zero, lab.Ball.Spin);
        Assert.Empty(lab.Ball.Contacts);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void NumbersThatMakeNoSenseAreMistakes(float number)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Ball(number, 1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Ball(1f, number));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PhysicsWorld { Gravity = Vector3.Zero }.Step(number));
    }

    [Fact]
    public void ALostNumberIsFoundWhereItEnters()
    {
        Ball ball = new(1f, 1f);
        Vector3 lost = new(0f, float.NaN, 0f);

        Assert.Throws<ArgumentException>(() => ball.Velocity = lost);
        Assert.Throws<ArgumentException>(() => ball.Spin = lost);
        Assert.Throws<ArgumentException>(() => ball.Push = lost);
        Assert.Throws<ArgumentException>(() => ball.PlaceAt(lost));
        Assert.Throws<ArgumentException>(() => new PhysicsWorld { Gravity = lost });
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void RulesOfTheWorldThatMakeNoSenseAreMistakes(float number)
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero };

        Assert.Throws<ArgumentOutOfRangeException>(() => world.SlowestBounce = number);
        Assert.Throws<ArgumentOutOfRangeException>(() => world.BallFriction = number);
        Assert.Throws<ArgumentOutOfRangeException>(() => world.BallBounciness = number);
        Assert.Equal((1f, 0f, 0f), (world.SlowestBounce, world.BallFriction, world.BallBounciness));
    }

    /// <summary>With more than 1, balls would get faster with each bounce.</summary>
    [Fact]
    public void BallsCannotBounceBackFasterThanTheyCame()
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero, BallBounciness = 1f };

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => world.BallBounciness = 1.01f);

        Assert.Contains("BallBounciness must be a number from 0 to 1", exception.Message);
    }

    [Fact]
    public void AddingTheSameThingTwiceIsAMistake()
    {
        Surface ground = Ground.CreateFlat(2f, 1, Material);
        MovingSurface platform = new(ground, Vector3.Zero);
        Ball ball = new(1f, 1f);
        Area area = new(Vector3.Zero, Vector3.One);
        PhysicsWorld world = new() { Gravity = Vector3.Zero };
        world.Add(ground);
        world.Add(platform);
        world.Add(ball);
        world.Add(area);

        Assert.Throws<ArgumentException>(() => world.Add(ground));
        Assert.Throws<ArgumentException>(() => world.Add(platform));
        Assert.Throws<ArgumentException>(() => world.Add(area));
        ArgumentException exception = Assert.Throws<ArgumentException>(() => world.Add(ball));
        Assert.Contains("This Ball is already in the world", exception.Message);
        Assert.Equal([ball], world.Balls);
    }

    [Fact]
    public void AddingNothingIsAMistake()
    {
        PhysicsWorld world = new() { Gravity = Vector3.Zero };

        Assert.Throws<ArgumentNullException>(() => world.Add((Surface)null!));
        Assert.Throws<ArgumentNullException>(() => world.Add((MovingSurface)null!));
        Assert.Throws<ArgumentNullException>(() => world.Add((Ball)null!));
        Assert.Throws<ArgumentNullException>(() => world.Add((Area)null!));
    }

    /// <summary>
    /// The physics has to give the same result on every computer. Sine and its relatives come from the operating system, and may
    /// differ in the last digit. Other libraries might use them, so it needs almost none.
    /// </summary>
    [Fact]
    public void ThePhysicsUsesNothingThatDiffersBetweenComputers()
    {
        string folder = Path.Combine(SavedSchema.FindRepository(), "src", "Shvlchck.Physics");
        string[] files = Directory.GetFiles(folder, "*.cs");
        string[] allowed = ["Shvlchck.Core", "System.Numerics"];

        Assert.NotEmpty(files);

        foreach (string file in files)
        {
            string code = File.ReadAllText(file);
            Assert.All(UsingLine().Matches(code), match => Assert.Contains(match.Groups["Name"].Value, allowed));
            Assert.Contains("namespace Shvlchck.Physics;", code);
            Assert.DoesNotMatch(UnsafeMath(), code);
        }
    }

    /// <summary>A bowl with a platform that goes to and fro, a bumper, an area and four balls that are pushed to the middle.</summary>
    private sealed class Playground
    {
        private static readonly Vector3[] Starts = [new(-3f, 3f, 0f), new(3f, 3f, 1f), new(0f, 4f, 3f), new(1f, 6f, -3f)];

        private int stepCount;

        public Playground()
        {
            float[] lines = Ground.CreateLines(-12f, 12f, 12);
            World.Add(Ground.CreateGrid(
                lines, lines, (column, row) => ((lines[column] * lines[column]) + (lines[row] * lines[row])) * 0.05f, Material));
            SurfaceBuilder bumper = new();
            Ground.AddBox(bumper, new Vector3(3f, 0.5f, -3f), new Vector3(1f, 3f, 1f), 1, Material);
            World.Add(bumper.Build(kickSpeed: 8f));
            World.Add(Platform);
            World.Add(new Area(new Vector3(-2f, -1f, -2f), new Vector3(2f, 5f, 2f)));

            foreach (float radius in new[] { 0.5f, 0.4f, 0.7f, 0.3f })
            {
                World.Add(new Ball(radius, Lab.HighestSpeed));
            }

            Restart();
        }

        public PhysicsWorld World { get; } = new()
        {
            Gravity = new Vector3(0f, -Lab.Gravity, 0f), BallBounciness = 0.7f, BallFriction = 0.2f,
        };

        public MovingSurface Platform { get; } = new(Ground.CreateBox(new Vector3(2f, 0.5f, 2f), 1, Material), Vector3.Zero);

        public void Restart()
        {
            stepCount = 0;
            Platform.PlaceAt(new Vector3(-4f, 1.5f, 0f));

            for (int index = 0; index < Starts.Length; index++)
            {
                World.Balls[index].PlaceAt(Starts[index]);
            }
        }

        public void Step()
        {
            stepCount++;
            float share = Math.Abs(1f - (stepCount % 240 / 120f));
            Platform.NextPosition = new Vector3((share * 8f) - 4f, 1.5f, 0f);

            for (int index = 0; index < Starts.Length; index++)
            {
                World.Balls[index].Push = new Vector3(-World.Balls[index].Position.X, 0f, -World.Balls[index].Position.Z) * 3f;
            }

            World.Step(Lab.StepSeconds);
        }
    }

    [GeneratedRegex(@"^\s*(?:global\s+)?using\s+(?:static\s+)?(?<Name>[\w.]+)\s*;", RegexOptions.Multiline)]
    private static partial Regex UsingLine();

    [GeneratedRegex(@"\bMathF?\.(?:A?(?:Sin|Cos|Tan)\w*|Atan2|Exp|Log\w*|Pow|Cbrt|FusedMultiplyAdd|\w*Estimate)\b|Vector3\.(?:Transform|Reflect|Lerp)|float\.Lerp|\bParallel\b|\bHashSet\b")]
    private static partial Regex UnsafeMath();

    private static Lab CreateBumpyLab()
    {
        float[] lines = Ground.CreateLines(-8f, 8f, 16);
        Surface ground = Ground.CreateGrid(lines, lines, (column, row) => ((column * 7) + (row * 5)) % 4 * 0.3f, Material);
        Lab lab = new(ground, new Vector3(1f, 3f, -2f));
        lab.Ball.Velocity = new Vector3(6f, 0f, 4f);
        return lab;
    }
}
