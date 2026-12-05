using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistMaintenanceService(
    IMemberShortlistRepository shortlists,
    IShortlistEntryRepository entries,
    IShortlistTagRepository tags,
    IShortlistReminderRepository reminders,
    ShortlistItemRemover remover,
    ShortlistJournal journal,
    ShortlistCommitter committer,
    TimeProvider timeProvider) : IShortlistMaintenanceService
{
    public const int ReminderBatchSize = 100;

    public async Task<int> SendDueRemindersAsync(CancellationToken cancellationToken)
    {
        var due = await reminders.ListDueAsync(timeProvider.GetUtcNow(), ReminderBatchSize, cancellationToken);
        due.ToList().ForEach(MarkDue);
        await committer.CommitAsync(cancellationToken);
        return due.Count;
    }

    public async Task ForgetMemberAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        await remover.RemoveAsync(await entries.ListTrackedInvolvingAsync(memberUserId, cancellationToken), ShortlistJournal.SystemActorUserId, cancellationToken);
        (await shortlists.ListForOwnerAsync(memberUserId, cancellationToken)).ToList().ForEach(shortlists.Remove);
        (await tags.ListForOwnerAsync(memberUserId, cancellationToken)).ToList().ForEach(tags.Remove);
        await committer.CommitAsync(cancellationToken);
    }

    private void MarkDue(ShortlistReminder reminder)
    {
        reminder.MarkSent(timeProvider.GetUtcNow());
        journal.Record(new ShortlistActivityRecord(reminder.ShortlistId, reminder.ShortlistEntryId, reminder.OwnerUserId, ShortlistJournal.SystemActorUserId, ShortlistActivityAction.ReminderSent));
    }
}
