using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class InvitationIssuer(ITenantMembershipRepository members, INotificationDispatcher notifications, TimeProvider timeProvider)
{
    public async Task<TenantInvitation> IssueAsync(BureauTenant tenant, string email, Guid? actorUserId, CancellationToken cancellationToken)
    {
        var token = InvitationTokens.Create();
        var invitation = TenantInvitation.Issue(tenant.Id, InvitationRules.NormalizeEmail(email), TenantInvitation.OwnerRoleCode, InvitationTokens.Hash(token), actorUserId, timeProvider.GetUtcNow());
        members.Add(invitation);
        await SendAsync(tenant, invitation, token, cancellationToken);
        return invitation;
    }

    public async Task ResendAsync(BureauTenant tenant, TenantInvitation invitation, CancellationToken cancellationToken)
    {
        var token = InvitationTokens.Create();
        invitation.Resend(InvitationTokens.Hash(token), timeProvider.GetUtcNow());
        await SendAsync(tenant, invitation, token, cancellationToken);
    }

    private Task SendAsync(BureauTenant tenant, TenantInvitation invitation, string token, CancellationToken cancellationToken) =>
        notifications.DispatchAsync(new NotificationMessage(NotificationChannelKind.Email, invitation.Email, NotificationTemplateCodes.TenantInvitation, new Dictionary<string, string>
        {
            ["tenantName"] = tenant.DisplayName,
            ["roleCode"] = invitation.RoleCode,
            ["invitationToken"] = token,
            ["expiresOn"] = invitation.ExpiresOn.ToString("O")
        }), cancellationToken);
}
