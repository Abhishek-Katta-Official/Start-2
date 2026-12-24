using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public static class PreferenceTestData
{
    public static NotificationPreference Choice(NotificationCategory category, DeliveryChannel channel, bool isEnabled) =>
        NotificationPreference.Create(NotificationTestData.RecipientUserId, category, channel, isEnabled);

    public static DeliveryPlan PlanAt(DateTimeOffset now) => new(new NotificationOptions().MapToDefaultQuietHours(), false, now);

    public static RecipientPreferences With(params NotificationPreference[] choices) =>
        new(NotificationRecipientSetting.CreateDefault(NotificationTestData.RecipientUserId, new NotificationOptions().MapToDefaultQuietHours()), choices);
}
