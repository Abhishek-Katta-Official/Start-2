using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Rules;

public static class WalkInRegistrationRules
{
    public static void EnsureMemberOnly(string? roleCode, Guid? tenantId, Guid? branchId)
    {
        EnsureMemberRole(roleCode);
        EnsureNoPlacement(tenantId, branchId);
    }

    public static void EnsureExistingIsMember(UserRole role, bool isNewUser)
    {
        if (!isNewUser && role != UserRole.Member)
        {
            throw new BusinessRuleException("identity.walk_in_unavailable", "This phone number can't be registered as a walk-in member. Ask a platform admin to check the account.");
        }
    }

    public static bool IsMemberRole(string? roleCode) =>
        string.IsNullOrWhiteSpace(roleCode) || string.Equals(roleCode.Trim(), RoleCatalogue.Member, StringComparison.OrdinalIgnoreCase);

    public static bool HasPlacement(Guid? tenantId, Guid? branchId) => tenantId.HasValue || branchId.HasValue;

    private static void EnsureMemberRole(string? roleCode)
    {
        if (!IsMemberRole(roleCode))
        {
            throw new BusinessRuleException("identity.walk_in_role_not_allowed", "Walk-in registration creates member logins only. Create staff from Users and assign the role there.");
        }
    }

    private static void EnsureNoPlacement(Guid? tenantId, Guid? branchId)
    {
        if (HasPlacement(tenantId, branchId))
        {
            throw new BusinessRuleException("identity.walk_in_placement_not_allowed", "Walk-in registration doesn't take a tenant or branch. Register the member with POST /api/members (BureauAssisted), which places them in your scope.");
        }
    }
}
