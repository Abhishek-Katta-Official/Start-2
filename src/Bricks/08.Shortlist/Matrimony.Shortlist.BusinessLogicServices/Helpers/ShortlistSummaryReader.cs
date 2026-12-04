using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistSummaryReader(IMemberShortlistRepository shortlists, IShortlistEntryRepository entries)
{
    public async Task<IReadOnlyList<ShortlistSummaryResponse>> ListAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        var owned = await shortlists.ListForOwnerAsync(ownerUserId, cancellationToken);
        var counts = await entries.CountByShortlistAsync(ownerUserId, cancellationToken);
        return owned.Select(shortlist => shortlist.MapToSummary(counts.GetValueOrDefault(shortlist.Id))).ToList();
    }

    public async Task<ShortlistSummaryResponse> ReadAsync(MemberShortlist shortlist, CancellationToken cancellationToken) =>
        shortlist.MapToSummary(await entries.CountInShortlistAsync(shortlist.Id, cancellationToken));
}
