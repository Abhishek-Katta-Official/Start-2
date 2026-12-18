namespace Matrimony.Notification.Domain.Rules;

public static class NotificationOutcomeCodes
{
    public const string UnknownType = "notification.unknown_type";

    public const string InvalidDeepLink = "notification.invalid_deep_link";

    public const string PayloadTooLarge = "notification.payload_too_large";

    public const string Duplicate = "notification.duplicate";

    private static readonly HashSet<string> Rejections = [UnknownType, InvalidDeepLink, PayloadTooLarge];

    public static bool IsRejection(string code) => Rejections.Contains(code);
}
