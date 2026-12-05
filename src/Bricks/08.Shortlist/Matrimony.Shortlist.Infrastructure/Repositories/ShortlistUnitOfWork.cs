using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistUnitOfWork(ShortlistDbContext context) : IShortlistUnitOfWork
{
    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var hasEvents = context.ChangeTracker.Entries<ShortlistOutboxMessage>().Any(entry => entry.State == EntityState.Added);
        await SaveTranslatingConflictsAsync(cancellationToken);
        return hasEvents;
    }

    private async Task SaveTranslatingConflictsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw ShortlistErrors.ConcurrencyConflict();
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw ShortlistErrors.ConcurrencyConflict();
        }
    }
}
