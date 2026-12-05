using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistItemReader(IShortlistEntryRepository entries, ShortlistAvailability availability, ShortlistItemExtrasReader extrasReader, ShortlistCapacityGuard capacity)
{
    public async Task<ShortlistItemsResponse> ReadAsync(MemberShortlist shortlist, ShortlistItemQuery? query, CancellationToken cancellationToken)
    {
        var all = await entries.ListInShortlistAsync(shortlist.Id, cancellationToken);
        var extras = await extrasReader.ReadAsync(shortlist.OwnerUserId, all.Select(entry => entry.Id).ToList(), cancellationToken);
        var people = await availability.ReadVisibleAsync(shortlist.OwnerUserId, cancellationToken);
        var limits = await capacity.ReadAsync(shortlist.OwnerUserId, cancellationToken);
        return shortlist.MapToItems(ShortlistItemFilter.Apply(all, extras, query), all.Count, people, extras, limits);
    }

    public async Task<ShortlistItemResponse> ReadItemAsync(ShortlistEntry entry, bool isAlreadySaved, CancellationToken cancellationToken)
    {
        var extras = await extrasReader.ReadAsync(entry.OwnerUserId, [entry.Id], cancellationToken);
        return entry.MapToItem(await availability.FindVisibleAsync(entry.OwnerUserId, entry.CandidateUserId, cancellationToken), isAlreadySaved, extras);
    }
}
