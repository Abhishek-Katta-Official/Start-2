using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistItemReader(IShortlistEntryRepository entries, IMatchProfileSource profiles, ShortlistCapacityGuard capacity)
{
    public async Task<ShortlistItemsResponse> ReadAsync(MemberShortlist shortlist, CancellationToken cancellationToken)
    {
        var items = await entries.ListInShortlistAsync(shortlist.Id, cancellationToken);
        var people = await profiles.MapPublishedByUserAsync(cancellationToken);
        var limits = await capacity.ReadAsync(shortlist.OwnerUserId, cancellationToken);
        return shortlist.MapToItems(items, people, limits);
    }

    public async Task<ShortlistItemResponse> ReadItemAsync(ShortlistEntry entry, bool isAlreadySaved, CancellationToken cancellationToken) =>
        entry.MapToItem(await profiles.FindPublishedAsync(entry.CandidateUserId, cancellationToken), isAlreadySaved);
}
