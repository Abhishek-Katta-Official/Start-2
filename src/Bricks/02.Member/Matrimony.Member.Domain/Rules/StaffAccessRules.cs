using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.Domain.Rules;

public static class StaffAccessRules
{
    public static void EnsureCanGrant(MemberAccess access, MemberAccessScope scope)
    {
        if (!access.HoldsScope(scope) && !access.IsStaffInScope) throw LinkErrors.GrantBeyondOwnAccess();
        if (!access.HoldsScope(scope) && scope is MemberAccessScope.Communication or MemberAccessScope.FullManagement) throw LinkErrors.OnlyMemberCanGive();
    }

    public static void EnsureCanName(MemberAccess access, ManagerRelationship relationship)
    {
        if (relationship == ManagerRelationship.Self && ActsAsStaffOnly(access)) throw LinkErrors.OnlyMemberCanGive();
    }

    public static void EnsureRecipient(MemberAccess access, Guid? actorUserId, Guid recipientUserId, bool isStaffAccount)
    {
        if (ActsAsStaffOnly(access) && (actorUserId == recipientUserId || isStaffAccount)) throw LinkErrors.StaffRecipient();
    }

    private static bool ActsAsStaffOnly(MemberAccess access) => access.IsStaffInScope && !access.HoldsScope(MemberAccessScope.FullManagement);
}
