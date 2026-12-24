using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;

namespace Matrimony.Search.Tests.Fakes;

public sealed class CountingSearchUnitOfWork(int conflicts = 0) : ISearchUnitOfWork
{
    public int SaveCount { get; private set; }

    public int DiscardCount { get; private set; }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount += 1;
        return SaveCount <= conflicts ? Task.FromException(SearchErrors.ChangedConcurrently()) : Task.CompletedTask;
    }

    public void DiscardChanges() => DiscardCount += 1;
}
