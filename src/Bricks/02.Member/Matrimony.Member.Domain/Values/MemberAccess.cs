using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;

namespace Matrimony.Member.Domain.Values;

public sealed record MemberAccess(bool IsStaffInScope, IReadOnlySet<string> PermissionCodes, IReadOnlyList<MemberAccessScope> ManagerScopes, bool IsLinked, bool IsSelf)
{
    public string Role => IsSelf ? "Self" : IsLinked ? "Manager" : IsStaffInScope ? "Staff" : "None";

    public bool Allows(MemberOperation operation) =>
        AllowsAsStaff(operation) || AllowsAsManager(operation);

    public bool HoldsScope(MemberAccessScope scope) => ManagerScopes.Any(held => AccessScopeRules.Covers(held, scope));

    public IReadOnlyList<MemberOperation> AllowedOperations() => Enum.GetValues<MemberOperation>().Where(Allows).ToList();

    private bool AllowsAsStaff(MemberOperation operation) => IsStaffInScope && PermissionCodes.Contains(MemberOperationPolicy.For(operation).PermissionCode);

    private bool AllowsAsManager(MemberOperation operation) =>
        (operation == MemberOperation.View && IsLinked) || (MemberOperationPolicy.For(operation).ManagerScope is { } scope && HoldsScope(scope));
}
