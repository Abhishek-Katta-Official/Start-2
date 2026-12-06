using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Repositories;

public sealed class TenantUnitOfWork(TenantDbContext context) : ITenantUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.CollectOutboxMessages();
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
            throw TenantErrors.ConcurrentChange();
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw TenantErrors.Conflict();
        }
    }
}
