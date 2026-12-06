namespace Matrimony.Subscription.DTOs.Responses;

public sealed record PlanSubscriptionStatisticsResponse(int TotalCount, int ActiveCount, int PendingPaymentCount, int EndedCount);
