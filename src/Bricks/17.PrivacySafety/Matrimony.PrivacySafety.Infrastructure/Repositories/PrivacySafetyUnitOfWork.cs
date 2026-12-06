using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class PrivacySafetyUnitOfWork(PrivacySafetyDbContext context) : IPrivacySafetyUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.ChangeTracker.Entries<PrivacySafetyOutboxMessage>().Count(entry => entry.State == EntityState.Added);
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
            throw PrivacySafetyErrors.Conflict("Someone else changed this record. Reload and try again.");
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw PrivacySafetyErrors.Conflict("This record already exists.");
        }
    }
}
