using System.Numerics;
using System.Runtime.CompilerServices;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class SpriteTests
{
    private readonly SpriteSheet sheet = new(FakeGraphics.CreateTexture(width: 200, height: 100), pixelsPerUnit: 50f);

    [Fact]
    public void TheSizeComesFromThePixelsAndTheScaleOfTheSheet()
    {
        Assert.Equal(new Vector2(4f, 2f), SpriteInstance.Create(new Sprite(sheet)).Size);
        Assert.Equal(
            new Vector2(1f, 0.5f), SpriteInstance.Create(new Sprite(sheet) { Region = new PixelRegion(0, 0, 50, 25) }).Size);
    }

    [Fact]
    public void AGivenSizeWins()
    {
        Assert.Equal(new Vector2(-3f, 7f), SpriteInstance.Create(new Sprite(sheet) { Size = new Vector2(-3f, 7f) }).Size);
    }

    [Fact]
    public void TheRegionBecomesPartsOfTheTexture()
    {
        SpriteInstance instance = SpriteInstance.Create(new Sprite(sheet) { Region = new PixelRegion(50, 25, 100, 50) });

        Assert.Equal(new Vector4(0.25f, 0.25f, 0.75f, 0.75f), instance.TextureArea);
        Assert.Equal(new Vector4(0f, 0f, 1f, 1f), SpriteInstance.Create(new Sprite(sheet)).TextureArea);
    }

    [Fact]
    public void ANewSpriteIsWhiteAndInTheMiddleOfTheWorld()
    {
        SpriteInstance instance = SpriteInstance.Create(new Sprite(sheet));

        Assert.Equal(new PackedColor(255, 255, 255, 255), instance.Tint);
        Assert.Equal(Vector3.Zero, instance.Center);
        Assert.Equal(0f, instance.Rotation);
    }

    [Theory]
    [InlineData(-1, 0, 10, 10)]
    [InlineData(0, -1, 10, 10)]
    [InlineData(0, 0, 0, 10)]
    [InlineData(0, 0, 10, 0)]
    [InlineData(191, 0, 10, 10)]
    [InlineData(0, 91, 10, 10)]
    [InlineData(int.MaxValue, 0, int.MaxValue, 1)]
    public void ARegionThatIsNotOnTheSheetIsRejected(int x, int y, int width, int height)
    {
        ArgumentException error = Assert.Throws<ArgumentException>(
            () => SpriteInstance.Create(new Sprite(sheet) { Region = new PixelRegion(x, y, width, height) }));

        Assert.Contains("200 by 100", error.Message);
    }

    [Fact]
    public void ARegionMayTouchTheEdges()
    {
        SpriteInstance instance = SpriteInstance.Create(new Sprite(sheet) { Region = new PixelRegion(190, 90, 10, 10) });

        Assert.Equal(new Vector4(0.95f, 0.9f, 1f, 1f), instance.TextureArea);
    }

    [Fact]
    public void ImpossibleNumbersAreRejected()
    {
        Assert.Throws<ArgumentException>(
            () => SpriteInstance.Create(new Sprite(sheet) { Position = new Vector3(0f, 0f, float.NaN) }));
        Assert.Throws<ArgumentException>(
            () => SpriteInstance.Create(new Sprite(sheet) { Size = new Vector2(float.PositiveInfinity, 1f) }));
        Assert.Throws<ArgumentException>(() => SpriteInstance.Create(new Sprite(sheet) { Rotation = float.NaN }));
    }

    [Fact]
    public void ASpriteWithoutASheetIsRejected()
    {
        Assert.Throws<ArgumentException>(() => SpriteInstance.Create(default));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    public void ASheetNeedsAScaleAboveZero(float pixelsPerUnit)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SpriteSheet(FakeGraphics.CreateTexture(), pixelsPerUnit));
    }

    [Fact]
    public void TheStructuresForTheShadersHaveNoGaps()
    {
        Assert.Equal(48, Unsafe.SizeOf<SpriteInstance>());
        Assert.Equal(36, Unsafe.SizeOf<GpuMeshVertex>());
        Assert.Equal(144, Unsafe.SizeOf<MeshUniforms>());
        Assert.Equal(160, Unsafe.SizeOf<SceneUniforms>());
        Assert.Equal(112, Unsafe.SizeOf<LightUniforms>());
        Assert.Equal(4, Unsafe.SizeOf<PackedColor>());
    }
}
