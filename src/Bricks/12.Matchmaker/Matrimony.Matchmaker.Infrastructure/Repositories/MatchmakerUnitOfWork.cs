using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerUnitOfWork(MatchmakerDbContext context) : IMatchmakerUnitOfWork
{
    public void Reset() => context.ChangeTracker.Clear();

    public async Task<int?> TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.ChangeTracker.Entries<MatchmakerOutboxMessage>().Count(entry => entry.State == EntityState.Added);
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
