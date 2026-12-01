using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserAccessService(
    UserLookup lookup,
    AssignmentGuard guard,
    RoleGranter granter,
    AccessChanges changes,
    IAccessControlRepository access,
    UserDetailsReader detailsReader,
    EffectiveAccessResolver resolver,
    TimeProvider timeProvider) : IUserAccessService
{
    public async Task<UserDetailsResponse> AssignRoleAsync(Guid userId, Guid actorUserId, AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        var role = (await access.ListRolesAsync(cancellationToken)).FirstOrDefault(item => item.Code == request.RoleCode.Trim().ToUpperInvariant()) ?? throw Domain.Rules.IdentityErrors.NotFound("role");
        await guard.EnsureCanChangeAccessAsync(actorUserId, userId, role.ScopeType, cancellationToken);
        await granter.GrantAsync(user, role.Code, new AccessScope(role.ScopeType, request.TenantId, request.BranchId), actorUserId, request.ExpiresOn, cancellationToken);
        return await SaveAndReadAsync(user, cancellationToken);
    }

    public async Task<UserDetailsResponse> RevokeRoleAsync(Guid userId, Guid assignmentId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        await changes.RevokeRoleAsync(user, assignmentId, actorUserId, cancellationToken);
        return await SaveAndReadAsync(user, cancellationToken);
    }

    public async Task<UserDetailsResponse> AddOverrideAsync(Guid userId, Guid actorUserId, PermissionOverrideRequest request, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        var scope = EnumReader.Read<RoleScope>(request.ScopeType, "Scope");
        await guard.EnsureCanChangeAccessAsync(actorUserId, userId, scope, cancellationToken);
        await changes.AddOverrideAsync(userId, actorUserId, request, new AccessScope(scope, request.TenantId, request.BranchId), cancellationToken);
        return await SaveAndReadAsync(user, cancellationToken);
    }

    public async Task<UserDetailsResponse> RevokeOverrideAsync(Guid userId, Guid overrideId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        await changes.RevokeOverrideAsync(userId, overrideId, actorUserId, cancellationToken);
        return await SaveAndReadAsync(user, cancellationToken);
    }

    public async Task<UserDetailsResponse> GrantTenantAccessAsync(Guid userId, Guid actorUserId, TenantAccessRequest request, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        await guard.EnsureCanChangeAccessAsync(actorUserId, userId, RoleScope.Tenant, cancellationToken);
        await changes.GrantTenantAccessAsync(userId, actorUserId, request, timeProvider.GetUtcNow(), cancellationToken);
        return await SaveAndReadAsync(user, cancellationToken);
    }

    public async Task<UserDetailsResponse> RevokeTenantAccessAsync(Guid userId, Guid accessId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        await changes.RevokeTenantAccessAsync(userId, accessId, actorUserId, cancellationToken);
        return await SaveAndReadAsync(user, cancellationToken);
    }

    public async Task<EffectivePermissionsResponse> ReadEffectiveAsync(Guid userId, CancellationToken cancellationToken) =>
        (await resolver.ResolveAsync(userId, cancellationToken)).MapToResponse();

    private async Task<UserDetailsResponse> SaveAndReadAsync(UserAccount user, CancellationToken cancellationToken)
    {
        await access.SaveChangesAsync(cancellationToken);
        return await detailsReader.ReadAsync(user, cancellationToken);
    }
}
