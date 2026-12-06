using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Interfaces;

public interface IPlanSubscriptionService
{
    Task<MySubscriptionsResponse> FindMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscriptionResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<SubscriptionCheckoutResponse> SubscribeAsync(Guid userId, SubscribeRequest request, CancellationToken cancellationToken);

    Task<PlanSubscriptionResponse> CancelMineAsync(Guid userId, Guid subscriptionId, CancelSubscriptionRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<SubscriptionHistoryResponse>> ListMyHistoryAsync(Guid userId, Guid subscriptionId, CancellationToken cancellationToken);

    Task<IReadOnlyList<EntitlementResponse>> ListMyEntitlementsAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken);

    Task<PlanSubscriptionResponse> CancelAsStaffAsync(Guid actorUserId, Guid subscriptionId, CancelSubscriptionRequest request, CancellationToken cancellationToken);

    Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
