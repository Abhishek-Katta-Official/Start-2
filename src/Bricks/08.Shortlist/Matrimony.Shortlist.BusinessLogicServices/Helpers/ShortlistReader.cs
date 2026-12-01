using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistReader(
    IShortlistEntryRepository entries,
    IShortlistSettingsRepository settings,
    IMatchProfileSource profiles,
    IMembershipTierReader tiers)
{
    public async Task<ShortlistResponse> ReadAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        var saved = await entries.ListForOwnerAsync(ownerUserId, cancellationToken);
        var people = await profiles.MapPublishedByUserAsync(cancellationToken);
        var hasPaidPlan = await tiers.HasPaidPlanAsync(ownerUserId, cancellationToken);
        var limit = (await settings.ReadCurrentAsync(cancellationToken)).LimitFor(hasPaidPlan);
        return saved.MapToShortlist(people, limit, hasPaidPlan);
    }
}
