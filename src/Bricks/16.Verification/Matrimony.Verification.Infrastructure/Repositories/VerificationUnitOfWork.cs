using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationUnitOfWork(VerificationDbContext context) : IVerificationUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.ChangeTracker.Entries<VerificationOutboxMessage>().Count(entry => entry.State == EntityState.Added);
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
            throw VerificationErrors.Conflict("Someone else changed this check. Reload and try again.");
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw VerificationErrors.Conflict("You already have an open request for this check.");
        }
    }
}
