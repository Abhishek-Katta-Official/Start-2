using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Values;
using Matrimony.Shortlist.DTOs.Requests;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistAdder(
    IShortlistEntryRepository entries,
    DefaultShortlistProvider defaults,
    ShortlistItemAdder adder,
    ShortlistCommitter committer)
{
    public async Task AddOrUpdateNoteAsync(Guid ownerUserId, Guid actorUserId, ShortlistEntryRequest request, CancellationToken cancellationToken)
    {
        var shortlist = await defaults.EnsureAsync(ownerUserId, actorUserId, cancellationToken);
        var existing = await entries.FindInShortlistAsync(shortlist.Id, request.CandidateUserId, cancellationToken);
        existing?.ChangeNote(request.Note);
        await (existing is null
            ? adder.AddNewAsync(shortlist, actorUserId, new ShortlistEntryDraft(request.CandidateUserId, request.Note), cancellationToken)
            : committer.CommitAsync(cancellationToken));
    }
}
