using Matrimony.Subscription.Domain.Enums;

namespace Matrimony.Subscription.Domain.Values;

public sealed record SubscriptionStatusChange(PlanSubscriptionStatus? From, PlanSubscriptionStatus To, string Reason);
