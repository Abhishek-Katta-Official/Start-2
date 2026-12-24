using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationDeliveryTests
{
    private static readonly DateTimeOffset Now = NotificationTestData.Now;

    [Fact]
    public void TryLease_IsRefusedUntilTheLeaseExpires()
    {
        var delivery = Queued();
        Assert.True(delivery.TryLease(Now, TimeSpan.FromMinutes(2)));
        Assert.False(delivery.TryLease(Now.AddMinutes(1), TimeSpan.FromMinutes(2)));
        Assert.True(delivery.TryLease(Now.AddMinutes(2), TimeSpan.FromMinutes(2)));
    }

    [Fact]
    public void TryLease_IsRefusedBeforeTheNextAttempt()
    {
        var delivery = Queued();
        delivery.RecordAttempt(DeliveryAttemptResult.Unavailable, Now, TimeSpan.FromSeconds(45));
        Assert.False(delivery.TryLease(Now.AddSeconds(44), TimeSpan.FromMinutes(2)));
        Assert.True(delivery.TryLease(Now.AddSeconds(45), TimeSpan.FromMinutes(2)));
    }

    [Fact]
    public void RecordAttempt_Permanent_FailsEvenWithRetriesLeft()
    {
        var delivery = Queued();
        delivery.RecordAttempt(new DeliveryAttemptResult(false, "test", null, DeliveryFailureKind.Permanent, DeliveryFailureCodes.InvalidRecipient), Now, TimeSpan.FromSeconds(30));
        Assert.Equal((NotificationDeliveryStatus.Failed, DeliveryFailureCodes.InvalidRecipient, (DateTimeOffset?)null), (delivery.Status, delivery.FailureCode, delivery.NextAttemptOn));
        Assert.False(delivery.TryLease(Now.AddHours(1), TimeSpan.FromMinutes(2)));
    }

    [Fact]
    public void RecordAttempt_TransientWithoutRetriesLeft_DeadLetters()
    {
        var delivery = Queued();
        delivery.RecordAttempt(DeliveryAttemptResult.Unavailable, Now, null);
        Assert.Equal((NotificationDeliveryStatus.Failed, DeliveryFailureCodes.MaxAttempts, DeliveryFailureKind.Transient), (delivery.Status, delivery.FailureCode, delivery.FailureKind));
    }

    [Fact]
    public void RecordAttempt_Accepted_IsSubmittedNotDelivered()
    {
        var delivery = Queued();
        delivery.RecordAttempt(new DeliveryAttemptResult(true, "test", "ref-1", DeliveryFailureKind.None, null), Now, TimeSpan.FromSeconds(30));
        Assert.Equal((NotificationDeliveryStatus.Submitted, "ref-1", (DateTimeOffset?)null, (DateTimeOffset?)null), (delivery.Status, delivery.ProviderMessageReference, delivery.DeliveredOn, delivery.LeaseExpiresOn));
    }

    private static NotificationDelivery Queued() =>
        NotificationDelivery.Create(Notification(), new ComposedDelivery(DeliveryChannel.Email, new ComposedContent("interest.received", 1, "Subject", "Body"), null), PreferenceTestData.PlanAt(Now));

    private static UserNotification Notification() =>
        UserNotification.Create("NTF-000001", NotificationTestData.InterestReceived(), NotificationTypeCatalogue.Find("interest.received")!, "{}", new ComposedContent("interest.received", 1, "Subject", "Body"), Now);
}
