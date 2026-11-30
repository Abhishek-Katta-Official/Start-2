using System.Collections.Concurrent;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class InMemoryUserAccountRepository : IUserAccountRepository
{
    private readonly ConcurrentDictionary<Guid, UserAccount> _entities = new();

    public Task AddAsync(UserAccount entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<UserAccount?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<UserAccount>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<UserAccount>>(_entities.Values.ToList());
}
