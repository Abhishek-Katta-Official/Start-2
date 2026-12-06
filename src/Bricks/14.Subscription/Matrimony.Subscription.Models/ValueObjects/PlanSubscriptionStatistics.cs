namespace Matrimony.Subscription.Models.ValueObjects;

public sealed record PlanSubscriptionStatistics(int TotalCount, int ActiveCount, int PendingPaymentCount, int EndedCount);
