using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Values;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistItemAdder(
    IMemberShortlistRepository shortlists,
    IShortlistEntryRepository entries,
    ShortlistCapacityGuard capacity,
    ShortlistItemReader reader,
    ShortlistJournal journal,
    ShortlistCommitter committer,
    TimeProvider timeProvider)
{
    public async Task<ShortlistItemResponse> AddAsync(Guid ownerUserId, Guid actorUserId, Guid shortlistId, ShortlistItemRequest request, CancellationToken cancellationToken)
    {
        var shortlist = (await shortlists.RequireOwnedAsync(ownerUserId, shortlistId, cancellationToken)).EnsureActive();
        var draft = request.MapToDraft();
        var existing = await entries.FindInShortlistAsync(shortlist.Id, draft.CandidateUserId, cancellationToken);
        return await reader.ReadItemAsync(existing ?? await AddNewAsync(shortlist, actorUserId, draft, cancellationToken), existing is not null, cancellationToken);
    }

    public async Task<ShortlistEntry> AddNewAsync(MemberShortlist shortlist, Guid actorUserId, ShortlistEntryDraft draft, CancellationToken cancellationToken)
    {
        await capacity.EnsureCanAddAsync(shortlist, draft.CandidateUserId, cancellationToken);
        var entry = entries.Add(ShortlistEntry.Create(shortlist, draft, actorUserId, await entries.CountInShortlistAsync(shortlist.Id, cancellationToken), timeProvider.GetUtcNow()));
        shortlist.Touch(timeProvider.GetUtcNow());
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.CandidateAdded, entry.Source.ToString());
        await committer.CommitAsync(cancellationToken);
        return entry;
    }
}
