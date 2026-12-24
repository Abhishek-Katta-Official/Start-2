using System.Text.Json;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileNotificationSubscriber(INotificationRequestPublisher publisher) : IProfileEventSubscriber
{
    private const string ProfileLink = "/profile";

    private static readonly (string PayloadKey, string Variable)[] NoDetails = [];

    private static readonly (string PayloadKey, string Variable)[] StatusDetails = [("status", "status")];

    private static readonly (string PayloadKey, string Variable)[] PhotoDetails = [("mediaId", "mediaId"), ("approvalStatus", "outcome")];

    private static readonly (string PayloadKey, string Variable)[] DocumentDetails = [("documentId", "mediaId"), ("approvalStatus", "outcome")];

    private static readonly IReadOnlyDictionary<string, (string TypeCode, (string PayloadKey, string Variable)[] Details)> Routes = new Dictionary<string, (string, (string, string)[])>
    {
        [ProfileEventTypes.ProfileApproved] = (NotificationTemplateCodes.ProfilePublished, NoDetails),
        [ProfileEventTypes.ProfilePublished] = (NotificationTemplateCodes.ProfilePublished, NoDetails),
        [ProfileEventTypes.ProfileRejected] = (NotificationTemplateCodes.ProfileRejected, NoDetails),
        [ProfileEventTypes.ProfileUnpublished] = (NotificationTemplateCodes.ProfileStatusChanged, StatusDetails),
        [ProfileEventTypes.ProfileArchived] = (NotificationTemplateCodes.ProfileStatusChanged, StatusDetails),
        [ProfileEventTypes.ProfileRestored] = (NotificationTemplateCodes.ProfileStatusChanged, StatusDetails),
        [ProfileEventTypes.ProfilePhotoApproved] = (NotificationTemplateCodes.ProfileMediaReviewed, PhotoDetails),
        [ProfileEventTypes.ProfilePhotoRejected] = (NotificationTemplateCodes.ProfileMediaReviewed, PhotoDetails),
        [ProfileEventTypes.ProfileDocumentReviewed] = (NotificationTemplateCodes.ProfileMediaReviewed, DocumentDetails),
    };

    public async Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken)
    {
        if (!Routes.TryGetValue(profileEvent.EventType, out var route)) return;
        await publisher.PublishAsync(Describe(profileEvent, route.TypeCode, ReadVariables(profileEvent, route.Details)), cancellationToken);
    }

    private static NotificationRequest Describe(ProfileEventEnvelope profileEvent, string typeCode, IReadOnlyDictionary<string, string> variables) =>
        new(NotificationSourceModules.Profile, profileEvent.EventId, profileEvent.OwnerUserId, typeCode, variables, ProfileLink, null, null, null, profileEvent.OccurredOn);

    private static Dictionary<string, string> ReadVariables(ProfileEventEnvelope profileEvent, (string PayloadKey, string Variable)[] details)
    {
        using var payload = JsonDocument.Parse(profileEvent.Payload);
        var variables = new Dictionary<string, string> { ["profileId"] = profileEvent.ProfileId.ToString() };
        foreach (var (payloadKey, variable) in details)
        {
            if (payload.RootElement.TryGetProperty(payloadKey, out var value) && value.ValueKind == JsonValueKind.String) variables[variable] = value.GetString()!;
        }
        return variables;
    }
}
