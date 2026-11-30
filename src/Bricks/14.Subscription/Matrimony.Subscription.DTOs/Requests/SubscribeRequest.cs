namespace Matrimony.Subscription.DTOs.Requests;

public sealed record SubscribeRequest(string PlanCode, Guid? BranchId, Guid? MatchmakerId);
