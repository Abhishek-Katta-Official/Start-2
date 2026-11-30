using System.Collections.Concurrent;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class InMemoryMatchmakerStaffRepository : IMatchmakerStaffRepository
{
    private readonly ConcurrentDictionary<Guid, MatchmakerStaff> _entities = new();

    public Task AddAsync(MatchmakerStaff entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<MatchmakerStaff?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<MatchmakerStaff>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MatchmakerStaff>>(_entities.Values.ToList());
}
