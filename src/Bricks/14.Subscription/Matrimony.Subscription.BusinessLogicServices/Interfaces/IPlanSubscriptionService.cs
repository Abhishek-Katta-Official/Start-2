using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Interfaces;

public interface IPlanSubscriptionService
{
    Task<PlanSubscriptionResponse> CreateAsync(CancellationToken cancellationToken);

    Task<PlanSubscriptionResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken);

    Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
