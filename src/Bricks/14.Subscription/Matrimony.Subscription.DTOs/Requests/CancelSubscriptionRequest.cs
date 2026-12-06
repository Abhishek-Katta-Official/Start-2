namespace Matrimony.Subscription.DTOs.Requests;

public sealed record CancelSubscriptionRequest(bool AtPeriodEnd, string? Reason);
