using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Persistence;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class SearchUnitOfWork(SearchDbContext context) : ISearchUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
