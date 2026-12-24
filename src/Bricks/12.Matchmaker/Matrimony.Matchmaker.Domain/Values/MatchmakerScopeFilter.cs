using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Matchmaker.Domain.Values;

public sealed record MatchmakerScopeFilter(bool IsPlatformWide, IReadOnlyList<Guid> TenantIds, IReadOnlyList<Guid> BranchIds)
{
    public static MatchmakerScopeFilter From(StaffScope scope) => new(scope.IsPlatformWide, scope.TenantIds, scope.BranchIds);
}
