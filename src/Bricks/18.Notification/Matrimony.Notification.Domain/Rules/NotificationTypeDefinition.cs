using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public sealed record NotificationTypeDefinition(
    string Code,
    NotificationCategory Category,
    NotificationPriority Priority,
    IReadOnlyList<DeliveryChannel> DefaultChannels,
    IReadOnlyList<string> AllowedVariables,
    IReadOnlyList<string> DeepLinkPatterns,
    NotificationGroupPolicy GroupPolicy = NotificationGroupPolicy.None,
    ExternalSendCap? ExternalCap = null)
{
    public string GroupedTemplateCode => $"{Code}.grouped";
}
