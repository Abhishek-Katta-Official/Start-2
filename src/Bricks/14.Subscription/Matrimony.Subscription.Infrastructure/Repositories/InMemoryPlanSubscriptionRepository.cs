using System.Collections.Concurrent;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class InMemoryPlanSubscriptionRepository : IPlanSubscriptionRepository
{
    private readonly ConcurrentDictionary<Guid, PlanSubscription> _entities = new();

    public Task AddAsync(PlanSubscription entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<PlanSubscription?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<PlanSubscription>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PlanSubscription>>(_entities.Values.ToList());
}
