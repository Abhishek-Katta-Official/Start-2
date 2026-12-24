using Matrimony.SharedKernel.Members;

namespace Matrimony.SharedKernel.Authorization;

public sealed record StaffScope(bool IsPlatformWide, IReadOnlyList<Guid> TenantIds, IReadOnlyList<Guid> BranchIds, Guid? DefaultTenantId, Guid? DefaultBranchId)
{
    public static readonly StaffScope PlatformWide = new(true, [], [], null, null);

    public static readonly StaffScope None = new(false, [], [], null, null);

    public bool CoversTenant(Guid tenantId) => IsPlatformWide || TenantIds.Contains(tenantId);

    public bool CoversBranch(Guid tenantId, Guid? branchId) =>
        IsPlatformWide || TenantIds.Contains(tenantId) || (branchId is { } id && BranchIds.Contains(id));

    public bool CoversPlacement(MemberPlacement placement) =>
        IsPlatformWide || (placement.TenantId is { } tenantId && TenantIds.Contains(tenantId)) || (placement.BranchId is { } branchId && BranchIds.Contains(branchId));
}
