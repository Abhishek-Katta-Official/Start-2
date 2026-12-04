using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestUnitOfWork(InterestDbContext context) : IInterestUnitOfWork
{
    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var hasEvents = context.ChangeTracker.Entries<InterestOutboxMessage>().Any(entry => entry.State == EntityState.Added);
        await SaveTranslatingConflictsAsync(cancellationToken);
        return hasEvents;
    }

    public async Task<string> NextInterestNumberAsync(CancellationToken cancellationToken) =>
        InterestNumberFormatter.Format((await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{InterestDbContext.SchemaName}].[{InterestDbContext.InterestNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single());

    private async Task SaveTranslatingConflictsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw InterestErrors.ConcurrencyConflict();
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw InterestErrors.ConcurrencyConflict();
        }
    }
}
