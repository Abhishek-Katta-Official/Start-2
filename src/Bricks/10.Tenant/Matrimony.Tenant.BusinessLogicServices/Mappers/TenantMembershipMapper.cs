using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Mappers;

public static class TenantMembershipMapper
{
    public static TenantInvitationResponse MapToResponse(this TenantInvitation invitation, DateTimeOffset now) =>
        new(invitation.Id, invitation.TenantId, invitation.Email, invitation.RoleCode, invitation.ReadStatus(now).ToString(), invitation.ExpiresOn,
            invitation.SentCount, invitation.LastSentOn, invitation.InvitedByUserId, invitation.AcceptedByUserId, invitation.AcceptedOn);

    public static TenantUserResponse MapToResponse(this TenantUser user) =>
        new(user.Id, user.UserId, user.Status.ToString(), user.RoleAssignmentReference, user.JoinedOn, user.LastAccessOn);
}
