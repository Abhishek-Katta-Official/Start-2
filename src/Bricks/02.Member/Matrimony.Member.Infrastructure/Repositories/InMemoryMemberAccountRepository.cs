using System.Collections.Concurrent;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class InMemoryMemberAccountRepository : IMemberAccountRepository
{
    private readonly ConcurrentDictionary<Guid, MemberAccount> _entities = new();

    public Task AddAsync(MemberAccount entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MemberAccount>>(_entities.Values.ToList());
}
