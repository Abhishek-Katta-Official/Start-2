using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class MemberShortlistService(
    IMemberShortlistRepository shortlists,
    IShortlistEntryRepository entries,
    IShortlistSettingsRepository settings,
    DefaultShortlistProvider defaults,
    ShortlistSummaryReader summaries,
    TimeProvider timeProvider) : IMemberShortlistService
{
    public async Task<IReadOnlyList<ShortlistSummaryResponse>> ListAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        await defaults.EnsureAsync(ownerUserId, ownerUserId, cancellationToken);
        await shortlists.SaveChangesAsync(cancellationToken);
        return await summaries.ListAsync(ownerUserId, cancellationToken);
    }

    public async Task<ShortlistSummaryResponse> CreateAsync(Guid ownerUserId, Guid actorUserId, ShortlistListRequest request, CancellationToken cancellationToken)
    {
        var owned = await shortlists.ListForOwnerAsync(ownerUserId, cancellationToken);
        ShortlistListRules.EnsureWithinListLimit(owned.Count(shortlist => shortlist.IsActive), (await settings.ReadCurrentAsync(cancellationToken)).MaxShortlists);
        var name = ShortlistListRules.EnsureUniqueName(owned, ShortlistListRules.NormalizeName(request.Name), null);
        var shortlist = shortlists.Add(MemberShortlist.Create(ownerUserId, name, request.Description, owned.Count, actorUserId, timeProvider.GetUtcNow()));
        await shortlists.SaveChangesAsync(cancellationToken);
        return shortlist.MapToSummary(0);
    }

    public async Task<ShortlistSummaryResponse> UpdateAsync(Guid ownerUserId, Guid shortlistId, ShortlistListRequest request, CancellationToken cancellationToken)
    {
        var shortlist = await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken);
        var name = ShortlistListRules.EnsureUniqueName(await shortlists.ListForOwnerAsync(ownerUserId, cancellationToken), ShortlistListRules.NormalizeName(request.Name), shortlist.Id);
        shortlist.Rename(name, request.Description, timeProvider.GetUtcNow());
        await shortlists.SaveChangesAsync(cancellationToken);
        return await summaries.ReadAsync(shortlist, cancellationToken);
    }

    public Task<ShortlistSummaryResponse> ArchiveAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken) =>
        ChangeAsync(ownerUserId, shortlistId, shortlist => shortlist.Archive(timeProvider.GetUtcNow()), cancellationToken);

    public Task<ShortlistSummaryResponse> RestoreAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken) =>
        ChangeAsync(ownerUserId, shortlistId, shortlist => shortlist.Restore(timeProvider.GetUtcNow()), cancellationToken);

    public async Task DeleteAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken)
    {
        var shortlist = await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken);
        shortlist.MarkDeleted(timeProvider.GetUtcNow());
        foreach (var entry in await entries.ListTrackedInShortlistAsync(shortlist.Id, cancellationToken))
        {
            entries.Remove(entry);
        }
        shortlists.Remove(shortlist);
        await shortlists.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ShortlistSummaryResponse>> ReorderAsync(Guid ownerUserId, ShortlistReorderRequest request, CancellationToken cancellationToken)
    {
        var owned = await shortlists.ListForOwnerAsync(ownerUserId, cancellationToken);
        foreach (var (shortlist, position) in owned.Select((shortlist, position) => (shortlist, position)))
        {
            shortlist.MoveTo(ShortlistOrdering.PositionOf(request.Ids, shortlist.Id, position));
        }
        await shortlists.SaveChangesAsync(cancellationToken);
        return await summaries.ListAsync(ownerUserId, cancellationToken);
    }

    private async Task<ShortlistSummaryResponse> ChangeAsync(Guid ownerUserId, Guid shortlistId, Action<MemberShortlist> change, CancellationToken cancellationToken)
    {
        var shortlist = await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken);
        change(shortlist);
        await shortlists.SaveChangesAsync(cancellationToken);
        return await summaries.ReadAsync(shortlist, cancellationToken);
    }
}
