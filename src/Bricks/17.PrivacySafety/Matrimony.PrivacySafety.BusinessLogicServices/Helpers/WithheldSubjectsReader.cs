using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class WithheldSubjectsReader(IMemberBlockRepository blocks, ISafetyRestrictionRepository restrictions, IPrivacyPreferenceRepository preferences, TimeProvider timeProvider)
{
    public async Task<PrivacyWithheldSubjects> ReadAsync(Guid actorUserId, string action, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var actorRestrictions = await restrictions.ListTypesInForceAsync(actorUserId, now, cancellationToken);
        var userIds = await ListUserIdsAsync(actorUserId, action, now, cancellationToken);
        return new PrivacyWithheldSubjects(PrivacyDecisionRules.IsActorRestricted(action, actorRestrictions), userIds);
    }

    private async Task<IReadOnlyList<Guid>> ListUserIdsAsync(Guid actorUserId, string action, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var blocked = await blocks.ListRelatedUserIdsAsync(actorUserId, cancellationToken);
        var restricted = await restrictions.ListSubjectIdsInForceAsync(PrivacyDecisionRules.WithholdingRestrictions, now, cancellationToken);
        var hidden = await preferences.ListUserIdsByDiscoverabilityAsync(PrivacyDecisionRules.HiddenDiscoverabilitiesFor(action), cancellationToken);
        return blocked.Union(restricted).Union(hidden).Where(userId => userId != actorUserId).ToList();
    }
}
