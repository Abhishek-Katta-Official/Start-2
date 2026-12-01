using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class PrimaryRoleSynchronizer(IAccessControlRepository access, TimeProvider timeProvider)
{
    public async Task SynchronizeAsync(UserAccount user, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var roleIds = (await access.ListAssignmentsAsync(user.Id, cancellationToken)).Where(item => item.IsEffective(now)).Select(item => item.RoleId).ToHashSet();
        var codes = (await access.ListRolesAsync(cancellationToken)).Where(role => roleIds.Contains(role.Id)).Select(role => role.Code);
        user.ChangeRole(LegacyRoleMapping.ResolvePrimaryRole(codes));
    }
}
