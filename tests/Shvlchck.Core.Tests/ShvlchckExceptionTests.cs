namespace Shvlchck.Core.Tests;

public sealed class ShvlchckExceptionTests
{
    [Fact]
    public void MessageStartsWithTheCode()
    {
        InvalidOperationException cause = new("cause");

        ShvlchckException error = new("SHV9999", "Something broke. Fix it.", cause);

        Assert.Equal("SHV9999", error.Code);
        Assert.Equal("SHV9999: Something broke. Fix it.", error.Message);
        Assert.Same(cause, error.InnerException);
    }
}
