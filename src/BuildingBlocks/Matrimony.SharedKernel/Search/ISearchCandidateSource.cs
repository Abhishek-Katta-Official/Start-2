namespace Matrimony.SharedKernel.Search;

public interface ISearchCandidateSource
{
    Task<SearchCandidateSnapshot?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListOwnerUserIdsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListPublishedAmongAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken);
}
