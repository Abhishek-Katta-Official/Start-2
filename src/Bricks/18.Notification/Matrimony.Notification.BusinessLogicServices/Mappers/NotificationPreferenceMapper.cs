using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationPreferenceMapper
{
    private static readonly NotificationCategory[] DisplayOrder = [NotificationCategory.Security, NotificationCategory.Transactional, NotificationCategory.Service, NotificationCategory.Marketing];

    public static NotificationPreferencesResponse MapToResponse(this RecipientPreferences preferences, IReadOnlyList<DeliveryChannel> offeredChannels, QuietHoursWindow defaultQuietHours) =>
        new(
            preferences.Setting.Version,
            offeredChannels.Select(channel => channel.ToString()).ToList(),
            DisplayOrder.SelectMany(category => offeredChannels.Select(channel => preferences.MapToResponse(category, channel))).ToList(),
            preferences.Setting.ReadQuietHours().MapToResponse(),
            defaultQuietHours.MapToResponse());

    public static IReadOnlyList<PreferenceChoice> MapToChoices(this IEnumerable<NotificationPreferenceChange> changes, IReadOnlyList<DeliveryChannel> offeredChannels) =>
        changes
            .OfType<NotificationPreferenceChange>()
            .Select(change => new PreferenceChoice(NotificationTextParser.ParseCategory(change.Category), NotificationTextParser.ParseOfferedChannel(change.Channel, offeredChannels), change.IsEnabled))
            .GroupBy(choice => (choice.Category, choice.Channel))
            .Select(group => group.Last())
            .ToList();

    private static NotificationPreferenceResponse MapToResponse(this RecipientPreferences preferences, NotificationCategory category, DeliveryChannel channel) =>
        new(
            category.ToString(),
            channel.ToString(),
            preferences.IsEnabled(category, channel),
            PreferenceRules.IsLocked(category, channel),
            PreferenceRules.IsOnByDefault(category, channel),
            ConsentRequirement.FindPurpose(category, channel) is not null);
}
