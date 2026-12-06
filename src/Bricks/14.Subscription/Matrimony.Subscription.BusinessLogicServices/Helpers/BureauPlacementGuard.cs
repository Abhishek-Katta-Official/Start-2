using Matrimony.SharedKernel.Directory;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.DTOs.Requests;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public sealed class BureauPlacementGuard(IBranchDirectory branches)
{
    public async Task EnsureValidAsync(SubscriptionPlan plan, SubscribeRequest request, CancellationToken cancellationToken)
    {
        if (plan.Kind != PlanKind.BureauService || request.BranchId is not { } branchId) return;
        if (await branches.FindTenantOfActiveBranchAsync(branchId, cancellationToken) is null) throw SubscriptionErrors.Invalid("invalid_branch", "Choose an active branch for the bureau service.");
    }
}
