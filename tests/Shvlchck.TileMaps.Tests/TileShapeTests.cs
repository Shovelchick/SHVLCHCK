namespace Shvlchck.TileMaps.Tests;

public sealed class TileShapeTests
{
    [Theory]
    [InlineData(TileShape.Empty, 0f, 0f, 0f)]
    [InlineData(TileShape.Solid, 1f, 1f, 1f)]
    [InlineData(TileShape.Ledge, 1f, 1f, 1f)]
    [InlineData(TileShape.SteepUpRight, 0f, 0.25f, 1f)]
    [InlineData(TileShape.SteepUpLeft, 1f, 0.75f, 0f)]
    [InlineData(TileShape.GentleUpRightLow, 0f, 0.125f, 0.5f)]
    [InlineData(TileShape.GentleUpRightHigh, 0.5f, 0.625f, 1f)]
    [InlineData(TileShape.GentleUpLeftHigh, 1f, 0.875f, 0.5f)]
    [InlineData(TileShape.GentleUpLeftLow, 0.5f, 0.375f, 0f)]
    public void TheGroundHasItsHeight(TileShape shape, float left, float afterAQuarter, float right)
    {
        Assert.Equal(
            (left, afterAQuarter, right), (shape.GetGroundHeight(0f), shape.GetGroundHeight(0.25f), shape.GetGroundHeight(1f)));
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(1.1f)]
    [InlineData(float.NaN)]
    public void APlaceOutsideTheTileIsRefused(float fromLeft)
    {
        Assert.Contains(
            "from 0 at the left side", Assert.Throws<ArgumentOutOfRangeException>(() => TileShape.Solid.GetGroundHeight(fromLeft)).Message);
    }
}
