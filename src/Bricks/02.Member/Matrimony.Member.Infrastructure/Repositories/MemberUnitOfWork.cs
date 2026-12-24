using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Infrastructure.Persistence;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberUnitOfWork(MemberDbContext context) : IMemberUnitOfWork
{
    public void Reset() => context.ChangeTracker.Clear();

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
            throw MemberErrors.ConcurrentChange();
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw new BusinessRuleException("member.conflict", "This change conflicts with another record (for example a duplicate link, number or open request). Reload and try again.");
        }
    }
}
