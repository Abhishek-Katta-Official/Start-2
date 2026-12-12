using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfilePrivacySafetySubscriber(IPhotoAccessRequestService photoRequests) : IPrivacySafetyEventSubscriber
{
    public Task HandleAsync(PrivacySafetyEventEnvelope safetyEvent, CancellationToken cancellationToken) =>
        safetyEvent.EventType == PrivacySafetyEventTypes.MemberBlocked && safetyEvent.RelatedUserId is { } blockedUserId
            ? photoRequests.CloseBetweenAsync(safetyEvent.SubjectUserId, blockedUserId, cancellationToken)
            : Task.CompletedTask;
}
