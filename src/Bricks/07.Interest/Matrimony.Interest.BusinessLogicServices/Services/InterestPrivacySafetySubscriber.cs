using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestPrivacySafetySubscriber(InterestSafetyEnforcer enforcer) : IPrivacySafetyEventSubscriber
{
    public Task HandleAsync(PrivacySafetyEventEnvelope safetyEvent, CancellationToken cancellationToken) =>
        safetyEvent.EventType == PrivacySafetyEventTypes.MemberBlocked
            ? enforcer.EnforceForMemberAsync(safetyEvent.SubjectUserId, cancellationToken)
            : Task.CompletedTask;
}
