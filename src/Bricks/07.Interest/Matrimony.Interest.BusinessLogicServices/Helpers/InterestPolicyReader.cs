using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestPolicyReader(IInterestPolicyRepository policies, IMemberPlacementReader placements)
{
    private readonly Dictionary<MemberPlacement, EffectiveInterestPolicy> _resolved = [];

    public async Task<EffectiveInterestPolicy> ReadForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await ReadForPlacementAsync(await placements.ReadAsync(memberUserId, cancellationToken), cancellationToken);

    public async Task<EffectiveInterestPolicy> ReadForPlacementAsync(MemberPlacement placement, CancellationToken cancellationToken)
    {
        if (_resolved.TryGetValue(placement, out var cached)) return cached;
        var resolved = InterestPolicyRules.Resolve(await ReadLayersAsync(placement.TenantId, placement.BranchId, cancellationToken));
        _resolved[placement] = resolved;
        return resolved;
    }

    public async Task<InterestPolicyLayers> ReadLayersAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        new(
            await policies.FindPublishedAsync(InterestPolicyScope.Platform, null, cancellationToken),
            tenantId is null ? null : await policies.FindPublishedAsync(InterestPolicyScope.Tenant, tenantId, cancellationToken),
            branchId is null ? null : await policies.FindPublishedAsync(InterestPolicyScope.Branch, branchId, cancellationToken));
}
