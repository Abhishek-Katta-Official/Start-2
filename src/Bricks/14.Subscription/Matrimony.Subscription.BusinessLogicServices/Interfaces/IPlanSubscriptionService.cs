using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Interfaces;

public interface IPlanSubscriptionService
{
    Task<IReadOnlyList<SubscriptionPlanResponse>> ListPlansAsync(CancellationToken cancellationToken);

    Task<MySubscriptionsResponse> FindMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<MySubscriptionsResponse> SubscribeAsync(Guid userId, SubscribeRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken);

    Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
