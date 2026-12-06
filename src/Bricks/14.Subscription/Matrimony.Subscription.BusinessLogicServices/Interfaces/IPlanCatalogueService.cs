using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Interfaces;

public interface IPlanCatalogueService
{
    Task<IReadOnlyList<SubscriptionPlanResponse>> ListPublishedAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SubscriptionPlanResponse>> ListVersionsAsync(string code, CancellationToken cancellationToken);

    Task<SubscriptionPlanResponse> CreateDraftAsync(PlanDraftRequest request, CancellationToken cancellationToken);

    Task<SubscriptionPlanResponse> ReviseDraftAsync(Guid planVersionId, PlanDraftRequest request, CancellationToken cancellationToken);

    Task<SubscriptionPlanResponse> PublishAsync(Guid planVersionId, CancellationToken cancellationToken);
}
