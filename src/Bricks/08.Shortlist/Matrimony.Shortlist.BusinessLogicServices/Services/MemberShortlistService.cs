using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class MemberShortlistService(
    IMemberShortlistRepository shortlists,
    IShortlistEntryRepository entries,
    IShortlistReminderRepository reminders,
    IShortlistSettingsRepository settings,
    DefaultShortlistProvider defaults,
    ShortlistSummaryReader summaries,
    ShortlistItemRemover remover,
    ShortlistJournal journal,
    ShortlistCommitter committer,
    TimeProvider timeProvider) : IMemberShortlistService
{
    public async Task<IReadOnlyList<ShortlistSummaryResponse>> ListAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        await defaults.EnsureAsync(ownerUserId, ownerUserId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await summaries.ListAsync(ownerUserId, cancellationToken);
    }

    public async Task<ShortlistSummaryResponse> FindAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken) =>
        await summaries.ReadAsync(await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken), cancellationToken);

    public async Task<ShortlistSummaryResponse> CreateAsync(Guid ownerUserId, Guid actorUserId, ShortlistListRequest request, CancellationToken cancellationToken)
    {
        var owned = await shortlists.ListForOwnerAsync(ownerUserId, cancellationToken);
        ShortlistListRules.EnsureWithinListLimit(owned.Count(shortlist => shortlist.IsActive), (await settings.ReadCurrentAsync(cancellationToken)).MaxShortlists);
        var name = ShortlistListRules.EnsureUniqueName(owned, ShortlistListRules.NormalizeName(request.Name), null);
        var shortlist = shortlists.Add(MemberShortlist.Create(ownerUserId, name, request.Description, owned.Count, actorUserId, timeProvider.GetUtcNow()));
        journal.RecordShortlist(shortlist, actorUserId, ShortlistActivityAction.ShortlistCreated);
        return await committer.CommitAsync(() => shortlist.MapToSummary(0), cancellationToken);
    }

    public async Task<ShortlistSummaryResponse> UpdateAsync(Guid ownerUserId, Guid shortlistId, ShortlistListRequest request, CancellationToken cancellationToken)
    {
        var shortlist = await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken);
        var name = ShortlistListRules.EnsureUniqueName(await shortlists.ListForOwnerAsync(ownerUserId, cancellationToken), ShortlistListRules.NormalizeName(request.Name), shortlist.Id);
        shortlist.Rename(name, request.Description, timeProvider.GetUtcNow());
        journal.RecordShortlist(shortlist, ownerUserId, ShortlistActivityAction.ShortlistUpdated);
        await committer.CommitAsync(cancellationToken);
        return await summaries.ReadAsync(shortlist, cancellationToken);
    }

    public Task<ShortlistSummaryResponse> ArchiveAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken) =>
        ChangeAsync(ownerUserId, shortlistId, ShortlistActivityAction.ShortlistArchived, ArchiveAsync, cancellationToken);

    public Task<ShortlistSummaryResponse> RestoreAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken) =>
        ChangeAsync(ownerUserId, shortlistId, ShortlistActivityAction.ShortlistRestored, RestoreAsync, cancellationToken);

    public async Task DeleteAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken)
    {
        var shortlist = await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken);
        shortlist.MarkDeleted(timeProvider.GetUtcNow());
        await remover.RemoveAsync(await entries.ListTrackedInShortlistAsync(shortlist.Id, cancellationToken), ownerUserId, cancellationToken);
        journal.RecordShortlist(shortlist, ownerUserId, ShortlistActivityAction.ShortlistDeleted);
        shortlists.Remove(shortlist);
        await committer.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ShortlistSummaryResponse>> ReorderAsync(Guid ownerUserId, ShortlistReorderRequest request, CancellationToken cancellationToken)
    {
        var owned = await shortlists.ListForOwnerAsync(ownerUserId, cancellationToken);
        foreach (var (shortlist, position) in owned.Select((shortlist, position) => (shortlist, position)))
        {
            shortlist.MoveTo(ShortlistOrdering.PositionOf(request.Ids, shortlist.Id, position));
        }
        await committer.CommitAsync(cancellationToken);
        return await summaries.ListAsync(ownerUserId, cancellationToken);
    }

    private async Task ArchiveAsync(MemberShortlist shortlist, CancellationToken cancellationToken)
    {
        shortlist.Archive(timeProvider.GetUtcNow());
        foreach (var reminder in await reminders.ListOpenTrackedForShortlistAsync(shortlist.Id, cancellationToken))
        {
            reminder.Cancel(timeProvider.GetUtcNow());
        }
    }

    private Task RestoreAsync(MemberShortlist shortlist, CancellationToken cancellationToken)
    {
        shortlist.Restore(timeProvider.GetUtcNow());
        return Task.CompletedTask;
    }

    private async Task<ShortlistSummaryResponse> ChangeAsync(Guid ownerUserId, Guid shortlistId, ShortlistActivityAction action, Func<MemberShortlist, CancellationToken, Task> change, CancellationToken cancellationToken)
    {
        var shortlist = await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken);
        await change(shortlist, cancellationToken);
        journal.RecordShortlist(shortlist, ownerUserId, action);
        await committer.CommitAsync(cancellationToken);
        return await summaries.ReadAsync(shortlist, cancellationToken);
    }
}
