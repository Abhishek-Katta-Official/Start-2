using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class GroupPolicy
{
    public static string? FindGroupKey(NotificationTypeDefinition definition, string? requestedKey) =>
        definition.GroupPolicy == NotificationGroupPolicy.MergeUnread && requestedKey is { Length: > 0 and <= UserNotification.MaximumGroupKeyLength } ? requestedKey : null;
}
