using System.Runtime.InteropServices;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Decides the order in which to draw a frame, and puts neighbors with the same texture together.</summary>
/// <remarks>
/// Layers go from low to high. In each layer, the solid meshes come first and fill the depth buffer. The sprites and
/// see-through meshes follow from back to front, and the depth buffer hides the parts that are behind a solid mesh.
/// </remarks>
internal sealed class DrawPlan
{
    private readonly RadixSorter sorter = new();
    private readonly List<SortEntry> entries = [];
    private readonly List<int> spriteOrder = [];
    private readonly List<DrawBatch> batches = [];

    /// <summary>The commands for the graphics card, in order.</summary>
    public ReadOnlySpan<DrawBatch> Batches => CollectionsMarshal.AsSpan(batches);

    /// <summary>The places of the sprites in the draw list, in the order in which they are drawn.</summary>
    public ReadOnlySpan<int> SpriteOrder => CollectionsMarshal.AsSpan(spriteOrder);

    /// <summary>How many of the commands clear the depth, which needs a new pass.</summary>
    public int DepthClearCount { get; private set; }

    /// <summary>Replaces the plan with one for this frame.</summary>
    public void Build(DrawList list, in CameraPose camera)
    {
        entries.Clear();
        spriteOrder.Clear();
        batches.Clear();
        DepthClearCount = 0;

        CreateEntries(list, camera);
        sorter.Sort(CollectionsMarshal.AsSpan(entries));
        CreateBatches(list);
    }

    private void CreateEntries(DrawList list, in CameraPose camera)
    {
        ReadOnlySpan<DrawItem> items = list.Items;

        for (int itemIndex = 0; itemIndex < items.Length; itemIndex++)
        {
            DrawItem item = items[itemIndex];

            ulong key = item.Kind switch
            {
                DrawKind.SolidMesh => SortEntry.CreateSolidKey(item.Layer),
                DrawKind.SeeThroughMesh => SortEntry.CreateSeeThroughKey(
                    item.Layer, camera.GetDistance(list.Meshes[item.Index].Position)),
                _ => SortEntry.CreateSeeThroughKey(item.Layer, GetDistance(list.Sprites[item.Index], camera)),
            };

            entries.Add(new SortEntry(key, itemIndex));
        }
    }

    private static float GetDistance(in SpriteInstance sprite, in CameraPose camera)
    {
        return camera.GetSpriteDistance(sprite.Center, sprite.Facing);
    }

    private void CreateBatches(DrawList list)
    {
        ReadOnlySpan<DrawItem> items = list.Items;
        ReadOnlySpan<Texture> spriteTextures = list.SpriteTextures;
        Texture? batchTexture = null;
        int currentLayer = int.MinValue;
        bool isDepthUsed = false;

        foreach (SortEntry entry in CollectionsMarshal.AsSpan(entries))
        {
            DrawItem item = items[entry.ItemIndex];

            // Without this, a solid mesh would also hide parts of the layers above it.
            bool clearsDepth = isDepthUsed && item.Layer != currentLayer;
            DepthClearCount += clearsDepth ? 1 : 0;
            currentLayer = item.Layer;
            isDepthUsed = (isDepthUsed && !clearsDepth) || item.Kind == DrawKind.SolidMesh;

            if (item.Kind != DrawKind.Sprite)
            {
                batches.Add(new DrawBatch(item.Kind, item.Index, Count: 1, clearsDepth));
                batchTexture = null;
                continue;
            }

            Texture texture = spriteTextures[item.Index];

            if (texture == batchTexture && !clearsDepth)
            {
                CollectionsMarshal.AsSpan(batches)[^1].Count++;
            }
            else
            {
                batches.Add(new DrawBatch(DrawKind.Sprite, spriteOrder.Count, Count: 1, clearsDepth));
                batchTexture = texture;
            }

            spriteOrder.Add(item.Index);

            // Looking at every sprite in this order is slow, because they are all over the memory.
            if (list.HasUprightSprites)
            {
                CollectionsMarshal.AsSpan(batches)[^1].HasUprightSprites |=
                    list.Sprites[item.Index].Facing == SpriteFacing.Upright;
            }
        }
    }
}
