using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistReader(
    IMemberShortlistRepository shortlists,
    IShortlistEntryRepository entries,
    IMatchProfileSource profiles,
    ShortlistCapacityGuard capacity)
{
    public async Task<ShortlistResponse> ReadAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        var shortlist = await shortlists.FindDefaultAsync(ownerUserId, cancellationToken);
        IReadOnlyList<ShortlistEntry> saved = shortlist is null ? [] : await entries.ListInShortlistAsync(shortlist.Id, cancellationToken);
        var people = await profiles.MapPublishedByUserAsync(cancellationToken);
        var limits = await capacity.ReadAsync(ownerUserId, cancellationToken);
        return saved.MapToShortlist(people, limits.Limit, limits.HasPaidPlan);
    }
}
