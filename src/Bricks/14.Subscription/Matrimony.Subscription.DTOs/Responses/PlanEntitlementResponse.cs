namespace Matrimony.Subscription.DTOs.Responses;

public sealed record PlanEntitlementResponse(string FeatureCode, int? Limit, string ResetPeriod);
