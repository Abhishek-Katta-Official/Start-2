using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestReminder : AuditableEntity
{
    private InterestReminder()
    {
    }

    public Guid InterestRequestId { get; private set; }

    public InterestReminderType ReminderType { get; private set; }

    public DateTimeOffset ScheduledOn { get; private set; }

    public DateTimeOffset? SentOn { get; private set; }

    public InterestReminderStatus Status { get; private set; }

    public int AttemptCount { get; private set; }

    public static InterestReminder SendNow(Guid interestRequestId, InterestReminderType type, DateTimeOffset now) =>
        new() { InterestRequestId = interestRequestId, ReminderType = type, ScheduledOn = now, SentOn = now, Status = InterestReminderStatus.Sent, AttemptCount = 1 };
}
