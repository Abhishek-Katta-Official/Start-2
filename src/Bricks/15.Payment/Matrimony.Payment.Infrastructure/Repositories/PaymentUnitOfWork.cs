using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Repositories;

public sealed class PaymentUnitOfWork(PaymentDbContext context) : IPaymentUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.ChangeTracker.Entries<PaymentOutboxMessage>().Count(entry => entry.State == EntityState.Added);
        await SaveTranslatingConflictsAsync(cancellationToken);
        return outboxCount;
    }

    private async Task SaveTranslatingConflictsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw PaymentErrors.Conflict("This payment changed at the same time. Reload and try again.");
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw PaymentErrors.Conflict("A payment order with this idempotency key already exists.");
        }
    }
}
