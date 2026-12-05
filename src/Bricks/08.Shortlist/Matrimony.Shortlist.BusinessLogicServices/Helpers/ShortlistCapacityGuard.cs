using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Models.ValueObjects;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistCapacityGuard(
    IShortlistEntryRepository entries,
    IShortlistSettingsRepository settings,
    ShortlistAvailability availability,
    IMembershipTierReader tiers)
{
    public async Task<ShortlistCapacity> ReadAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        var hasPaidPlan = await tiers.HasPaidPlanAsync(ownerUserId, cancellationToken);
        return new ShortlistCapacity((await settings.ReadCurrentAsync(cancellationToken)).LimitFor(hasPaidPlan), hasPaidPlan);
    }

    public async Task EnsureCanAddAsync(MemberShortlist shortlist, Guid candidateUserId, CancellationToken cancellationToken)
    {
        ShortlistRules.EnsureNotSelf(shortlist.OwnerUserId, candidateUserId);
        await availability.EnsureDiscoverableAsync(shortlist.OwnerUserId, candidateUserId, cancellationToken);
        var capacity = await ReadAsync(shortlist.OwnerUserId, cancellationToken);
        ShortlistRules.EnsureWithinLimit(await entries.CountInShortlistAsync(shortlist.Id, cancellationToken), capacity.Limit, capacity.HasPaidPlan);
    }
}
