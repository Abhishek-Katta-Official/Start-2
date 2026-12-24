using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class SearchUnitOfWork(SearchDbContext context) : ISearchUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw SearchErrors.ChangedConcurrently();
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw SearchErrors.ChangedConcurrently();
        }
    }

    public void DiscardChanges() => context.ChangeTracker.Clear();
}
