using Matrimony.Search.Domain.Entities;

namespace Matrimony.Search.Domain.Repositories;

public interface ISearchExecutionRepository
{
    void Add(SearchExecution execution);

    Task<SearchExecution?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<SearchExecution>> ListVisibleForMemberAsync(Guid memberUserId, int take, CancellationToken cancellationToken);

    Task<int> HideAllForMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<int> DeleteExecutedBeforeAsync(DateTimeOffset cutoff, CancellationToken cancellationToken);
}
