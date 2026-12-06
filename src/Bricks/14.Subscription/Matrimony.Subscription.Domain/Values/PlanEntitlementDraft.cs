using Matrimony.Subscription.Domain.Enums;

namespace Matrimony.Subscription.Domain.Values;

public sealed record PlanEntitlementDraft(string FeatureCode, int? Limit, EntitlementResetPeriod ResetPeriod);
