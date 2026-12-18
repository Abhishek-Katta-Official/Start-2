using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Tests.Fakes;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.Tests;

public sealed class NotificationIntakeFixture
{
    public FakeInboxRepository Inbox { get; } = new();

    public FakeUserNotificationRepository Notifications { get; } = new();

    public FakeOutboxRepository Outbox { get; } = new();

    public FakeUnitOfWork UnitOfWork { get; } = new();

    public FakeJobScheduler Scheduler { get; } = new();

    public NotificationOptions Options { get; } = new();

    public NotificationIntake CreateIntake()
    {
        var time = new FixedTimeProvider(NotificationTestData.Now);
        var builder = new NotificationBuilder(new FakeNumberSequence(), new EnabledChannelReader(Microsoft.Extensions.Options.Options.Create(Options)));
        var recorder = new NotificationRecorder(builder, Notifications, Outbox, time);
        var committer = new NotificationCommitter(Inbox, UnitOfWork, new NotificationWorkScheduler(Scheduler));
        return new NotificationIntake(Inbox, recorder, committer, time);
    }
}
