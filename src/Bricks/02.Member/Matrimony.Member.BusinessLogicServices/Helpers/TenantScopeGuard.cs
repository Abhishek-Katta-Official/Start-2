using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class TenantScopeGuard(MemberScopeResolver scopes, ITenantDirectory tenantDirectory, IBranchDirectory branchDirectory)
{
    public async Task EnsureTenantAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        if (!scope.CoversTenant(tenantId) || !await tenantDirectory.IsActiveTenantAsync(tenantId, cancellationToken)) throw MemberErrors.TenantUnavailable();
    }

    public async Task EnsureBranchAsync(Guid actorUserId, Guid branchId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        var tenantId = await branchDirectory.FindTenantOfActiveBranchAsync(branchId, cancellationToken);
        if (tenantId is not { } tenant || !scope.CoversBranch(tenant, branchId)) throw MemberErrors.TenantUnavailable();
    }
}
