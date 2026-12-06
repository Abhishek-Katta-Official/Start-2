namespace Matrimony.SharedKernel.Subscriptions;

public sealed record EntitlementDecision(string FeatureCode, bool IsAllowed, int? Limit, string ReasonCode, string? PlanCode)
{
    public const string AllowedReason = "subscription.entitled";

    public const string NotEntitledReason = "subscription.not_entitled";
}
