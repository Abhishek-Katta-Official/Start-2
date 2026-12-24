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

    public FakePreferenceRepository Preferences { get; } = new();

    public FakeUnitOfWork UnitOfWork { get; } = new();

    public FakeJobScheduler Scheduler { get; } = new();

    public NotificationOptions Options { get; } = new();

    public FixedTimeProvider Time { get; } = new(NotificationTestData.Now);

    public static NotificationIntakeFixture WithChannels(params string[] channels)
    {
        var fixture = new NotificationIntakeFixture();
        fixture.Options.Channels.Enabled = channels;
        return fixture;
    }

    public RecipientPreferenceReader CreatePreferenceReader() => new(Preferences, Microsoft.Extensions.Options.Options.Create(Options));

    public NotificationIntake CreateIntake()
    {
        var options = Microsoft.Extensions.Options.Options.Create(Options);
        var composer = new NotificationContentComposer(Templates, options);
        var contexts = new IntakeContextReader(CreatePreferenceReader(), new EnabledChannelReader(options));
        var recorder = new NotificationRecorder(contexts, new NotificationBuilder(new FakeNumberSequence(), composer, new DeliveryPlanner(Notifications)), Notifications, Outbox, Time);
        return new NotificationIntake(Inbox, recorder, new NotificationCommitter(Inbox, UnitOfWork, new NotificationWorkScheduler(Scheduler)), Time);
    }
}
