namespace Matrimony.Subscription.DTOs.Responses;

public sealed record SubscriptionHistoryResponse(string? FromStatus, string ToStatus, string Reason, Guid? ActorUserId, DateTimeOffset ChangedOn);
