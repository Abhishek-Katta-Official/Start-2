using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationLifecycleTests
{
    [Theory]
    [InlineData(UserNotificationStatus.Sent, NotificationDeliveryStatus.Delivered, NotificationDeliveryStatus.Submitted)]
    [InlineData(UserNotificationStatus.PartiallySent, NotificationDeliveryStatus.Delivered, NotificationDeliveryStatus.Failed)]
    [InlineData(UserNotificationStatus.Failed, NotificationDeliveryStatus.Failed, NotificationDeliveryStatus.Failed)]
    [InlineData(UserNotificationStatus.Sent, NotificationDeliveryStatus.Delivered, NotificationDeliveryStatus.Suppressed)]
    [InlineData(UserNotificationStatus.Suppressed, NotificationDeliveryStatus.Suppressed, NotificationDeliveryStatus.Suppressed)]
    [InlineData(UserNotificationStatus.Pending, NotificationDeliveryStatus.Delivered, NotificationDeliveryStatus.Queued)]
    public void Aggregate_CombinesDeliveryStates(UserNotificationStatus expected, NotificationDeliveryStatus first, NotificationDeliveryStatus second)
    {
        Assert.Equal(expected, NotificationLifecycle.Aggregate(UserNotificationStatus.Pending, [first, second]));
    }

    [Fact]
    public void Aggregate_WhileRetrying_StaysProcessing()
    {
        Assert.Equal(UserNotificationStatus.Processing, NotificationLifecycle.Aggregate(UserNotificationStatus.Processing, [NotificationDeliveryStatus.Queued]));
    }
}
