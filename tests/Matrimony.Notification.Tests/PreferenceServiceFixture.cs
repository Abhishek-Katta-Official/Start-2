using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Services;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.Tests.Fakes;

namespace Matrimony.Notification.Tests;

public sealed class PreferenceServiceFixture
{
    public NotificationIntakeFixture Intake { get; } = NotificationIntakeFixture.WithChannels("InApp", "Email", "Sms");

    public NotificationPreferenceService CreateService()
    {
        var channels = new EnabledChannelReader(Microsoft.Extensions.Options.Options.Create(Intake.Options));
        var reader = Intake.CreatePreferenceReader();
        var changer = new PreferenceChanger(Intake.Preferences, reader, new PreferenceChoiceWriter(Intake.Preferences, channels), Intake.Outbox, new FixedTimeProvider(NotificationTestData.Now));
        return new NotificationPreferenceService(reader, changer, new PreferenceCommitter(Intake.UnitOfWork, new NotificationWorkScheduler(Intake.Scheduler)), channels, Microsoft.Extensions.Options.Options.Create(Intake.Options));
    }

    public static UpdateNotificationPreferencesRequest Change(int expectedVersion, string category, string channel, bool isEnabled) =>
        new(expectedVersion, [new NotificationPreferenceChange(category, channel, isEnabled)]);
}
