using System.Collections.Concurrent;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class InMemoryMemberProfileRepository : IMemberProfileRepository
{
    private readonly ConcurrentDictionary<Guid, MemberProfile> _entities = new();

    public Task AddAsync(MemberProfile entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<MemberProfile?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<MemberProfile>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MemberProfile>>(_entities.Values.ToList());
}
