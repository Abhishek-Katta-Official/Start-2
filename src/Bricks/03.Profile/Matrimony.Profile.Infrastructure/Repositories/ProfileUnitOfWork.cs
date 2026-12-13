using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Infrastructure.Persistence;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class ProfileUnitOfWork(ProfileDbContext context) : IProfileUnitOfWork
{
    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var hasEvents = context.ChangeTracker.Entries<ProfileOutboxMessage>().Any(entry => entry.State == EntityState.Added);
        await SaveTranslatingConflictsAsync(cancellationToken);
        return hasEvents;
    }

    public void DiscardChanges() => context.ChangeTracker.Clear();

    private async Task SaveTranslatingConflictsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw ProfileErrors.ConcurrentChange();
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw ProfileErrors.Conflict();
        }
    }
}
