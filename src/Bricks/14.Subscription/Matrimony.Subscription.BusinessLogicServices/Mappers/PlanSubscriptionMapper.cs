using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.DTOs.Responses;
using Matrimony.Subscription.Models.ValueObjects;

namespace Matrimony.Subscription.BusinessLogicServices.Mappers;

public static class PlanSubscriptionMapper
{
    public static PlanSubscriptionResponse MapToResponse(this PlanSubscription entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static PlanSubscriptionStatisticsResponse MapToResponse(this PlanSubscriptionStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
