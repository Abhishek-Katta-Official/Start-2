namespace Matrimony.Subscription.DTOs.Responses;

public sealed record PlanSubscriptionResponse(Guid Id, string SubscriptionNumber, Guid OwnerUserId, string PlanCode, int PlanVersion, string Kind, Guid? BranchId, Guid? MatchmakerId, string Status, long PriceMinorUnits, string Currency, Guid? PaymentOrderId, DateTimeOffset StartsOn, DateTimeOffset? EndsOn, bool CancelAtPeriodEnd, DateTimeOffset? CancelledOn, string? CancellationReason);
