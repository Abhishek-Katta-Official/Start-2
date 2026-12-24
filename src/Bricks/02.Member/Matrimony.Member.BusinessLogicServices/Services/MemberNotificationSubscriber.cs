using System.Text.Json;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberNotificationSubscriber(INotificationRequestPublisher publisher) : IMemberEventSubscriber
{
    private const string MembershipsLink = "/memberships";

    private static readonly IReadOnlyDictionary<string, (string TypeCode, string Variable, string PayloadKey)> Routes = new Dictionary<string, (string, string, string)>
    {
        [MemberEventTypes.MemberCreated] = (NotificationTemplateCodes.MemberCreated, "memberNumber", "memberNumber"),
        [MemberEventTypes.MemberUserLinked] = (NotificationTemplateCodes.MemberUserLinked, "relationship", "relationship"),
        [MemberEventTypes.MemberUserUnlinked] = (NotificationTemplateCodes.MemberUserUnlinked, "relationship", "relationship"),
        [MemberEventTypes.MemberAccessGranted] = (NotificationTemplateCodes.MemberAccessGranted, "area", "scope"),
        [MemberEventTypes.MemberAccessRevoked] = (NotificationTemplateCodes.MemberAccessRevoked, "area", "scope"),
        [MemberEventTypes.MemberSuspended] = (NotificationTemplateCodes.MemberStatusChanged, "status", "newStatus"),
        [MemberEventTypes.MemberReactivated] = (NotificationTemplateCodes.MemberStatusChanged, "status", "newStatus"),
        [MemberEventTypes.MemberClosed] = (NotificationTemplateCodes.MemberStatusChanged, "status", "newStatus"),
    };

    public async Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken)
    {
        if (!Routes.TryGetValue(memberEvent.EventType, out var route) || IsOwnRegistrationLink(memberEvent)) return;
        await publisher.PublishAsync(Describe(memberEvent, route.TypeCode, ReadVariables(memberEvent, route.Variable, route.PayloadKey)), cancellationToken);
    }

    private static bool IsOwnRegistrationLink(MemberEventEnvelope memberEvent) =>
        memberEvent.EventType == MemberEventTypes.MemberUserLinked && memberEvent.TargetUserId == memberEvent.MemberUserId;

    private static NotificationRequest Describe(MemberEventEnvelope memberEvent, string typeCode, IReadOnlyDictionary<string, string> variables) =>
        new(NotificationSourceModules.Member, memberEvent.EventId, memberEvent.TargetUserId ?? memberEvent.MemberUserId, typeCode, variables, LinkFor(memberEvent), null, null, null, memberEvent.OccurredOn);

    private static string LinkFor(MemberEventEnvelope memberEvent) =>
        memberEvent.EventType is MemberEventTypes.MemberUserUnlinked or MemberEventTypes.MemberAccessRevoked ? MembershipsLink : $"{MembershipsLink}/{memberEvent.MemberId}";

    private static Dictionary<string, string> ReadVariables(MemberEventEnvelope memberEvent, string variable, string payloadKey)
    {
        var variables = new Dictionary<string, string> { ["memberId"] = memberEvent.MemberId.ToString() };
        var payload = JsonSerializer.Deserialize<Dictionary<string, string?>>(memberEvent.Payload);
        if (payload?.GetValueOrDefault(payloadKey) is { Length: > 0 } value) variables[variable] = value;
        return variables;
    }
}
