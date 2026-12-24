using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Services;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Matrimony.Notification.Tests;

public sealed class DeliveryWorkerFixture
{
    public NotificationIntakeFixture Intake { get; } = NotificationIntakeFixture.WithChannels("InApp", "Push");

    public DeliveryWorkerFixture() => Deliveries = new FakeDeliveryRepository(Intake.Notifications);

    public FakeDispatcher Dispatcher { get; } = new();

    public FakeDeliveryRepository Deliveries { get; }

    public FakeConsentReader Consents { get; } = new();

    public FixedTimeProvider Time => Intake.Time;

    public NotificationDelivery PushDelivery => Intake.Notifications.Notifications.Single().Deliveries.Single(delivery => delivery.Channel == DeliveryChannel.Push);

    public async Task<DeliveryWorkerFixture> WithQueuedPushAsync()
    {
        Intake.Templates.Templates.Add(TemplateTestData.Published("interest.received", DeliveryChannel.Push));
        await Intake.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        return this;
    }

    public DeliveryGate CreateGate() => new(Intake.CreatePreferenceReader(), new ConsentGate(Consents, NullLogger<ConsentGate>.Instance), Time);

    public NotificationDeliveryWorker CreateWorker()
    {
        var options = Microsoft.Extensions.Options.Options.Create(Intake.Options);
        var committer = new NotificationAttemptCommitter(Intake.UnitOfWork, new NotificationWorkScheduler(Intake.Scheduler));
        var recorder = new DeliveryAttemptRecorder(Deliveries, committer, Intake.Outbox, new FixedJitterSource(1d), options, Time, NullLogger<DeliveryAttemptRecorder>.Instance);
        var processor = new NotificationDeliveryProcessor(new DeliveryLeaseClaimer(Deliveries, committer, options, Time), new DeliveryAttempter(CreateGate(), new DeliverySender(Dispatcher, options)), recorder);
        return new NotificationDeliveryWorker(Deliveries, CreateScopes(processor), Time, NullLogger<NotificationDeliveryWorker>.Instance);
    }

    private static IServiceScopeFactory CreateScopes(NotificationDeliveryProcessor processor) =>
        new ServiceCollection().AddSingleton(processor).BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
}
