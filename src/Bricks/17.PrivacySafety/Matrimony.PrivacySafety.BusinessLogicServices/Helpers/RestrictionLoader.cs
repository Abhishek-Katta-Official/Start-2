using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class RestrictionLoader(ISafetyRestrictionRepository restrictions, ModerationScope scope)
{
    public async Task<SafetyRestriction> RequireForStaffAsync(Guid restrictionId, CancellationToken cancellationToken)
    {
        var restriction = await restrictions.FindAsync(restrictionId, cancellationToken) ?? throw PrivacySafetyErrors.NotFound();
        await scope.EnsureSubjectInScopeAsync(restriction.SubjectUserId, cancellationToken);
        return restriction;
    }

    public async Task<SafetyRestriction> RequireOwnAsync(Guid userId, Guid restrictionId, CancellationToken cancellationToken)
    {
        var restriction = await restrictions.FindAsync(restrictionId, cancellationToken);
        return restriction?.SubjectUserId == userId ? restriction : throw PrivacySafetyErrors.NotFound();
    }
}
