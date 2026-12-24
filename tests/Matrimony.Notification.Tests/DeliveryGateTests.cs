using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Microsoft.Extensions.Logging.Abstractions;

namespace Matrimony.Notification.Tests;

public sealed class DeliveryGateTests
{
    [Theory]
    [InlineData(true, false, true)]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    public async Task ConsentGate_OpensMarketingOnlyWithAReadableActiveConsent(bool hasConsent, bool throws, bool expected)
    {
        var fixture = new DeliveryWorkerFixture();
        fixture.Consents.Throws = throws;
        if (hasConsent) fixture.Consents.ActivePurposes.Add("MARKETING_EMAIL");

        Assert.Equal(expected, await new ConsentGate(fixture.Consents, NullLogger<ConsentGate>.Instance).IsOpenAsync(NotificationTestData.RecipientUserId, NotificationCategory.Marketing, DeliveryChannel.Email, CancellationToken.None));
    }

    [Fact]
    public async Task Worker_ChannelTurnedOffBeforeTheSend_IsSuppressedAndNotSent()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        fixture.Intake.Preferences.Add(PreferenceTestData.Choice(NotificationCategory.Service, DeliveryChannel.Push, false));

        await fixture.CreateWorker().RunAsync(CancellationToken.None);

        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.Equal((NotificationDeliveryStatus.Suppressed, DeliveryFailureCodes.PreferenceOff), (fixture.PushDelivery.Status, fixture.PushDelivery.FailureCode));
        Assert.Equal(UserNotificationStatus.Sent, fixture.Intake.Notifications.Notifications.Single().Status);
    }

    [Fact]
    public async Task Intake_ServiceTurnedOffInApp_IsNotShownInTheCentre()
    {
        var fixture = new NotificationIntakeFixture();
        fixture.Preferences.Add(PreferenceTestData.Choice(NotificationCategory.Service, DeliveryChannel.InApp, false));

        await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);

        var notification = Assert.Single(fixture.Notifications.Notifications);
        Assert.Equal((false, UserNotificationStatus.Suppressed), (notification.IsInApp, notification.Status));
    }
}
