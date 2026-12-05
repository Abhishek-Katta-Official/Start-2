using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Safety;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistAvailability(IMatchProfileSource profiles, IMemberBlockReader blocks)
{
    public async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> ReadVisibleAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        var blocked = (await blocks.ListBlockedRelationsAsync(ownerUserId, cancellationToken)).ToHashSet();
        return (await profiles.ListPublishedAsync(cancellationToken)).Where(profile => !blocked.Contains(profile.UserId)).ToDictionary(profile => profile.UserId);
    }

    public async Task<MatchProfileSnapshot?> FindVisibleAsync(Guid ownerUserId, Guid candidateUserId, CancellationToken cancellationToken) =>
        (await blocks.ListBlockedRelationsAsync(ownerUserId, cancellationToken)).Contains(candidateUserId)
            ? null
            : await profiles.FindPublishedAsync(candidateUserId, cancellationToken);

    public async Task EnsureDiscoverableAsync(Guid ownerUserId, Guid candidateUserId, CancellationToken cancellationToken)
    {
        if (await FindVisibleAsync(ownerUserId, candidateUserId, cancellationToken) is null) throw ShortlistErrors.NotDiscoverable();
    }
}
