namespace Shvlchck.Games.Spadework.Platforming;

/// <summary>How something moves in one step in the air. It first rises and then falls, and most steps have only one of them.</summary>
/// <param name="Rise">How far it rises, in tiles.</param>
/// <param name="Fall">How far it then falls, in tiles.</param>
/// <param name="SpeedUp">The speed after the step, in tiles per second. It is below 0 when falling.</param>
internal readonly record struct JumpStep(float Rise, float Fall, float SpeedUp);
