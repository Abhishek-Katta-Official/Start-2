namespace Matrimony.Notification.Domain.Rules;

public static class RetrySchedule
{
    public static TimeSpan? NextDelay(RetryPolicy policy, int attemptsMade, double randomFraction) =>
        attemptsMade >= policy.MaxAttempts ? null : TimeSpan.FromTicks((long)(CalculateCeiling(policy, attemptsMade).Ticks * Math.Clamp(randomFraction, 0d, 1d)));

    public static TimeSpan CalculateCeiling(RetryPolicy policy, int attemptsMade) =>
        TimeSpan.FromTicks((long)Math.Min(policy.BaseDelay.Ticks * Math.Pow(2, Math.Max(attemptsMade, 1) - 1), policy.MaxDelay.Ticks));
}
