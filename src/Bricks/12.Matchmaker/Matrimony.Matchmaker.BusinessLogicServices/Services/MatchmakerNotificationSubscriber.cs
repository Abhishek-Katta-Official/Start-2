using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerNotificationSubscriber(INotificationRequestPublisher publisher, IMatchmakerStaffRepository staff, IMemberStatusReader statuses) : IMatchmakerEventSubscriber
{
    private const string MatchmakerLink = "/matchmaker";

    private static readonly IReadOnlyDictionary<string, string> TypeCodes = new Dictionary<string, string>
    {
        [MatchmakerEventTypes.Assigned] = NotificationTemplateCodes.MatchmakerAssigned,
        [MatchmakerEventTypes.AssignmentEnded] = NotificationTemplateCodes.MatchmakerEnded,
        [MatchmakerEventTypes.DelegationGranted] = NotificationTemplateCodes.MatchmakerPermissionRecorded,
        [MatchmakerEventTypes.ProposalPresented] = NotificationTemplateCodes.MatchmakerProposal,
    };

    public async Task HandleAsync(MatchmakerEventEnvelope matchmakerEvent, CancellationToken cancellationToken)
    {
        if (FindTypeCode(matchmakerEvent) is not { } typeCode || MemberStatusRules.IsStopped(await statuses.FindStatusAsync(matchmakerEvent.MemberUserId, cancellationToken))) return;
        var matchmaker = (await staff.ListInAnyTenantAsync([matchmakerEvent.MatchmakerId], cancellationToken)).FirstOrDefault();
        await publisher.PublishAsync(Describe(matchmakerEvent, typeCode, matchmaker?.DisplayName ?? "Your matchmaker"), cancellationToken);
    }

    private static string? FindTypeCode(MatchmakerEventEnvelope matchmakerEvent) =>
        IsGivenByMemberSide(matchmakerEvent) ? null : TypeCodes.GetValueOrDefault(matchmakerEvent.EventType);

    private static bool IsGivenByMemberSide(MatchmakerEventEnvelope matchmakerEvent) =>
        matchmakerEvent.EventType == MatchmakerEventTypes.DelegationGranted && matchmakerEvent.ActorUserId != matchmakerEvent.MatchmakerUserId;

    private static NotificationRequest Describe(MatchmakerEventEnvelope matchmakerEvent, string typeCode, string displayName) =>
        new(NotificationSourceModules.Matchmaker, matchmakerEvent.EventId, matchmakerEvent.MemberUserId, typeCode, new Dictionary<string, string> { ["displayName"] = displayName }, MatchmakerLink, null, null, matchmakerEvent.ActorUserId, matchmakerEvent.OccurredOn);
}
