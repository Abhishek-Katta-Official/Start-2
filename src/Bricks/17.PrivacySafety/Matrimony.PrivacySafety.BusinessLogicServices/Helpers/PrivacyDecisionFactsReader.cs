using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class PrivacyDecisionFactsReader(IMemberBlockRepository blocks, IPrivacyPreferenceRepository preferences, ISafetyRestrictionRepository restrictions, TimeProvider timeProvider)
{
    public async Task<PrivacyDecisionFacts> ReadAsync(PrivacyDecisionRequest request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var isBlocked = await blocks.IsBlockedEitherWayAsync(request.ActorUserId, request.SubjectUserId, cancellationToken);
        var preference = await preferences.FindAsync(request.SubjectUserId, cancellationToken);
        var subjectRestrictions = await restrictions.ListTypesInForceAsync(request.SubjectUserId, now, cancellationToken);
        var actorRestrictions = await restrictions.ListTypesInForceAsync(request.ActorUserId, now, cancellationToken);
        return new PrivacyDecisionFacts(request.Action, request.ActorUserId == request.SubjectUserId, isBlocked, preference?.ProfileDiscoverability ?? ProfileDiscoverability.PublicToEligible, subjectRestrictions, actorRestrictions);
    }
}
