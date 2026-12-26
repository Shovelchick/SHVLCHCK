using System.Numerics;

namespace Shvlchck.Core.Tests.Input;

public sealed class InputStateTests
{
    private static readonly ScreenSize Screen = new(640, 480);

    private readonly InputState input = new(["jump", "move-left"]);

    [Fact]
    public void NothingIsPressedAtTheStart()
    {
        Assert.False(input.IsDown("jump"));
        Assert.False(input.WasPressed("jump"));
        Assert.Equal(0f, input.GetStrength("jump"));
        Assert.Null(input.MousePosition);
        Assert.False(input.HasMouseMoved);
    }

    [Fact]
    public void HoldingAnActionIsOnePress()
    {
        Advance(jump: 1f);
        Assert.True(input.IsDown("jump"));
        Assert.True(input.WasPressed("jump"));

        Advance(jump: 1f);
        Assert.True(input.IsDown("jump"));
        Assert.False(input.WasPressed("jump"));

        Advance(jump: 0f);
        Assert.False(input.IsDown("jump"));

        Advance(jump: 1f);
        Assert.True(input.WasPressed("jump"));
    }

    [Fact]
    public void AStickCountsAsPressedFromHalfway()
    {
        Advance(jump: 0.49f);
        Assert.False(input.IsDown("jump"));
        Assert.Equal(0.49f, input.GetStrength("jump"));

        Advance(jump: 0.5f);
        Assert.True(input.WasPressed("jump"));
    }

    [Fact]
    public void ActionsDoNotMixUp()
    {
        input.Advance([0f, 1f], null, Screen);

        Assert.False(input.IsDown("jump"));
        Assert.True(input.IsDown("move-left"));
    }

    [Fact]
    public void TheMouseMovesOnlyWhenItsPlaceChanges()
    {
        // The first place is where the mouse already was, so it is not a movement.
        input.Advance([0f, 0f], new Vector2(10f, 20f), Screen);
        Assert.False(input.HasMouseMoved);

        input.Advance([0f, 0f], new Vector2(11f, 20f), Screen);
        Assert.True(input.HasMouseMoved);
        Assert.Equal(new Vector2(11f, 20f), input.MousePosition);
        Assert.Equal(Screen, input.ScreenSize);

        input.Advance([0f, 0f], new Vector2(11f, 20f), Screen);
        Assert.False(input.HasMouseMoved);
    }

    [Fact]
    public void ADroppedFileIsThereForOneStep()
    {
        Assert.Empty(input.DroppedFiles);

        DroppedFile file = new("castle.txt");
        input.Advance([0f, 0f], null, Screen, droppedFiles: [file]);
        Assert.Equal([file], input.DroppedFiles);

        Advance(jump: 0f);
        Assert.Empty(input.DroppedFiles);
    }

    [Theory]
    [InlineData("jmup", "There is no action named 'jmup'. Did you mean 'jump'?")]
    [InlineData("Jump", "Did you mean 'jump'?")]
    [InlineData("fly-away", "Add it to input.json")]
    public void AnUnknownActionIsExplained(string action, string expectedMessage)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => input.IsDown(action));

        Assert.Equal("SHV4001", error.Code);
        Assert.Contains(expectedMessage, error.Message);
    }

    private void Advance(float jump)
    {
        input.Advance([jump, 0f], null, Screen);
    }
}
