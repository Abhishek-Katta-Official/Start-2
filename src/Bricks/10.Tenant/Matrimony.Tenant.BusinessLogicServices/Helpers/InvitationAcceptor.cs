using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class InvitationAcceptor(ITenantMembershipRepository members, IBureauTenantRepository tenants, ITenantAccessGranter granter, TenantStatusRecorder recorder, TenantChangeCommitter committer, TimeProvider timeProvider)
{
    public async Task<TenantInvitation> AcceptAsync(Guid userId, string? token, CancellationToken cancellationToken)
    {
        var invitation = await FindAcceptableAsync(token, cancellationToken);
        invitation.Accept(userId, timeProvider.GetUtcNow());
        await granter.GrantTenantOwnerAsync(userId, invitation.TenantId, invitation.InvitedByUserId, cancellationToken);
        await JoinAsync(invitation, userId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return invitation;
    }

    private async Task<TenantInvitation> FindAcceptableAsync(string? token, CancellationToken cancellationToken)
    {
        var invitation = string.IsNullOrWhiteSpace(token) ? null : await members.FindInvitationByTokenHashAcrossTenantsAsync(InvitationTokens.Hash(token), cancellationToken);
        var tenant = invitation is null ? null : await tenants.FindAsync(invitation.TenantId, cancellationToken);
        return invitation is not null && InvitationRules.AcceptsInvitations(tenant) ? invitation : throw TenantErrors.InvitationInvalid();
    }

    private async Task JoinAsync(TenantInvitation invitation, Guid userId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var isMember = (await members.ListUsersAsync(invitation.TenantId, cancellationToken)).Any(user => user.UserId == userId && user.IsCurrent);
        if (!isMember) members.Add(TenantUser.Join(invitation.TenantId, userId, invitation.RoleCode, now));
        recorder.Audit(invitation.TenantId, "tenant.invitation_accepted", userId, null, $"Role {invitation.RoleCode}", now);
    }
}
