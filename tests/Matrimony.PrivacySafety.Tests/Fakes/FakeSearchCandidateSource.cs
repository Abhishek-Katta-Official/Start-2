using Matrimony.SharedKernel.Search;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class FakeSearchCandidateSource(IReadOnlyDictionary<Guid, string> profileNames) : ISearchCandidateSource
{
    public Task<SearchCandidateSnapshot?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        Task.FromResult(profileNames.TryGetValue(ownerUserId, out var name) ? Snapshot(ownerUserId, name) : null);

    public Task<IReadOnlyList<Guid>> ListOwnerUserIdsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Guid>>(profileNames.Keys.ToList());

    public Task<IReadOnlyList<Guid>> ListPublishedAmongAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(ownerUserIds.Where(profileNames.ContainsKey).ToList());

    private static SearchCandidateSnapshot Snapshot(Guid ownerUserId, string name) =>
        new(ownerUserId, Guid.NewGuid(), "PRF-1", "Published", 1, name, "M", null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, false, null, null, null, false, 0, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch);
}
