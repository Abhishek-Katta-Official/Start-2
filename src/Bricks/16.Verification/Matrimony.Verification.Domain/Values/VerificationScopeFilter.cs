using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Verification.Domain.Values;

public sealed record VerificationScopeFilter(bool IsPlatformWide, IReadOnlyList<Guid> TenantIds, IReadOnlyList<Guid> BranchIds)
{
    public static VerificationScopeFilter From(StaffScope scope) => new(scope.IsPlatformWide, scope.TenantIds, scope.BranchIds);
}
