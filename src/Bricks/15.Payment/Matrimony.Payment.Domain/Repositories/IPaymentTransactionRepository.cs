using Matrimony.Payment.Domain.Entities;

namespace Matrimony.Payment.Domain.Repositories;

public interface IPaymentTransactionRepository
{
    Task AddAsync(PaymentTransaction entity, CancellationToken cancellationToken);

    Task<PaymentTransaction?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentTransaction>> ListAsync(CancellationToken cancellationToken);
}
