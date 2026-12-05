using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistItemService(
    IMemberShortlistRepository shortlists,
    IShortlistEntryRepository entries,
    IShortlistActivityRepository activities,
    ShortlistItemAdder adder,
    ShortlistItemReader reader,
    ShortlistItemLoader loader,
    ShortlistItemRemover remover,
    ShortlistJournal journal,
    ShortlistCommitter committer,
    TimeProvider timeProvider) : IShortlistItemService
{
    public async Task<ShortlistItemsResponse> ListAsync(Guid ownerUserId, Guid shortlistId, ShortlistItemQuery? query, CancellationToken cancellationToken) =>
        await reader.ReadAsync(await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken), query, cancellationToken);

    public async Task<ShortlistItemResponse> FindAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken) =>
        await reader.ReadItemAsync(await loader.RequireAsync(ownerUserId, itemId, cancellationToken), false, cancellationToken);

    public Task<ShortlistItemResponse> AddAsync(Guid ownerUserId, Guid actorUserId, Guid shortlistId, ShortlistItemRequest request, CancellationToken cancellationToken) =>
        adder.AddAsync(ownerUserId, actorUserId, shortlistId, request, cancellationToken);

    public async Task<ShortlistItemResponse> UpdateAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, ShortlistItemUpdateRequest request, CancellationToken cancellationToken)
    {
        var entry = await loader.RequireEditableAsync(ownerUserId, itemId, cancellationToken);
        var changes = entry.Organize(actorUserId, ShortlistValueParser.ParseOptional<ShortlistPriority>(request.Priority), ShortlistValueParser.ParseOptional<ShortlistReviewStatus>(request.ReviewStatus), request.DisplayOrder);
        journal.RecordEntryChanges(entry, changes);
        await committer.CommitAsync(cancellationToken);
        return await reader.ReadItemAsync(entry, false, cancellationToken);
    }

    public async Task RemoveAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, CancellationToken cancellationToken)
    {
        if (await entries.FindAsync(itemId, cancellationToken) is not { } entry || entry.OwnerUserId != ownerUserId) return;
        (await shortlists.RequireOwnedAsync(ownerUserId, entry.ShortlistId, cancellationToken)).EnsureActive().Touch(timeProvider.GetUtcNow());
        await remover.RemoveAsync([entry], actorUserId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
    }

    public async Task<ShortlistItemsResponse> ReorderAsync(Guid ownerUserId, Guid shortlistId, ShortlistReorderRequest request, CancellationToken cancellationToken)
    {
        var shortlist = (await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken)).EnsureActive();
        var items = await entries.ListTrackedInShortlistAsync(shortlist.Id, cancellationToken);
        foreach (var (entry, position) in items.OrderBy(entry => entry.DisplayOrder).Select((entry, position) => (entry, position)))
        {
            entry.MoveTo(ShortlistOrdering.PositionOf(request.Ids, entry.Id, position));
        }
        await committer.CommitAsync(cancellationToken);
        return await reader.ReadAsync(shortlist, null, cancellationToken);
    }

    public async Task<IReadOnlyList<ShortlistActivityResponse>> ListActivityAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken)
    {
        var entry = await loader.RequireAsync(ownerUserId, itemId, cancellationToken);
        return (await activities.ListForEntryAsync(entry.Id, cancellationToken)).Select(activity => activity.MapToResponse()).ToList();
    }
}
