namespace Matrimony.Subscription.DTOs.Requests;

public sealed record PlanEntitlementRequest(string FeatureCode, int? Limit, string? ResetPeriod);
