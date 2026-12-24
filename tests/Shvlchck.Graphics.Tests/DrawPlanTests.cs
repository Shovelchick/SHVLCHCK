using System.Numerics;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class DrawPlanTests
{
    private readonly Frame frame = FakeGraphics.CreateFrame();
    private readonly DrawPlan plan = new();
    private readonly SpriteSheet sheet = FakeGraphics.CreateSheet();
    private readonly SpriteSheet otherSheet = FakeGraphics.CreateSheet();

    [Fact]
    public void AnEmptyFrameNeedsNoCommands()
    {
        Build();

        Assert.Empty(plan.Batches.ToArray());
        Assert.Empty(plan.SpriteOrder.ToArray());
    }

    [Fact]
    public void SpritesWithTheSameTextureAreDrawnTogether()
    {
        for (int count = 0; count < 100; count++)
        {
            DrawSprite(sheet, z: count % 7);
        }

        Build();

        Assert.Equal([new DrawBatch(DrawKind.Sprite, First: 0, Count: 100, ClearsDepth: false)], plan.Batches.ToArray());
    }

    [Fact]
    public void SpritesAreDrawnFromBackToFront()
    {
        DrawSprite(sheet, z: 2f);
        DrawSprite(sheet, z: -3f);
        DrawSprite(sheet, z: 0f);

        Build();

        Assert.Equal([1, 2, 0], plan.SpriteOrder.ToArray());
    }

    [Fact]
    public void SpritesAtTheSameDepthKeepTheirOrder()
    {
        DrawSprite(sheet);
        DrawSprite(otherSheet);
        DrawSprite(sheet);

        Build();

        Assert.Equal([0, 1, 2], plan.SpriteOrder.ToArray());
        Assert.Equal(3, plan.Batches.Length);
    }

    [Fact]
    public void AHigherLayerIsDrawnLaterWhateverItsDepth()
    {
        DrawSprite(sheet, z: -9f, layer: 1);
        DrawSprite(sheet, z: 9f, layer: 0);
        DrawSprite(sheet, z: 0f, layer: -1);

        Build();

        Assert.Equal([2, 1, 0], plan.SpriteOrder.ToArray());
    }

    [Fact]
    public void SolidMeshesComeFirstSoThatTheyCanHideSprites()
    {
        DrawSprite(sheet, z: -5f);
        frame.Draw(FakeGraphics.CreateMesh(z: 5f));

        Build();

        Assert.Equal([DrawKind.SolidMesh, DrawKind.Sprite], GetKinds());
    }

    [Fact]
    public void SeeThroughMeshesAreSortedAmongTheSprites()
    {
        DrawSprite(sheet, z: 2f);
        DrawSprite(sheet, z: -2f);
        frame.Draw(FakeGraphics.CreateMesh(isSeeThrough: true));

        Build();

        Assert.Equal([DrawKind.Sprite, DrawKind.SeeThroughMesh, DrawKind.Sprite], GetKinds());
        Assert.Equal([1, 0], plan.SpriteOrder.ToArray());
    }

    [Fact]
    public void ALayerAboveASolidMeshForgetsItsDepth()
    {
        frame.Draw(FakeGraphics.CreateMesh(layer: 0));
        DrawSprite(sheet, layer: 0);
        DrawSprite(sheet, layer: 1);
        DrawSprite(sheet, layer: 2);

        Build();

        // The last two layers have no solid meshes, so one clearing is enough for both.
        Assert.Equal(
            [
                new DrawBatch(DrawKind.SolidMesh, First: 0, Count: 1, ClearsDepth: false),
                new DrawBatch(DrawKind.Sprite, First: 0, Count: 1, ClearsDepth: false),
                new DrawBatch(DrawKind.Sprite, First: 1, Count: 2, ClearsDepth: true),
            ],
            plan.Batches.ToArray());
    }

    [Fact]
    public void SolidMeshesInTwoLayersNeedSeparateDepths()
    {
        frame.Draw(FakeGraphics.CreateMesh(layer: 1));
        frame.Draw(FakeGraphics.CreateMesh(layer: 0));

        Build();

        Assert.Equal(
            [
                new DrawBatch(DrawKind.SolidMesh, First: 1, Count: 1, ClearsDepth: false),
                new DrawBatch(DrawKind.SolidMesh, First: 0, Count: 1, ClearsDepth: true),
            ],
            plan.Batches.ToArray());
    }

    [Fact]
    public void LayersWithoutMeshesNeverClearTheDepth()
    {
        DrawSprite(sheet, layer: 0);
        DrawSprite(sheet, layer: 5);

        Build();

        Assert.Equal([new DrawBatch(DrawKind.Sprite, First: 0, Count: 2, ClearsDepth: false)], plan.Batches.ToArray());
    }

    [Fact]
    public void AMeshIsSeeThroughBecauseOfItsTintTextureOrVertices()
    {
        MeshInstance solid = FakeGraphics.CreateMesh();
        frame.Draw(solid);
        frame.Draw(FakeGraphics.CreateMesh(isSeeThrough: true));
        frame.Draw(solid with { Texture = FakeGraphics.CreateTexture(isSeeThrough: true) });
        unsafe
        {
            frame.Draw(solid with { Mesh = new Mesh(null!, null, null, indexCount: 3, isSeeThrough: true) });
        }

        Assert.Equal(
            [DrawKind.SolidMesh, DrawKind.SeeThroughMesh, DrawKind.SeeThroughMesh, DrawKind.SeeThroughMesh],
            frame.DrawList.Items.ToArray().Select(item => item.Kind));
    }

    private void DrawSprite(SpriteSheet spriteSheet, float z = 0f, int layer = 0)
    {
        frame.Draw(new Sprite(spriteSheet) { Position = new Vector3(0f, 0f, z), Layer = layer });
    }

    private void Build()
    {
        plan.Build(frame.DrawList, frame.CameraPose);
    }

    private DrawKind[] GetKinds()
    {
        return [.. plan.Batches.ToArray().Select(batch => batch.Kind)];
    }
}
