using System.Collections.Concurrent;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class InMemoryVerificationRequestRepository : IVerificationRequestRepository
{
    private readonly ConcurrentDictionary<Guid, VerificationRequest> _entities = new();

    public Task AddAsync(VerificationRequest entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<VerificationRequest?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<VerificationRequest>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<VerificationRequest>>(_entities.Values.ToList());
}
