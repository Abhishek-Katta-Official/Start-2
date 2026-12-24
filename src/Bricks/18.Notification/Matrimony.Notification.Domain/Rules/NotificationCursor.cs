using System.Globalization;
using Matrimony.Notification.Domain.Entities;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Rules;

public sealed record NotificationCursor(DateTimeOffset LastOccurredOn, Guid NotificationId)
{
    private const char Separator = '-';

    public static NotificationCursor After(UserNotification notification) => new(notification.LastOccurredOn, notification.Id);

    public static NotificationCursor? Parse(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : TryParse(value.Split(Separator)) ?? throw new BusinessRuleException(NotificationErrorCodes.InvalidCursor, "Reload the list to continue.");

    public string Format() => string.Create(CultureInfo.InvariantCulture, $"{LastOccurredOn.UtcTicks}{Separator}{NotificationId:N}");

    private static NotificationCursor? TryParse(string[] parts) =>
        parts.Length == 2
        && long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var ticks)
        && ticks <= DateTimeOffset.MaxValue.UtcTicks
        && Guid.TryParseExact(parts[1], "N", out var notificationId)
            ? new NotificationCursor(new DateTimeOffset(ticks, TimeSpan.Zero), notificationId)
            : null;
}
