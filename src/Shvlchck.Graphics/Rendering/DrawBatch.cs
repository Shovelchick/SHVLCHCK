namespace Shvlchck.Graphics.Rendering;

/// <summary>One command for the graphics card: many sprites that share a texture, or one mesh.</summary>
/// <param name="Kind">What to draw.</param>
/// <param name="First">The place of the first sprite in the drawing order, or the mesh's place in the draw list.</param>
/// <param name="Count">The number of sprites, or 1 for a mesh.</param>
/// <param name="ClearsDepth">True when this layer has to cover the solid meshes of the layers below it.</param>
internal record struct DrawBatch(DrawKind Kind, int First, int Count, bool ClearsDepth)
{
    /// <summary>True when at least one of the sprites is upright. Only those throw a shadow.</summary>
    public bool HasUprightSprites { get; set; }
}
