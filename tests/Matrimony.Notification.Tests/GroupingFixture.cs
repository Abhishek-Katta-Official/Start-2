using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Tests;

public sealed class GroupingFixture
{
    public GroupingFixture()
    {
        Worker.Intake.Templates.Templates.Add(TemplateTestData.Published("interest.received", DeliveryChannel.Push));
        Worker.Intake.Templates.Templates.Add(TemplateTestData.Published("chat.message_received", DeliveryChannel.Push));
        Worker.Intake.Templates.Templates.Add(TemplateTestData.PublishedGroup("interest.received", DeliveryChannel.Push));
        Worker.Intake.Templates.Templates.Add(TemplateTestData.PublishedGroup("chat.message_received", DeliveryChannel.Push));
    }

    public DeliveryWorkerFixture Worker { get; } = new();

    public IReadOnlyList<UserNotification> Notifications => Worker.Intake.Notifications.Notifications;

    public Task<NotificationInboxEntry> ReceiveAsync(NotificationRequest request) =>
        Worker.Intake.CreateIntake().ReceiveAsync(Guid.NewGuid(), request, CancellationToken.None);

    public async Task ReceiveAndSendAsync(int times, Func<NotificationRequest> create)
    {
        foreach (var _ in Enumerable.Range(0, times))
        {
            await ReceiveAsync(create());
            await Worker.CreateWorker().RunAsync(CancellationToken.None);
        }
    }
}
