namespace Matrimony.Subscription.DTOs.Responses;

public sealed record PlanSubscriptionResponse(
    Guid Id,
    Guid OwnerUserId,
    string PlanCode,
    string Kind,
    Guid? BranchId,
    Guid? MatchmakerId,
    string Status,
    DateTimeOffset StartsOn,
    DateTimeOffset? EndsOn);
