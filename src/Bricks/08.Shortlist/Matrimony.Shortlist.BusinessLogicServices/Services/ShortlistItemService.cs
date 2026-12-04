using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistItemService(
    IMemberShortlistRepository shortlists,
    IShortlistEntryRepository entries,
    ShortlistItemAdder adder,
    ShortlistItemReader reader,
    TimeProvider timeProvider) : IShortlistItemService
{
    public async Task<ShortlistItemsResponse> ListAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken) =>
        await reader.ReadAsync(await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken), cancellationToken);

    public Task<ShortlistItemResponse> AddAsync(Guid ownerUserId, Guid actorUserId, Guid shortlistId, ShortlistItemRequest request, CancellationToken cancellationToken) =>
        adder.AddAsync(ownerUserId, actorUserId, shortlistId, request, cancellationToken);

    public async Task<ShortlistItemResponse> UpdateAsync(Guid ownerUserId, Guid itemId, ShortlistItemUpdateRequest request, CancellationToken cancellationToken)
    {
        var entry = await entries.RequireOwnedAsync(ownerUserId, itemId, cancellationToken);
        (await shortlists.RequireOwnedAsync(ownerUserId, entry.ShortlistId, cancellationToken)).EnsureActive().Touch(timeProvider.GetUtcNow());
        entry.Organize(ShortlistValueParser.ParseOptional<ShortlistPriority>(request.Priority), ShortlistValueParser.ParseOptional<ShortlistReviewStatus>(request.ReviewStatus), request.DisplayOrder);
        await entries.SaveChangesAsync(cancellationToken);
        return await reader.ReadItemAsync(entry, false, cancellationToken);
    }

    public async Task RemoveAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken)
    {
        if (await entries.FindAsync(itemId, cancellationToken) is not { } entry || entry.OwnerUserId != ownerUserId)
        {
            return;
        }
        (await shortlists.RequireOwnedAsync(ownerUserId, entry.ShortlistId, cancellationToken)).EnsureActive().Touch(timeProvider.GetUtcNow());
        entries.Remove(entry);
        await entries.SaveChangesAsync(cancellationToken);
    }

    public async Task<ShortlistItemsResponse> ReorderAsync(Guid ownerUserId, Guid shortlistId, ShortlistReorderRequest request, CancellationToken cancellationToken)
    {
        var shortlist = (await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken)).EnsureActive();
        var items = await entries.ListTrackedInShortlistAsync(shortlist.Id, cancellationToken);
        foreach (var (entry, position) in items.OrderBy(entry => entry.DisplayOrder).Select((entry, position) => (entry, position)))
        {
            entry.Organize(null, null, ShortlistOrdering.PositionOf(request.Ids, entry.Id, position));
        }
        await entries.SaveChangesAsync(cancellationToken);
        return await reader.ReadAsync(shortlist, cancellationToken);
    }
}
