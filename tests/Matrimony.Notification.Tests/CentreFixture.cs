using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Services;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Tests.Fakes;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.Logging.Abstractions;

namespace Matrimony.Notification.Tests;

public sealed class CentreFixture
{
    public NotificationIntakeFixture Intake { get; } = new();

    public FakeRealtimePublisher Realtime { get; } = new();

    public FakeEventBus EventBus { get; } = new();

    public IReadOnlyList<UserNotification> Notifications => Intake.Notifications.Notifications;

    public NotificationCentreService CreateService() =>
        new(Intake.Notifications, new NotificationReadMarker(Intake.Notifications, Intake.Outbox, Intake.UnitOfWork, new NotificationWorkScheduler(Intake.Scheduler), Intake.Time));

    public NotificationOutboxDispatcher CreateDispatcher() =>
        new(Intake.Outbox, Intake.UnitOfWork, EventBus, new NotificationRealtimeRelay(Intake.Notifications, Realtime, NullLogger<NotificationRealtimeRelay>.Instance), Intake.Time);

    public async Task<CentreFixture> WithAsync(params NotificationRequest[] requests)
    {
        foreach (var request in requests)
        {
            await Intake.CreateIntake().ReceiveAsync(Guid.NewGuid(), request, CancellationToken.None);
            Intake.Time.Now = Intake.Time.Now.AddMinutes(1);
        }

        return this;
    }
}
