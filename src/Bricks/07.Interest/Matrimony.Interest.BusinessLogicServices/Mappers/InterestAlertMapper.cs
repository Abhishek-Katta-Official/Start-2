using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestAlertMapper
{
    public const string DeepLink = "/interests";

    public static NotificationRequest MapToNotificationRequest(this InterestEventEnvelope interestEvent, InterestAlertRoute route, Guid recipientUserId) =>
        new(
            NotificationSourceModules.Interest, interestEvent.EventId, recipientUserId, route.TypeCode,
            MapToVariables(interestEvent, route), DeepLink, route.GroupKey, null, InterestEventEnvelopeReader.ReadActorUserId(interestEvent), interestEvent.OccurredOn);

    private static Dictionary<string, string> MapToVariables(InterestEventEnvelope interestEvent, InterestAlertRoute route) =>
        new(route.Placeholders ?? new Dictionary<string, string>()) { ["interestId"] = interestEvent.InterestId?.ToString() ?? string.Empty };
}
