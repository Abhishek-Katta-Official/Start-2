namespace Matrimony.Subscription.DTOs.Responses;

public sealed record EntitlementResponse(string FeatureCode, bool IsAllowed, int? Limit, string ReasonCode, string? PlanCode);
