using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class PhotoAccessNotificationSubscriber(INotificationRequestPublisher publisher) : IProfileEventSubscriber
{
    private const string RequestsLink = "/photo-requests";

    private const string UnnamedMember = "A member";

    public Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken) => profileEvent.EventType switch
    {
        ProfileEventTypes.PhotoAccessRequested => publisher.PublishAsync(DescribeRequest(profileEvent), cancellationToken),
        ProfileEventTypes.PhotoAccessApproved when PhotoAccessPayloadReader.ReadRequesterUserId(profileEvent.Payload) is { } requesterUserId => publisher.PublishAsync(DescribeApproval(profileEvent, requesterUserId), cancellationToken),
        _ => Task.CompletedTask,
    };

    private static NotificationRequest DescribeRequest(ProfileEventEnvelope profileEvent) =>
        new(NotificationSourceModules.Profile, profileEvent.EventId, profileEvent.OwnerUserId, PhotoAccessNotificationTemplates.Requested, ReadVariables(profileEvent), RequestsLink, PhotoAccessNotificationTemplates.Requested, null, null, profileEvent.OccurredOn);

    private static NotificationRequest DescribeApproval(ProfileEventEnvelope profileEvent, Guid requesterUserId) =>
        new(NotificationSourceModules.Profile, profileEvent.EventId, requesterUserId, PhotoAccessNotificationTemplates.Approved, ReadVariables(profileEvent), $"/profile-view/{profileEvent.ProfileId}", null, null, null, profileEvent.OccurredOn);

    private static Dictionary<string, string> ReadVariables(ProfileEventEnvelope profileEvent) => new()
    {
        ["profileId"] = profileEvent.ProfileId.ToString(),
        ["requestId"] = PhotoAccessPayloadReader.ReadRequestId(profileEvent.Payload),
        ["displayName"] = UnnamedMember,
    };
}
