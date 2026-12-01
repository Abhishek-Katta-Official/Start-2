using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class AssignmentGuard(EffectiveAccessResolver resolver)
{
    public async Task EnsureCanChangeAccessAsync(Guid actorUserId, Guid targetUserId, RoleScope scope, CancellationToken cancellationToken)
    {
        if (actorUserId == targetUserId)
        {
            throw new BusinessRuleException("identity.self_grant", "You can’t change your own roles or permissions.");
        }

        if (scope == RoleScope.Platform && !(await resolver.ResolveAsync(actorUserId, cancellationToken)).AllowsOnPlatform(PermissionCodes.RoleAssign))
        {
            throw new BusinessRuleException("identity.scope_denied", "Only platform administrators can grant platform-wide access.");
        }
    }
}
