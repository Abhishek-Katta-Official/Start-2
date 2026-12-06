using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class SubscriptionUnitOfWork(SubscriptionDbContext context) : ISubscriptionUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.ChangeTracker.Entries<SubscriptionOutboxMessage>().Count(entry => entry.State == EntityState.Added);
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
            throw SubscriptionErrors.Conflict("This subscription changed while you were working. Reload and try again.");
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw SubscriptionErrors.Conflict("This plan version or subscription already exists.");
        }
    }
}
