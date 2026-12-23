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

    public static Mover CreateRandom(RandomNumbers random)
    {
        Vector3 position = new(random.NextFloat(-Edge.X, Edge.X), random.NextFloat(-Edge.Y, Edge.Y), random.NextFloat(-5f, 5f));

        return new Mover
        {
            step = new Vector2(random.NextFloat(-FastestStep, FastestStep), random.NextFloat(-FastestStep, FastestStep)),
            PreviousPosition = position,
            Position = position,
            Tint = new Color(random.NextFloat(), random.NextFloat(), random.NextFloat(), 0.8f),
        };
    }

    public void Move()
    {
        PreviousPosition = Position;
        step.X = Math.Abs(Position.X) > Edge.X ? -Math.Sign(Position.X) * Math.Abs(step.X) : step.X;
        step.Y = Math.Abs(Position.Y) > Edge.Y ? -Math.Sign(Position.Y) * Math.Abs(step.Y) : step.Y;
        Position += new Vector3(step, 0f);
    }
}
