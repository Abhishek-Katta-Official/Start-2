using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.DTOs.Responses;
using Matrimony.Subscription.Models.ValueObjects;

namespace Matrimony.Subscription.BusinessLogicServices.Mappers;

public static class PlanSubscriptionMapper
{
    public static PlanSubscriptionResponse MapToResponse(this PlanSubscription entity) =>
        new(
            entity.Id, entity.SubscriptionNumber, entity.OwnerUserId, entity.PlanCode, entity.PlanVersion, entity.Kind.ToString(), entity.BranchId, entity.MatchmakerId,
            entity.Status.ToString(), entity.PriceMinorUnits, entity.Currency, entity.PaymentOrderId, entity.StartsOn, entity.EndsOn, entity.CancelAtPeriodEnd,
            entity.CancelledOn, entity.CancellationReason);

    public static PlanSubscriptionStatistics MapToStatistics(this IReadOnlyList<PlanSubscription> all, DateTimeOffset now) =>
        new(
            all.Count,
            all.Count(subscription => subscription.IsActiveOn(now)),
            all.Count(subscription => subscription.Status == PlanSubscriptionStatus.PendingPayment),
            all.Count(subscription => SubscriptionLifecycle.IsFinal(subscription.Status)));

    public static PlanSubscriptionStatisticsResponse MapToResponse(this PlanSubscriptionStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.PendingPaymentCount, statistics.EndedCount);

    public static SubscriptionHistoryResponse MapToResponse(this SubscriptionStatusHistory history) =>
        new(history.FromStatus?.ToString(), history.ToStatus.ToString(), history.Reason, history.ActorUserId, history.ChangedOn);
}
