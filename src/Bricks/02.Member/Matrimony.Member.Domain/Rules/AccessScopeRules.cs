using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.Domain.Rules;

public static class AccessScopeRules
{
    public static bool Covers(MemberAccessScope held, MemberAccessScope required) =>
        held == MemberAccessScope.FullManagement || held == required;

    public static MemberAccessScope ForArea(MemberAccessArea area) => area switch
    {
        MemberAccessArea.Profile => MemberAccessScope.Profile,
        MemberAccessArea.Communication => MemberAccessScope.Communication,
        _ => MemberAccessScope.Membership
    };

    public static IReadOnlyList<MemberAccessScope> FromFlags(bool isSelf, bool canManageMembership, bool canEditProfile) =>
        isSelf
            ? [MemberAccessScope.FullManagement]
            : new[] { (canManageMembership, MemberAccessScope.Membership), (canEditProfile, MemberAccessScope.Profile) }.Where(flag => flag.Item1).Select(flag => flag.Item2).ToList();
}
