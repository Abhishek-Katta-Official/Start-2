using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.Domain.Values;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class RoleGranter(IAccessControlRepository access, TimeProvider timeProvider)
{
    public async Task<UserRoleAssignment> GrantAsync(UserAccount user, string roleCode, AccessScope scope, Guid? actorUserId, DateTimeOffset? expiresOn, CancellationToken cancellationToken)
    {
        var role = (await access.ListRolesAsync(cancellationToken)).FirstOrDefault(item => item.Code == roleCode.Trim().ToUpperInvariant()) ?? throw IdentityErrors.NotFound("role");
        var assignment = access.Add(UserRoleAssignment.Assign(user.Id, role, scope, actorUserId, timeProvider.GetUtcNow(), expiresOn));
        user.ChangeRole(Domain.Catalogue.LegacyRoleMapping.ResolvePrimaryRole([role.Code, Domain.Catalogue.LegacyRoleMapping.ToRoleCode(user.Role)]));
        return assignment;
    }
}
