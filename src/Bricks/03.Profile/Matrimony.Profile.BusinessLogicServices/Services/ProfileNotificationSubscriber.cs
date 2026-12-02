using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileNotificationSubscriber(INotificationDispatcher dispatcher) : IProfileEventSubscriber
{
    private static readonly IReadOnlyDictionary<string, string> Templates = new Dictionary<string, string>
    {
        [ProfileEventTypes.ProfileApproved] = NotificationTemplateCodes.ProfilePublished,
        [ProfileEventTypes.ProfileRejected] = NotificationTemplateCodes.ProfileRejected,
        [ProfileEventTypes.ProfileUnpublished] = NotificationTemplateCodes.ProfileStatusChanged,
        [ProfileEventTypes.ProfileArchived] = NotificationTemplateCodes.ProfileStatusChanged,
        [ProfileEventTypes.ProfileRestored] = NotificationTemplateCodes.ProfileStatusChanged,
        [ProfileEventTypes.ProfilePhotoApproved] = NotificationTemplateCodes.ProfileMediaReviewed,
        [ProfileEventTypes.ProfilePhotoRejected] = NotificationTemplateCodes.ProfileMediaReviewed,
        [ProfileEventTypes.ProfileDocumentReviewed] = NotificationTemplateCodes.ProfileMediaReviewed,
    };

    public async Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken)
    {
        if (!Templates.TryGetValue(profileEvent.EventType, out var template)) return;
        await dispatcher.DispatchAsync(new NotificationMessage(NotificationChannelKind.InApp, profileEvent.OwnerUserId.ToString(), template, new Dictionary<string, string> { ["eventType"] = profileEvent.EventType, ["profileId"] = profileEvent.ProfileId.ToString(), ["payload"] = profileEvent.Payload }), cancellationToken);
    }
}
