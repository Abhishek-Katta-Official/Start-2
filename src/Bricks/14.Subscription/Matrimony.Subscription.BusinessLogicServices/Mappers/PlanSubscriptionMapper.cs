using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.DTOs.Responses;
using Matrimony.Subscription.Models.ValueObjects;

namespace Matrimony.Subscription.BusinessLogicServices.Mappers;

public static class PlanSubscriptionMapper
{
    public static PlanSubscriptionResponse MapToResponse(this PlanSubscription entity) =>
        new(entity.Id, entity.OwnerUserId, entity.PlanCode, entity.Kind.ToString(), entity.BranchId, entity.MatchmakerId, entity.Status.ToString(), entity.StartsOn, entity.EndsOn);

    public static SubscriptionPlanResponse MapToResponse(this SubscriptionPlan plan) =>
        new(plan.Code, plan.Name, plan.Tagline, plan.PriceLabel, plan.PriceInRupees, plan.Kind.ToString(), plan.DurationDays, plan.Features, plan.FeatureCodes);

    public static PlanSubscriptionStatistics MapToStatistics(this IReadOnlyList<PlanSubscription> all) =>
        new(all.Count, all.Count(subscription => subscription.Status == PlanSubscriptionStatus.Active), all.Count(subscription => subscription.Status == PlanSubscriptionStatus.Archived));

    public static PlanSubscriptionStatisticsResponse MapToResponse(this PlanSubscriptionStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
