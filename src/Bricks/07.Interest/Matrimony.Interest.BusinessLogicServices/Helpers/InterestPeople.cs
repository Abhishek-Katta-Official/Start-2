using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestPeople(IMatchProfileSource profiles)
{
    public async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> MapAllAsync(CancellationToken cancellationToken) =>
        (await profiles.ListPublishedAsync(cancellationToken)).ToDictionary(profile => profile.UserId);

    public async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> MapOneAsync(Guid userId, CancellationToken cancellationToken) =>
        await profiles.FindPublishedAsync(userId, cancellationToken) is { } profile ? new Dictionary<Guid, MatchProfileSnapshot> { [userId] = profile } : new Dictionary<Guid, MatchProfileSnapshot>();
}
