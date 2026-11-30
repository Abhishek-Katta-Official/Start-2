using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Repositories;

public sealed class PaymentTransactionRepository(PaymentDbContext context) : IPaymentTransactionRepository
{
    public async Task AddAsync(PaymentTransaction entity, CancellationToken cancellationToken)
    {
        context.PaymentTransactions.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<PaymentTransaction?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.PaymentTransactions.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PaymentTransaction>> ListAsync(CancellationToken cancellationToken) =>
        await context.PaymentTransactions
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
