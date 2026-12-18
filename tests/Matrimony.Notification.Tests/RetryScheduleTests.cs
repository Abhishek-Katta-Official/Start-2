using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class RetryScheduleTests
{
    [Theory]
    [InlineData(1, 30)]
    [InlineData(2, 60)]
    [InlineData(3, 120)]
    [InlineData(5, 480)]
    public void NextDelay_WithFullJitter_StaysWithinTheExponentialCeiling(int attemptsMade, int ceilingSeconds)
    {
        Assert.Equal(TimeSpan.FromSeconds(ceilingSeconds), RetrySchedule.NextDelay(RetryPolicy.Default, attemptsMade, 1d));
        Assert.Equal(TimeSpan.Zero, RetrySchedule.NextDelay(RetryPolicy.Default, attemptsMade, 0d));
        Assert.Equal(TimeSpan.FromSeconds(ceilingSeconds / 2d), RetrySchedule.NextDelay(RetryPolicy.Default, attemptsMade, 0.5d));
    }

    [Fact]
    public void NextDelay_StopsAtMaxAttempts()
    {
        Assert.Null(RetrySchedule.NextDelay(RetryPolicy.Default, 6, 0.5d));
    }

    [Fact]
    public void CalculateCeiling_IsCappedAtTheMaximumDelay()
    {
        Assert.Equal(TimeSpan.FromHours(1), RetrySchedule.CalculateCeiling(RetryPolicy.Default, 20));
    }
}
