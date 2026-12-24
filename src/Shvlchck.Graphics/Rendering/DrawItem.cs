namespace Shvlchck.Graphics.Rendering;

/// <summary>What a <see cref="DrawItem"/> or a <see cref="DrawBatch"/> draws.</summary>
internal enum DrawKind : byte
{
    Sprite,

    /// <summary>A mesh without see-through parts, which hides what is behind it.</summary>
    SolidMesh,

    /// <summary>A mesh with see-through parts, which is mixed with what is behind it.</summary>
    SeeThroughMesh,
}

/// <summary>One thing that the game asked to draw.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Index">Its place among the sprites or the meshes of the frame.</param>
/// <param name="Layer">Its draw layer.</param>
internal readonly record struct DrawItem(DrawKind Kind, int Index, int Layer);
