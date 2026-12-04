using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Values;
using Matrimony.Shortlist.DTOs.Requests;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistAdder(
    IShortlistEntryRepository entries,
    DefaultShortlistProvider defaults,
    ShortlistCapacityGuard capacity,
    TimeProvider timeProvider)
{
    public async Task AddOrUpdateNoteAsync(Guid ownerUserId, Guid actorUserId, ShortlistEntryRequest request, CancellationToken cancellationToken)
    {
        var shortlist = await defaults.EnsureAsync(ownerUserId, actorUserId, cancellationToken);
        var existing = await entries.FindInShortlistAsync(shortlist.Id, request.CandidateUserId, cancellationToken);
        existing?.ChangeNote(request.Note);
        if (existing is null)
        {
            await AddNewAsync(shortlist, actorUserId, new ShortlistEntryDraft(request.CandidateUserId, request.Note), cancellationToken);
        }
        await entries.SaveChangesAsync(cancellationToken);
    }

    private async Task AddNewAsync(MemberShortlist shortlist, Guid actorUserId, ShortlistEntryDraft draft, CancellationToken cancellationToken)
    {
        await capacity.EnsureCanAddAsync(shortlist, draft.CandidateUserId, cancellationToken);
        entries.Add(ShortlistEntry.Create(shortlist, draft, actorUserId, await entries.CountInShortlistAsync(shortlist.Id, cancellationToken), timeProvider.GetUtcNow()));
        shortlist.Touch(timeProvider.GetUtcNow());
    }
}
