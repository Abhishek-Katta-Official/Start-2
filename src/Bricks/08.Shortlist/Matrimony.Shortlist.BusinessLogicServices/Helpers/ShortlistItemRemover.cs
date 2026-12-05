using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistItemRemover(
    IShortlistEntryRepository entries,
    IShortlistNoteRepository notes,
    IShortlistItemTagRepository itemTags,
    IShortlistReminderRepository reminders,
    ShortlistJournal journal,
    TimeProvider timeProvider)
{
    public async Task RemoveAsync(IReadOnlyList<ShortlistEntry> removed, Guid actorUserId, CancellationToken cancellationToken)
    {
        var ids = removed.Select(entry => entry.Id).ToList();
        await CancelRemindersAsync(ids, cancellationToken);
        await DetachAsync(ids, cancellationToken);
        removed.ToList().ForEach(entry => Forget(entry, actorUserId));
    }

    private void Forget(ShortlistEntry entry, Guid actorUserId)
    {
        entries.Remove(entry);
        journal.RecordEntry(entry, actorUserId, ShortlistActivityAction.CandidateRemoved);
    }

    private async Task CancelRemindersAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken)
    {
        foreach (var reminder in await reminders.ListOpenTrackedForEntriesAsync(entryIds, cancellationToken))
        {
            reminder.Cancel(timeProvider.GetUtcNow());
        }
    }

    private async Task DetachAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken)
    {
        (await notes.ListTrackedForEntriesAsync(entryIds, cancellationToken)).ToList().ForEach(notes.Remove);
        (await itemTags.ListTrackedForEntriesAsync(entryIds, cancellationToken)).ToList().ForEach(itemTags.Remove);
    }
}
