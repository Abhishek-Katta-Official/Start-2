namespace Matrimony.Interest.Domain.Values;

public sealed record InterestChange(InterestActor? Actor, DateTimeOffset Now, string? Reason = null, string? CorrelationId = null)
{
    public static InterestChange System(DateTimeOffset now, string reason) => new(null, now, reason);

    public InterestChange Because(string? reason) => this with { Reason = reason };
}
