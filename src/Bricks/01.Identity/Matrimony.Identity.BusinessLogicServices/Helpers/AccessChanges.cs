using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class AccessChanges(IAccessControlRepository access, AssignmentGuard guard, PrimaryRoleSynchronizer synchronizer, TimeProvider timeProvider)
{
    public async Task RevokeRoleAsync(UserAccount user, Guid assignmentId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var assignment = (await access.ListAssignmentsAsync(user.Id, cancellationToken)).FirstOrDefault(item => item.Id == assignmentId) ?? throw IdentityErrors.NotFound("role assignment");
        await guard.EnsureCanChangeAccessAsync(actorUserId, user.Id, assignment.ScopeType, cancellationToken);
        assignment.Revoke();
        await synchronizer.SynchronizeAsync(user, cancellationToken);
    }

    public async Task AddOverrideAsync(Guid userId, Guid actorUserId, PermissionOverrideRequest request, AccessScope scope, CancellationToken cancellationToken)
    {
        var permission = (await access.ListPermissionsAsync(cancellationToken)).FirstOrDefault(item => item.Code == request.PermissionCode) ?? throw IdentityErrors.NotFound("permission");
        var effect = EnumReader.Read<PermissionEffect>(request.Effect, "Effect");
        access.Add(UserPermissionOverride.Grant(userId, permission.Id, effect, scope, request.Reason, actorUserId, timeProvider.GetUtcNow(), request.ExpiresOn));
    }

    public async Task RevokeOverrideAsync(Guid userId, Guid overrideId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var item = (await access.ListOverridesAsync(userId, cancellationToken)).FirstOrDefault(entry => entry.Id == overrideId) ?? throw IdentityErrors.NotFound("permission override");
        await guard.EnsureCanChangeAccessAsync(actorUserId, userId, item.ScopeType, cancellationToken);
        item.Revoke();
    }

    public async Task GrantTenantAccessAsync(Guid userId, Guid actorUserId, TenantAccessRequest request, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var existing = await access.ListTenantAccessAsync(userId, cancellationToken);
        foreach (var item in existing.Where(entry => request.IsDefault && entry.IsDefault)) item.MakeDefault(false);
        access.Add(UserTenantAccess.Grant(userId, request.TenantId, request.BranchId, request.IsDefault, actorUserId, now, request.ExpiresOn));
    }

    public async Task RevokeTenantAccessAsync(Guid userId, Guid accessId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var item = (await access.ListTenantAccessAsync(userId, cancellationToken)).FirstOrDefault(entry => entry.Id == accessId) ?? throw IdentityErrors.NotFound("tenant access");
        await guard.EnsureCanChangeAccessAsync(actorUserId, userId, RoleScope.Tenant, cancellationToken);
        item.Revoke();
    }
}
