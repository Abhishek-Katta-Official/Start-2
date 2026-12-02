using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberNotificationSubscriber(INotificationDispatcher dispatcher) : IMemberEventSubscriber
{
    private static readonly IReadOnlyDictionary<string, string> Templates = new Dictionary<string, string>
    {
        [MemberEventTypes.MemberCreated] = NotificationTemplateCodes.MemberCreated,
        [MemberEventTypes.MemberUserLinked] = NotificationTemplateCodes.MemberUserLinked,
        [MemberEventTypes.MemberUserUnlinked] = NotificationTemplateCodes.MemberUserUnlinked,
        [MemberEventTypes.MemberAccessGranted] = NotificationTemplateCodes.MemberAccessGranted,
        [MemberEventTypes.MemberAccessRevoked] = NotificationTemplateCodes.MemberAccessRevoked,
        [MemberEventTypes.MemberSuspended] = NotificationTemplateCodes.MemberStatusChanged,
        [MemberEventTypes.MemberReactivated] = NotificationTemplateCodes.MemberStatusChanged,
        [MemberEventTypes.MemberClosed] = NotificationTemplateCodes.MemberStatusChanged,
    };

    public async Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken)
    {
        if (!Templates.TryGetValue(memberEvent.EventType, out var template)) return;
        var recipient = (memberEvent.TargetUserId ?? memberEvent.MemberUserId).ToString();
        await dispatcher.DispatchAsync(new NotificationMessage(NotificationChannelKind.InApp, recipient, template, new Dictionary<string, string> { ["eventType"] = memberEvent.EventType, ["memberId"] = memberEvent.MemberId.ToString(), ["payload"] = memberEvent.Payload }), cancellationToken);
    }
}
