using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public static class NotificationTextParser
{
    public static NotificationCategory ParseCategory(string? value) =>
        TryParseName<NotificationCategory>(value) ?? throw new BusinessRuleException(NotificationErrorCodes.InvalidCategory, "Choose a known notification category.");

    public static DeliveryChannel ParseOfferedChannel(string? value, IReadOnlyList<DeliveryChannel> offeredChannels) =>
        TryParseName<DeliveryChannel>(value) is { } channel && offeredChannels.Contains(channel)
            ? channel
            : throw new BusinessRuleException(NotificationErrorCodes.InvalidChannel, "This notification channel is not available.");

    private static TEnum? TryParseName<TEnum>(string? value)
        where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>().Where(item => string.Equals(item.ToString(), value, StringComparison.OrdinalIgnoreCase)).Select(item => (TEnum?)item).FirstOrDefault();
}
