using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class BranchUnitOfWork(BranchDbContext context) : IBranchUnitOfWork
{
    public void Reset() => context.ChangeTracker.Clear();

    public async Task<int?> TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.ChangeTracker.Entries<BranchOutboxMessage>().Count(entry => entry.State == EntityState.Added);
        return await IsSavedAsync(cancellationToken) ? outboxCount : null;
    }

    private async Task<bool> IsSavedAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsConflict(exception))
        {
            Reset();
            return false;
        }
    }

    private static bool IsConflict(DbUpdateException exception) =>
        exception is DbUpdateConcurrencyException || exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true;
}
