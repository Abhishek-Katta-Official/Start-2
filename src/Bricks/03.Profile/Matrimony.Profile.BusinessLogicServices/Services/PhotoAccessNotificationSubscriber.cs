using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class PhotoAccessNotificationSubscriber(INotificationDispatcher dispatcher) : IProfileEventSubscriber
{
    public Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken) => profileEvent.EventType switch
    {
        ProfileEventTypes.PhotoAccessRequested => NotifyAsync(profileEvent.OwnerUserId, PhotoAccessNotificationTemplates.Requested, profileEvent, cancellationToken),
        ProfileEventTypes.PhotoAccessApproved when PhotoAccessPayloadReader.ReadRequesterUserId(profileEvent.Payload) is { } requesterUserId => NotifyAsync(requesterUserId, PhotoAccessNotificationTemplates.Approved, profileEvent, cancellationToken),
        _ => Task.CompletedTask,
    };

    private Task NotifyAsync(Guid recipientUserId, string template, ProfileEventEnvelope profileEvent, CancellationToken cancellationToken) =>
        dispatcher.DispatchAsync(new NotificationMessage(NotificationChannelKind.InApp, recipientUserId.ToString(), template, new Dictionary<string, string> { ["eventType"] = profileEvent.EventType, ["profileId"] = profileEvent.ProfileId.ToString(), ["requestId"] = PhotoAccessPayloadReader.ReadRequestId(profileEvent.Payload) }), cancellationToken);
}
