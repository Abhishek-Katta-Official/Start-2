using Matrimony.Notification.Domain.Entities;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Domain.Rules;

public static class NotificationRequestRules
{
    public static NotificationTypeDefinition EnsureAcceptable(NotificationRequest request, string payloadJson)
    {
        var definition = NotificationTypeCatalogue.Find(request.TypeCode) ?? throw Reject(NotificationOutcomeCodes.UnknownType, "The notification type is not in the catalogue.");
        var rejection = FindRejection(request, definition, payloadJson);
        return rejection is null ? definition : throw Reject(rejection, "The notification request was refused.");
    }

    private static string? FindRejection(NotificationRequest request, NotificationTypeDefinition definition, string payloadJson) =>
        !NotificationDeepLinkRules.IsAllowed(definition, request.DeepLink) ? NotificationOutcomeCodes.InvalidDeepLink
        : payloadJson.Length > UserNotification.MaximumPayloadLength ? NotificationOutcomeCodes.PayloadTooLarge
        : request.Variables.Keys.Any(name => !definition.AllowedVariables.Contains(name, StringComparer.Ordinal)) ? NotificationOutcomeCodes.UnknownVariable
        : null;

    private static BusinessRuleException Reject(string code, string message) => new(code, message);
}
