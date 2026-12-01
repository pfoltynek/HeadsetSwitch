namespace HeadsetSwitch.Tests;

public class UpdateGuardTests
{
    [Fact]
    public void TryEnter_First_True() => Assert.True(new UpdateGuard().TryEnter());

    [Fact]
    public void TryEnter_WhileRunning_False()
    {
        var g = new UpdateGuard();
        g.TryEnter();
        Assert.False(g.TryEnter());
    }

    [Fact]
    public void TryEnter_AfterExit_True()
    {
        var g = new UpdateGuard();
        g.TryEnter();
        g.Exit();
        Assert.True(g.TryEnter());
    }

    [Fact]
    public void Exit_WithoutEnter_DoesNotThrowAndStaysUsable()
    {
        var g = new UpdateGuard();
        g.Exit();
        Assert.True(g.TryEnter());
        Assert.False(g.TryEnter());
    }

    [Fact]
    public async Task TryEnter_Concurrent_ExactlyOneWins()
    {
        var g = new UpdateGuard();
        var results = await Task.WhenAll(Enumerable.Range(0, 32).Select(_ => Task.Run(g.TryEnter)));
        Assert.Single(results, r => r);
    }
}
