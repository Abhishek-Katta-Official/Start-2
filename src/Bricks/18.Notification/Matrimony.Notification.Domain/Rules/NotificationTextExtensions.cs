namespace Matrimony.Notification.Domain.Rules;

public static class NotificationTextExtensions
{
    public static string LimitTo(this string value, int maximumLength) => value.Length <= maximumLength ? value : value[..maximumLength];
}
