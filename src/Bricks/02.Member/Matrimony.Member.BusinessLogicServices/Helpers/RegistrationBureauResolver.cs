using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class RegistrationBureauResolver(MemberScopeResolver scopes, StaffPermissionReader permissions, IBranchDirectory branches)
{
    public async Task<(Guid? TenantId, Guid? BranchId)> ResolveAsync(Guid actorUserId, RegistrationKind kind, Guid? requestedBranchId, CancellationToken cancellationToken) =>
        kind == RegistrationKind.BureauAssisted ? await ResolveBureauAsync(actorUserId, requestedBranchId, cancellationToken) : (null, null);

    private async Task<(Guid? TenantId, Guid? BranchId)> ResolveBureauAsync(Guid actorUserId, Guid? requestedBranchId, CancellationToken cancellationToken)
    {
        if (!await permissions.HasAsync(actorUserId, MemberPermissions.Create, cancellationToken)) throw MemberErrors.Forbidden();
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        var branchId = requestedBranchId ?? scope.DefaultBranchId;
        var tenantId = branchId is { } id ? await branches.FindTenantOfActiveBranchAsync(id, cancellationToken) : scope.DefaultTenantId;
        return tenantId is { } tenant && scope.CoversBranch(tenant, branchId) ? (tenant, branchId) : throw MemberErrors.TenantUnavailable();
    }
}
