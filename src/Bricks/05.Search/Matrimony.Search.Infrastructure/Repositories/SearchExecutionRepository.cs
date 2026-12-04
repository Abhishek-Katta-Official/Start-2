using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class SearchExecutionRepository(SearchDbContext context) : ISearchExecutionRepository
{
    public void Add(SearchExecution execution) => context.SearchExecutions.Add(execution);

    public Task<SearchExecution?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.SearchExecutions.FirstOrDefaultAsync(execution => execution.Id == id, cancellationToken);

    public async Task<IReadOnlyList<SearchExecution>> ListVisibleForMemberAsync(Guid memberUserId, int take, CancellationToken cancellationToken) =>
        await context.SearchExecutions.AsNoTracking().Where(execution => execution.MemberUserId == memberUserId && !execution.IsHiddenFromHistory).OrderByDescending(execution => execution.ExecutedOn).Take(take).ToListAsync(cancellationToken);

    public Task<int> HideAllForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        context.SearchExecutions.Where(execution => execution.MemberUserId == memberUserId && !execution.IsHiddenFromHistory).ExecuteUpdateAsync(setters => setters.SetProperty(execution => execution.IsHiddenFromHistory, true), cancellationToken);

    public Task<int> DeleteExecutedBeforeAsync(DateTimeOffset cutoff, CancellationToken cancellationToken) =>
        context.SearchExecutions.IgnoreQueryFilters().Where(execution => execution.ExecutedOn < cutoff).ExecuteDeleteAsync(cancellationToken);
}
