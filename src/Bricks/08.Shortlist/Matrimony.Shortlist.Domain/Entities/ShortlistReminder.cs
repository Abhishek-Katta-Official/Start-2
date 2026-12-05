using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistReminder : AuditableEntity
{
    private ShortlistReminder()
    {
    }

    public Guid ShortlistEntryId { get; private set; }

    public Guid ShortlistId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public ShortlistReminderType ReminderType { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public DateTimeOffset RemindAtUtc { get; private set; }

    public string TimeZoneId { get; private set; } = ShortlistReminderRules.DefaultTimeZoneId;

    public ShortlistReminderStatus Status { get; private set; }

    public DateTimeOffset? SentOn { get; private set; }

    public DateTimeOffset? ClosedOn { get; private set; }

    public bool IsOpen => Status is ShortlistReminderStatus.Scheduled or ShortlistReminderStatus.Sent;

    public static ShortlistReminder Schedule(ShortlistEntry entry, Guid actorUserId, ShortlistReminderDraft draft, DateTimeOffset now)
    {
        var reminder = new ShortlistReminder { ShortlistEntryId = entry.Id, ShortlistId = entry.ShortlistId, OwnerUserId = entry.OwnerUserId, CreatedByUserId = actorUserId };
        reminder.Apply(draft, now);
        return reminder;
    }

    public void Reschedule(ShortlistReminderDraft draft, DateTimeOffset now)
    {
        ShortlistReminderRules.EnsureStatus(this, ShortlistReminderStatus.Scheduled, ShortlistReminderStatus.Sent);
        Apply(draft, now);
    }

    public void MarkSent(DateTimeOffset now)
    {
        ShortlistReminderRules.EnsureStatus(this, ShortlistReminderStatus.Scheduled);
        (Status, SentOn) = (ShortlistReminderStatus.Sent, now);
    }

    public void Complete(DateTimeOffset now) => Close(ShortlistReminderStatus.Completed, now);

    public void Dismiss(DateTimeOffset now) => Close(ShortlistReminderStatus.Dismissed, now);

    public void Cancel(DateTimeOffset now) => Close(ShortlistReminderStatus.Cancelled, now);

    private void Close(ShortlistReminderStatus status, DateTimeOffset now)
    {
        ShortlistReminderRules.EnsureStatus(this, ShortlistReminderStatus.Scheduled, ShortlistReminderStatus.Sent);
        (Status, ClosedOn) = (status, now);
    }

    private void Apply(ShortlistReminderDraft draft, DateTimeOffset now)
    {
        ReminderType = draft.ReminderType;
        Title = ShortlistReminderRules.NormalizeTitle(draft.Title);
        Description = ShortlistReminderRules.NormalizeDescription(draft.Description);
        RemindAtUtc = ShortlistReminderRules.EnsureInFuture(draft.RemindAt, now).ToUniversalTime();
        TimeZoneId = ShortlistReminderRules.NormalizeTimeZone(draft.TimeZoneId);
        (Status, SentOn) = (ShortlistReminderStatus.Scheduled, null);
    }
}
