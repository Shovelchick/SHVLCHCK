using System.Numerics;
using System.Text.RegularExpressions;
using Shvlchck.Games.MarbleRun.Physics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.MarbleRun.Tests.Physics;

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
    public void SeveralBallsAndSurfacesWorkInOneWorld()
    {
        PhysicsWorld world = new() { Gravity = new Vector3(0f, -Lab.Gravity, 0f) };
        world.Add(Ground.CreateFlat(2f, 2, Material));
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(5f, 0f, 0f), new Vector3(2f), 1, Material);
        world.Add(builder.Build());
        Ball left = new(0.5f, 40f);
        Ball right = new(0.25f, 40f);
        left.Place(new Vector3(0f, 1f, 0f));
        right.Place(new Vector3(5f, 2f, 0f));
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

        lab.Ball.Place(new Vector3(7f, 3f, -2f));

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
        Assert.Throws<ArgumentOutOfRangeException>(() => new PhysicsWorld().Step(number));
    }

    [Fact]
    public void ALostNumberIsFoundWhereItEnters()
    {
        Ball ball = new(1f, 1f);
        Vector3 lost = new(0f, float.NaN, 0f);

        Assert.Throws<ArgumentException>(() => ball.Velocity = lost);
        Assert.Throws<ArgumentException>(() => ball.Spin = lost);
        Assert.Throws<ArgumentException>(() => ball.Push = lost);
        Assert.Throws<ArgumentException>(() => ball.Place(lost));
    }

    /// <summary>
    /// The physics is meant to move into the engine later, so it may use nothing of this game. It also has to give the same
    /// result on every computer. Sine and its relatives come from the operating system, and may differ in the last digit.
    /// </summary>
    [Fact]
    public void ThePhysicsUsesNothingOfTheGameAndNothingThatDiffersBetweenComputers()
    {
        string folder = Path.Combine(SavedSchema.FindRepository(), "games", "MarbleRun", "src", "Physics");
        string[] allowed = ["Shvlchck.Core", "System.Numerics"];

        foreach (string file in Directory.EnumerateFiles(folder, "*.cs"))
        {
            string code = File.ReadAllText(file);
            Assert.All(UsingLine().Matches(code), match => Assert.Contains(match.Groups["Name"].Value, allowed));
            Assert.Contains("namespace Shvlchck.Games.MarbleRun.Physics;", code);
            Assert.DoesNotMatch(UnsafeMath(), code);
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
