using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Infrastructure.Persistence;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PreferenceUnitOfWork(PreferencesDbContext context) : IPreferenceUnitOfWork
{
    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var hasEvents = context.ChangeTracker.Entries<PreferenceOutboxMessage>().Any(entry => entry.State == EntityState.Added);
        await SaveTranslatingConflictsAsync(cancellationToken);
        return hasEvents;
    }

    public async Task<string> NextPreferenceNumberAsync(CancellationToken cancellationToken) =>
        PreferenceNumberFormatter.Format((await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{PreferencesDbContext.SchemaName}].[{PreferencesDbContext.PreferenceNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single());

    private async Task SaveTranslatingConflictsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw PreferenceErrors.ConcurrentChange();
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw new BusinessRuleException("preferences.conflict", "This change conflicts with another record. Reload and try again.");
        }
    }
}
