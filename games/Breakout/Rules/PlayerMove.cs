namespace Shvlchck.Games.Breakout.Rules;

/// <summary>What the player wants in one step. Tests can play the game with only this.</summary>
/// <param name="Direction">Where to move the paddle, from -1 for left to 1 for right.</param>
/// <param name="TargetX">Where the mouse just moved to, or null when it did not move.</param>
/// <param name="IsLaunchPressed">Whether to start the ball, or to go on after winning or losing.</param>
internal readonly record struct PlayerMove(float Direction = 0f, float? TargetX = null, bool IsLaunchPressed = false);
