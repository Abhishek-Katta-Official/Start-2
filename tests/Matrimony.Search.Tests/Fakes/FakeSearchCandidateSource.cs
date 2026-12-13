using Matrimony.SharedKernel.Search;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeSearchCandidateSource(params SearchCandidateSnapshot[] snapshots) : ISearchCandidateSource
{
    public Task<SearchCandidateSnapshot?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        Task.FromResult(snapshots.FirstOrDefault(snapshot => snapshot.OwnerUserId == ownerUserId));

    public Task<IReadOnlyList<Guid>> ListOwnerUserIdsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(snapshots.Select(snapshot => snapshot.OwnerUserId).ToList());

    public Task<IReadOnlyList<Guid>> ListPublishedAmongAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(snapshots.Select(snapshot => snapshot.OwnerUserId).Where(ownerUserIds.Contains).ToList());
}
