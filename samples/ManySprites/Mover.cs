using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Samples.ManySprites;

/// <summary>A dot that moves in a straight line and bounces off the edges of the view.</summary>
internal struct Mover
{
    private const float FastestStep = 0.03f;

    private static readonly Vector2 Edge = new(8.5f, 4.8f);

    private Vector2 step;

    public Vector3 PreviousPosition { get; private set; }

    public Vector3 Position { get; private set; }

    public Color Tint { get; private init; }

    public static Mover CreateRandom(Random random)
    {
        Vector3 position = new(
            RandomBetween(random, -Edge.X, Edge.X), RandomBetween(random, -Edge.Y, Edge.Y), RandomBetween(random, -5f, 5f));

        return new Mover
        {
            step = new Vector2(
                RandomBetween(random, -FastestStep, FastestStep), RandomBetween(random, -FastestStep, FastestStep)),
            PreviousPosition = position,
            Position = position,
            Tint = new Color(random.NextSingle(), random.NextSingle(), random.NextSingle(), 0.8f),
        };
    }

    public void Move()
    {
        PreviousPosition = Position;
        step.X = Math.Abs(Position.X) > Edge.X ? -Math.Sign(Position.X) * Math.Abs(step.X) : step.X;
        step.Y = Math.Abs(Position.Y) > Edge.Y ? -Math.Sign(Position.Y) * Math.Abs(step.Y) : step.Y;
        Position += new Vector3(step, 0f);
    }

    private static float RandomBetween(Random random, float smallest, float largest)
    {
        return float.Lerp(smallest, largest, random.NextSingle());
    }
}
