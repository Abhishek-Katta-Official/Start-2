using Matrimony.Search.Domain.Repositories;

namespace Matrimony.Search.Tests.Fakes;

public sealed class CountingSearchUnitOfWork : ISearchUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount += 1;
        return Task.CompletedTask;
    }
}
