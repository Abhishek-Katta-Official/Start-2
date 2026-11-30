namespace Matrimony.Subscription.DTOs.Responses;

public sealed record PlanSubscriptionResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
