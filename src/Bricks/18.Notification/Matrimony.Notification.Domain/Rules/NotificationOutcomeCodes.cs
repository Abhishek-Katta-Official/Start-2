namespace Matrimony.Notification.Domain.Rules;

public static class NotificationOutcomeCodes
{
    public const string UnknownType = "notification.unknown_type";

    public const string InvalidDeepLink = "notification.invalid_deep_link";

    public const string PayloadTooLarge = "notification.payload_too_large";

    public const string UnknownVariable = "notification.unknown_variable";

    public const string Duplicate = "notification.duplicate";

    public const string TemplateNotPublished = "notification.template_not_published";

    public const string TemplateImmutable = "notification.template_immutable";

    public const string ConcurrentChange = "notification.concurrent_change";

    private static readonly HashSet<string> Rejections = [UnknownType, InvalidDeepLink, PayloadTooLarge, UnknownVariable];

    public static bool IsRejection(string code) => Rejections.Contains(code);
}
