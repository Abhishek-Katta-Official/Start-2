using System.Collections.Concurrent;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Repositories;

namespace Matrimony.Payment.Infrastructure.Repositories;

public sealed class InMemoryPaymentTransactionRepository : IPaymentTransactionRepository
{
    private readonly ConcurrentDictionary<Guid, PaymentTransaction> _entities = new();

    public Task AddAsync(PaymentTransaction entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<PaymentTransaction?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<PaymentTransaction>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PaymentTransaction>>(_entities.Values.ToList());
}
