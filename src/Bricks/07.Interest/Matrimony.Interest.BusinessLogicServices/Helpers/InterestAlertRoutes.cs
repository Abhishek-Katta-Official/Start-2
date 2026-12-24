using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public static class InterestAlertRoutes
{
    private static readonly Dictionary<string, string> AnonymousMember = new() { ["displayName"] = "A member" };

    private static readonly Dictionary<string, string> UncountedPending = new() { ["pendingCount"] = "some" };

    private static readonly Dictionary<string, InterestAlertRoute> Routes = new()
    {
        [InterestEventTypes.InterestCreated] = new(NotificationTemplateCodes.InterestReceived, false, NotificationTemplateCodes.InterestReceived, AnonymousMember),
        [InterestEventTypes.InterestAccepted] = new(NotificationTemplateCodes.InterestAccepted, true, Placeholders: AnonymousMember),
        [InterestEventTypes.InterestDeclined] = new(NotificationTemplateCodes.InterestDeclined, true),
        [InterestEventTypes.InterestWithdrawn] = new(NotificationTemplateCodes.InterestWithdrawn, false),
        [InterestEventTypes.InterestInformationRequested] = new(NotificationTemplateCodes.InterestInformationRequested, true, Placeholders: AnonymousMember),
        [InterestEventTypes.InterestInformationResponded] = new(NotificationTemplateCodes.InterestInformationResponded, false, Placeholders: AnonymousMember),
        [InterestEventTypes.InterestReminderDue] = new(NotificationTemplateCodes.InterestReminder, false, NotificationTemplateCodes.InterestReminder, UncountedPending),
        [InterestEventTypes.InterestExpired] = new(NotificationTemplateCodes.InterestExpired, true),
        [InterestEventTypes.InterestCancelled] = new(NotificationTemplateCodes.InterestCancelled, true),
    };

    public static InterestAlertRoute? Find(InterestEventEnvelope interestEvent) =>
        IsAnsweredOnArrival(interestEvent) ? null : Routes.GetValueOrDefault(interestEvent.EventType);

    private static bool IsAnsweredOnArrival(InterestEventEnvelope interestEvent) =>
        interestEvent.EventType == InterestEventTypes.InterestCreated && InterestEventEnvelopeReader.ReadText(interestEvent, "Status") != "Pending";
}
