namespace Matrimony.Identity.Domain.Values;

public sealed record BranchAccess(Guid UserId, Guid BranchId, string RoleCode, string RoleName)
{
    public const string GrantedCode = "BRANCH_ACCESS";
    public const string GrantedName = "Branch access";
}
