using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Branch.Domain.Values;

public sealed record BranchScopeFilter(bool IsPlatformWide, IReadOnlyList<Guid> TenantIds, IReadOnlyList<Guid> BranchIds)
{
    public static BranchScopeFilter From(StaffScope scope) => new(scope.IsPlatformWide, scope.TenantIds, scope.BranchIds);
}
