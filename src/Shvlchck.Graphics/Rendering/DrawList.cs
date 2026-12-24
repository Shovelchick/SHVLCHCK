using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Everything that the game asked to draw on one frame, in the order in which it asked.</summary>
/// <remarks>The lists keep their memory between frames, so drawing makes no garbage once they are large enough.</remarks>
internal sealed class DrawList
{
    private readonly List<DrawItem> items = [];
    private readonly List<SpriteInstance> sprites = [];
    private readonly List<Texture> spriteTextures = [];
    private readonly List<MeshInstance> meshes = [];

    public ReadOnlySpan<DrawItem> Items => CollectionsMarshal.AsSpan(items);

    public ReadOnlySpan<SpriteInstance> Sprites => CollectionsMarshal.AsSpan(sprites);

    /// <summary>The texture of each sprite in <see cref="Sprites"/>.</summary>
    public ReadOnlySpan<Texture> SpriteTextures => CollectionsMarshal.AsSpan(spriteTextures);

    public ReadOnlySpan<MeshInstance> Meshes => CollectionsMarshal.AsSpan(meshes);

    /// <summary>True when at least one sprite is upright. Without any, nobody has to look for them.</summary>
    public bool HasUprightSprites { get; private set; }

    public void Add(in SpriteInstance sprite, Texture texture, int layer)
    {
        HasUprightSprites |= sprite.Facing == SpriteFacing.Upright;
        items.Add(new DrawItem(DrawKind.Sprite, sprites.Count, layer));
        sprites.Add(sprite);
        spriteTextures.Add(texture);
    }

    public void Add(in MeshInstance mesh)
    {
        bool isSeeThrough = mesh.Mesh.IsSeeThrough || mesh.Texture.IsSeeThrough || mesh.Tint.Alpha < 1f;
        items.Add(new DrawItem(isSeeThrough ? DrawKind.SeeThroughMesh : DrawKind.SolidMesh, meshes.Count, mesh.Layer));
        meshes.Add(mesh);
    }

    public void Clear()
    {
        items.Clear();
        sprites.Clear();
        spriteTextures.Clear();
        meshes.Clear();
        HasUprightSprites = false;
    }
}
