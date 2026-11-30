using System.Collections.Concurrent;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class InMemoryPartnerPreferenceRepository : IPartnerPreferenceRepository
{
    private readonly ConcurrentDictionary<Guid, PartnerPreference> _entities = new();

    public Task AddAsync(PartnerPreference entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<PartnerPreference?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<PartnerPreference>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PartnerPreference>>(_entities.Values.ToList());
}
