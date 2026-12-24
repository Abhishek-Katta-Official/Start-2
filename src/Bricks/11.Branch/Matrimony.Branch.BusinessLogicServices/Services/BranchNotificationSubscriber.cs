using Matrimony.Branch.Domain.Repositories;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchNotificationSubscriber(INotificationRequestPublisher publisher, IBureauBranchRepository branches) : IBranchEventSubscriber
{
    private const string BranchLink = "/branches";

    private static readonly IReadOnlyDictionary<string, string> TypeCodes = new Dictionary<string, string>
    {
        [BranchEventTypes.TransferRequested] = NotificationTemplateCodes.BranchMoveAsked,
        [BranchEventTypes.TransferCompleted] = NotificationTemplateCodes.BranchMoved,
    };

    public async Task HandleAsync(BranchEventEnvelope branchEvent, CancellationToken cancellationToken)
    {
        if (branchEvent.MemberUserId is not { } memberUserId || TypeCodes.GetValueOrDefault(branchEvent.EventType) is not { } typeCode) return;
        var branch = (await branches.ListInAnyTenantAsync([branchEvent.BranchId], cancellationToken)).FirstOrDefault();
        await publisher.PublishAsync(Describe(branchEvent, memberUserId, typeCode, branch?.Name ?? "another branch"), cancellationToken);
    }

    private static NotificationRequest Describe(BranchEventEnvelope branchEvent, Guid memberUserId, string typeCode, string branchName) =>
        new(NotificationSourceModules.Branch, branchEvent.EventId, memberUserId, typeCode, new Dictionary<string, string> { ["branchName"] = branchName }, BranchLink, null, null, branchEvent.ActorUserId, branchEvent.OccurredOn);
}
