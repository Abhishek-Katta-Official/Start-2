using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;

public sealed class OnboardingScopeFilter(IStaffScopeReader scopes)
{
    public async Task<IReadOnlyList<OnboardingCase>> FilterAsync(IReadOnlyList<OnboardingCase> cases, Guid actorUserId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        return cases.Where(onboarding => scope.IsPlatformWide || onboarding.AssignedToUserId == actorUserId || (onboarding.TenantId is { } tenantId && scope.CoversBranch(tenantId, onboarding.BranchId))).ToList();
    }
}
