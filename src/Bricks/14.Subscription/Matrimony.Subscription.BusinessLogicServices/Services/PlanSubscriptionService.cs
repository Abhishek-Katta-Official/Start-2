using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Mappers;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.DTOs.Responses;
using Matrimony.Subscription.Models.ValueObjects;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class PlanSubscriptionService(IPlanSubscriptionRepository repository) : IPlanSubscriptionService
{
    public async Task<PlanSubscriptionResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = PlanSubscription.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<PlanSubscriptionResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new PlanSubscriptionStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == PlanSubscriptionStatus.Active),
            entities.Count(entity => entity.Status == PlanSubscriptionStatus.Archived));
        return statistics.MapToResponse();
    }
}
