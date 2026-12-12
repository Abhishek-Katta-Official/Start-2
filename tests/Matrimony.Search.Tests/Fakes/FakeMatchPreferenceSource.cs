using Matrimony.SharedKernel.Matching;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeMatchPreferenceSource : IMatchPreferenceSource
{
    public Task<MatchPreferenceSnapshot?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult<MatchPreferenceSnapshot?>(MatchPreferenceSnapshot.Open(userId) with { VersionNumber = 1 });

    public Task<IReadOnlyList<MatchPreferenceSnapshot>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MatchPreferenceSnapshot>>([]);
}
