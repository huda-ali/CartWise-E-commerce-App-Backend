using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class ClockTests
{
    [Fact]
    public void SystemClockReturnsUtc()
    {
        IClock clock = new SystemClock();

        Assert.Equal(TimeSpan.Zero, clock.UtcNow.Offset);
    }

    [Fact]
    public void SystemClockImplementsIClock()
    {
        var clock = new SystemClock();

        Assert.IsAssignableFrom<IClock>(clock);
    }
}
