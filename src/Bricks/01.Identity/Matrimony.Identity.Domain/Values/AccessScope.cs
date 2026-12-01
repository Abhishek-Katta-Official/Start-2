using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Values;

public sealed record AccessScope(RoleScope Type, Guid? TenantId, Guid? BranchId)
{
    public static AccessScope Platform => new(RoleScope.Platform, null, null);

    public AccessScope EnsureValid() => Type switch
    {
        RoleScope.Tenant when TenantId is null => throw Invalid("Choose the bureau (tenant) for a tenant-scoped role."),
        RoleScope.Branch when TenantId is null || BranchId is null => throw Invalid("Choose the bureau and branch for a branch-scoped role."),
        RoleScope.Platform or RoleScope.User => this with { TenantId = null, BranchId = null },
        _ => this
    };

    private static BusinessRuleException Invalid(string message) => new("identity.scope_invalid", message);
}
