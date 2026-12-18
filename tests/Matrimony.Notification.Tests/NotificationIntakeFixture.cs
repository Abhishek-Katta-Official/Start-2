using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Tests.Fakes;

namespace Matrimony.Notification.Tests;

public sealed class NotificationIntakeFixture
{
    public FakeInboxRepository Inbox { get; } = new();

    public FakeUserNotificationRepository Notifications { get; } = new();

    public FakeOutboxRepository Outbox { get; } = new();

    public FakeTemplateRepository Templates { get; } = new();

    public FakeUnitOfWork UnitOfWork { get; } = new();

    public FakeJobScheduler Scheduler { get; } = new();

    public NotificationOptions Options { get; } = new();

    public static NotificationIntakeFixture WithChannels(params string[] channels)
    {
        var fixture = new NotificationIntakeFixture();
        fixture.Options.Channels.Enabled = channels;
        return fixture;
    }

    public NotificationIntake CreateIntake()
    {
        var time = new FixedTimeProvider(NotificationTestData.Now);
        var options = Microsoft.Extensions.Options.Options.Create(Options);
        var composer = new NotificationContentComposer(Templates, new EnabledChannelReader(options), options);
        var recorder = new NotificationRecorder(new NotificationBuilder(new FakeNumberSequence(), composer), Notifications, Outbox, time);
        return new NotificationIntake(Inbox, recorder, new NotificationCommitter(Inbox, UnitOfWork, new NotificationWorkScheduler(Scheduler)), time);
    }
}
