using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class InvitationWorkflow(InvitationIssuer issuer, ITenantMembershipRepository members, TenantStatusRecorder recorder, TenantChangeCommitter committer, TimeProvider timeProvider)
{
    public async Task<TenantInvitation> InviteAsync(BureauTenant tenant, string email, Guid actorUserId, CancellationToken cancellationToken)
    {
        InvitationRules.EnsureAcceptsInvitations(tenant);
        var invitation = await issuer.IssueAsync(tenant, email, actorUserId, cancellationToken);
        recorder.Audit(tenant.Id, "tenant.invitation_sent", actorUserId, null, $"Role {invitation.RoleCode}", timeProvider.GetUtcNow());
        await committer.CommitAsync(cancellationToken);
        return invitation;
    }

    public async Task<TenantInvitation> ResendAsync(BureauTenant tenant, Guid invitationId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var invitation = await RequireAsync(tenant, invitationId, cancellationToken);
        await issuer.ResendAsync(tenant, invitation, cancellationToken);
        recorder.Audit(tenant.Id, "tenant.invitation_resent", actorUserId, null, $"Role {invitation.RoleCode}", timeProvider.GetUtcNow());
        await committer.CommitAsync(cancellationToken);
        return invitation;
    }

    public async Task<TenantInvitation> RevokeAsync(BureauTenant tenant, Guid invitationId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var invitation = await RequireAsync(tenant, invitationId, cancellationToken);
        invitation.Revoke(timeProvider.GetUtcNow());
        recorder.Audit(tenant.Id, "tenant.invitation_revoked", actorUserId, null, $"Role {invitation.RoleCode}", timeProvider.GetUtcNow());
        await committer.CommitAsync(cancellationToken);
        return invitation;
    }

    private async Task<TenantInvitation> RequireAsync(BureauTenant tenant, Guid invitationId, CancellationToken cancellationToken)
    {
        InvitationRules.EnsureAcceptsInvitations(tenant);
        return (await members.ListInvitationsAsync(tenant.Id, cancellationToken)).FirstOrDefault(invitation => invitation.Id == invitationId) ?? throw TenantErrors.InvitationNotFound();
    }
}
