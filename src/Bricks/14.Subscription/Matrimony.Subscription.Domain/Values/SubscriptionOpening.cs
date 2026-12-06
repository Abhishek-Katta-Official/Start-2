namespace Matrimony.Subscription.Domain.Values;

public sealed record SubscriptionOpening(Guid OwnerUserId, string SubscriptionNumber, Guid? BranchId, Guid? MatchmakerId);
