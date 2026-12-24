namespace Shvlchck.Graphics.Rendering;

/// <summary>What belongs together: the things to draw, their order, and the sprites on the graphics card.</summary>
internal readonly record struct Scene(DrawList List, DrawPlan Plan, SpriteBuffer Sprites);
