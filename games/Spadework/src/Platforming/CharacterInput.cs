namespace Shvlchck.Games.Spadework.Platforming;

/// <summary>What the player wants the character to do in one step.</summary>
/// <param name="Direction">Where to run, from -1 for full speed to the left to 1 for full speed to the right.</param>
/// <param name="IsJumpPressed">Whether the jump button went down in this step.</param>
/// <param name="IsJumpHeld">Whether the jump button is down.</param>
/// <param name="Down">How far the player points down, from 0 to 1. Far enough, a jump drops through a ledge.</param>
internal readonly record struct CharacterInput(float Direction, bool IsJumpPressed, bool IsJumpHeld, float Down);
