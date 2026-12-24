namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>What is the same for all balls in one small move.</summary>
/// <param name="Gravity">How strongly everything falls, and in which direction.</param>
/// <param name="Seconds">How long the move is.</param>
/// <param name="MovesPerStep">How many of these moves a step has.</param>
/// <param name="SlowestBounce">The slowest hit that makes a ball bounce.</param>
/// <param name="BallFriction">How well two balls grip each other.</param>
/// <param name="BallBounciness">How much of their speed two balls keep when they bounce off each other.</param>
internal readonly record struct MoveRules(
    PreciseVector Gravity, double Seconds, int MovesPerStep, double SlowestBounce, double BallFriction, double BallBounciness);
